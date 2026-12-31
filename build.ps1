param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (!(Test-Path $vswhere)) {
    throw 'Install Visual Studio or Build Tools with .NET desktop development.'
}

$msbuild = & $vswhere -latest -prerelease -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\Current\Bin\MSBuild.exe'
if (!$msbuild) { throw 'MSBuild was not found.' }

$buildArgs = @('/nologo', '/verbosity:minimal', "/p:Configuration=$Configuration", '/p:Platform=Any CPU')
# Some targeting packs are installed but not registered with MSBuild.
$root = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework'
if (Test-Path "$root\.NETFramework\v4.8\RedistList\FrameworkList.xml") {
    $buildArgs += "/p:TargetFrameworkRootPath=$root"
}

& $msbuild "$PSScriptRoot\Wand-Enhancer.sln" @buildArgs
if ($LASTEXITCODE) { throw 'Build failed.' }

$assembly = "$PSScriptRoot\WandEnhancer\bin\$Configuration\WandEnhancer.exe"
& powershell.exe -NoProfile -NonInteractive -STA -ExecutionPolicy Bypass -File "$PSScriptRoot\scripts\test-impulse.ps1" -AssemblyPath $assembly
if ($LASTEXITCODE) { throw 'Impulse checks failed.' }

Write-Host "Build completed successfully ($Configuration)." -ForegroundColor Green
