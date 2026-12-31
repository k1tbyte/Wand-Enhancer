param([Parameter(Mandatory)][string]$AssemblyPath)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework, System.Net.Http, System.IO.Compression
$assembly = [Reflection.Assembly]::LoadFrom($AssemblyPath)
if ($assembly.EntryPoint.DeclaringType.FullName -ne 'WandEnhancer.App' -or
    ($assembly.GetTypes().FullName -match '^WandEnhancer\.(Core|Program|View)\b') -or
    ($assembly.GetManifestResourceNames() -match '^(patches|remote-panel)/')) {
    throw 'Legacy entry point, code or payload in the desktop build.'
}

[Windows.Application]::ResourceAssembly = $assembly
$app = [Activator]::CreateInstance($assembly.GetType('WandEnhancer.App'))
$app.InitializeComponent()
$app.ShutdownMode = 'OnExplicitShutdown'
$startup = $app.GetType().GetMethod('OnStartup', [Reflection.BindingFlags]'Instance,NonPublic')
$windowType = $assembly.GetType('WandEnhancer.Impulse.DownloadWindow')
foreach ($locale in 'en-US','bn-BD','de-DE','es-ES','fr-FR','it-IT','ja-JP','pl-PL','pt-BR','ru-RU','tr-TR','uk-UA','zh-CN','ko-KR') {
    [Threading.Thread]::CurrentThread.CurrentUICulture = [cultureinfo]$locale
    $startup.Invoke($app, [object[]]::new(1))
    $dictionaries = $app.Resources.MergedDictionaries
    $strings = $dictionaries[$dictionaries.Count - 1]
    $language = if ($locale -eq 'ko-KR') { 'en' } else { $locale.Substring(0, 2) }
    if ($strings.Source.OriginalString -ne "Impulse/$language.xaml") { throw "Wrong language: $locale" }
    if ($locale -eq 'en-US') { $keys = @($strings.Keys) }
    if ((Compare-Object $keys @($strings.Keys)) -or ($strings['LaunchError'] -f 'test.exe') -notlike '*test.exe*') {
        throw "Incomplete strings: $locale"
    }
    $window = [Activator]::CreateInstance($windowType)
    if ($window.FindName('DownloadButton').Content -ne $strings['Download']) { throw "Missing action: $locale" }
    $link = $window.FindName('SourceLink')
    if ($link -isnot [Windows.Documents.Hyperlink] -or $link.NavigateUri.AbsoluteUri -cne 'https://github.com/tweak-for-me/impulse') {
        throw "Missing Impulse repository link: $locale"
    }
    if (!$strings['Pins'] -or $window.FindName('PinsLabel').Text -ne $strings['Pins']) { throw "Missing 3D pins: $locale" }
    if ($window.WindowStyle -ne 'None') { throw 'Expected custom title bar.' }
    $window.FindName('MinimizeButton').RaiseEvent([Windows.RoutedEventArgs]::new([Windows.Controls.Button]::ClickEvent))
    if ($window.WindowState -ne 'Minimized') { throw 'Minimize failed.' }
    $window.FindName('CloseButton').RaiseEvent([Windows.RoutedEventArgs]::new([Windows.Controls.Button]::ClickEvent))
    if ($app.Windows -contains $window) { throw 'Close failed.' }
    if ($locale -ne 'ko-KR') { [void]$dictionaries.Remove($strings) }
}

Add-Type -ReferencedAssemblies System.Net.Http, System.IO.Compression, WindowsBase -Path "$PSScriptRoot\tests\impulse.cs"
$dir = [IO.Directory]::CreateDirectory((Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid()))).FullName
try {
    $window = [Activator]::CreateInstance($windowType)
    $state = @{ closed = $false }
    $window.add_Closed({ $state.closed = $true })
    $button = $window.FindName('DownloadButton')
    $status = $window.FindName('Status')
    $start = [ReleaseFixture]::Run($window, $dir, 'interrupted')
    if ($start -or $state.closed -or !$button.IsEnabled -or $status.Text -ne $strings['NetworkError']) {
        throw "Network failure handling: $($status.Text)"
    }
    foreach ($failure in 'corrupt','truncated','unexpected') {
        $start = [ReleaseFixture]::Run($window, $dir, $failure)
        if ($start -or $state.closed -or !$button.IsEnabled -or $status.Text -ne $strings['InvalidArchive'] -or
            [IO.Directory]::GetFiles($dir).Count) { throw "Invalid release handling: $failure ($($status.Text))" }
    }
    $start = [ReleaseFixture]::Run($window, $dir, 'blocked')
    if ($start.FileName -ne "$dir\Impulse.exe" -or $state.closed -or !$button.IsEnabled -or
        $status.Text -ne ($strings['LaunchError'] -f 'Impulse.exe')) { throw "Launch failure handling: $($status.Text)" }

    [IO.File]::WriteAllText("$dir\Impulse.exe", 'keep')
    $start = [ReleaseFixture]::Run($window, $dir, 'success')
    if (!$state.closed -or $start.WorkingDirectory -ne $dir -or !$start.UseShellExecute -or
        $start.FileName -ne "$dir\Impulse (1).exe" -or [IO.File]::ReadAllText($start.FileName) -ne 'fixture' -or
        [IO.File]::ReadAllText("$dir\Impulse.exe") -ne 'keep' -or [IO.Directory]::GetFiles($dir).Count -ne 2) {
        throw 'The verified executable must start without overwriting an existing file or leaving an archive.'
    }
} finally {
    [IO.Directory]::Delete($dir, $true)
}
Write-Host 'Passed: desktop isolation, 13 locales, fallback, release integrity, extraction, retry and launch handoff.'
