using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

public sealed class ReleaseFixture : HttpMessageHandler
{
    private readonly byte[] _zip;
    private readonly string _metadata;
    private readonly bool _interrupted;

    private sealed class InterruptedStream : MemoryStream
    {
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken token)
        {
            throw new IOException("Connection lost");
        }
    }

    private ReleaseFixture(string scenario)
    {
        _interrupted = scenario == "interrupted";
        using (var buffer = new MemoryStream())
        {
            using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, true))
            using (var writer = new StreamWriter(zip.CreateEntry(scenario == "unexpected" ? "Other.exe" : "Impulse.exe").Open()))
                writer.Write("fixture");
            _zip = buffer.ToArray();
        }
        using (var sha = SHA256.Create())
        {
            var hash = BitConverter.ToString(sha.ComputeHash(_zip)).Replace("-", "").ToLowerInvariant();
            _metadata = "{\"assets\":[{\"name\":\"other.zip\"},{\"id\":42,\"name\":\"Impulse.zip\",\"size\":" + _zip.Length +
                        ",\"digest\":\"sha256:" + hash + "\"}]}";
        }
        if (scenario == "corrupt") _zip[_zip.Length - 1] ^= 1;
        if (scenario == "truncated") Array.Resize(ref _zip, _zip.Length - 1);
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        const string root = "https://api.github.com/repos/tweak-for-me/impulse/releases/";
        var url = request.RequestUri.AbsoluteUri;
        var response = new HttpResponseMessage();
        if (url == root + "latest") response.Content = new StringContent(_metadata);
        else if (url == root + "assets/42" && request.Headers.Accept.ToString() == "application/octet-stream")
            response.Content = _interrupted ? (HttpContent)new StreamContent(new InterruptedStream()) : new ByteArrayContent(_zip);
        else throw new Exception("Unexpected request: " + url);
        return Task.FromResult(response);
    }

    public static ProcessStartInfo Run(object window, string directory, string scenario)
    {
        var method = window.GetType().GetMethod("DownloadAndLaunchAsync", BindingFlags.NonPublic | BindingFlags.Instance);
        ProcessStartInfo started = null;
        Func<ProcessStartInfo, Process> start = info => {
            started = info;
            return scenario == "blocked" ? null : new Process();
        };
        using (var client = new HttpClient(new ReleaseFixture(scenario)))
        {
            var frame = new DispatcherFrame();
            Task operation = null;
            Dispatcher.CurrentDispatcher.BeginInvoke(new Action(async () => {
                operation = (Task)method.Invoke(window, new object[] { client, directory, start });
                try { await operation; }
                finally { frame.Continue = false; }
            }));
            Dispatcher.PushFrame(frame);
            operation.GetAwaiter().GetResult();
        }
        return started;
    }
}
