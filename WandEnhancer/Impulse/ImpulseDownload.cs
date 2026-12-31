using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace WandEnhancer.Impulse
{
    internal static class ImpulseDownload
    {
        private const string Repository = "tweak-for-me/impulse";
        private const string Releases = "https://api.github.com/repos/" + Repository + "/releases/";
        public const string Source = "github.com/" + Repository;

        [DataContract]
        private sealed class Release
        {
            [DataMember(Name = "assets")] public Asset[] Assets { get; set; }
        }

        [DataContract]
        private sealed class Asset
        {
            [DataMember(Name = "id")] public long Id { get; set; }
            [DataMember(Name = "name")] public string Name { get; set; }
            [DataMember(Name = "size")] public long Size { get; set; }
            [DataMember(Name = "digest")] public string Digest { get; set; }
        }

        public static async Task<string> DownloadAsync(HttpClient client, string directory, IProgress<int> progress, CancellationToken token)
        {
            client.DefaultRequestHeaders.UserAgent.ParseAdd("ReleaseDownloader/1.0");
            var asset = await LatestAsync(client, token);
            using (var archive = new MemoryStream((int)asset.Size))
            {
                try
                {
                    await FetchAsync(client, asset, archive, progress, token);
                }
                catch (IOException error)
                {
                    throw new HttpRequestException("Impulse.zip", error);
                }

                archive.Position = 0;
                using (var sha = SHA256.Create())
                {
                    var hash = BitConverter.ToString(sha.ComputeHash(archive)).Replace("-", "");
                    if (!string.Equals("sha256:" + hash, asset.Digest, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException();
                }
                archive.Position = 0;
                return await ExtractAsync(archive, directory, token);
            }
        }

        private static async Task<Asset> LatestAsync(HttpClient client, CancellationToken token)
        {
            using (var metadata = await client.GetAsync(Releases + "latest", token))
            {
                metadata.EnsureSuccessStatusCode();
                var serializer = new DataContractJsonSerializer(typeof(Release));
                var release = (Release)serializer.ReadObject(await metadata.Content.ReadAsStreamAsync());
                var asset = release?.Assets?.FirstOrDefault(a => a?.Name == "Impulse.zip");
                if (asset == null || asset.Id <= 0 || asset.Size <= 0 || asset.Size > 128 * 1024 * 1024 || asset.Digest == null)
                    throw new InvalidDataException();
                return asset;
            }
        }

        private static async Task FetchAsync(HttpClient client, Asset asset, Stream archive, IProgress<int> progress, CancellationToken token)
        {
            // Pin the transfer to the asset whose digest we just read, even during a release.
            using (var request = new HttpRequestMessage(HttpMethod.Get, Releases + "assets/" + asset.Id))
            {
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/octet-stream"));
                using (var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token))
                {
                    response.EnsureSuccessStatusCode();
                    using (var source = await response.Content.ReadAsStreamAsync())
                    using (token.Register(source.Dispose))
                        await CopyAsync(source, archive, asset.Size, progress, token);
                }
            }
        }

        private static async Task CopyAsync(Stream source, Stream target, long size, IProgress<int> progress, CancellationToken token)
        {
            var buffer = new byte[81920];
            int count;
            int percent = 0;
            while ((count = await source.ReadAsync(buffer, 0, buffer.Length, token)) > 0)
            {
                if (target.Position + count > size) throw new InvalidDataException();
                target.Write(buffer, 0, count);
                int next = (int)(target.Position * 100 / size);
                if (next != percent) progress?.Report(next);
                percent = next;
            }
            if (target.Position != size) throw new InvalidDataException();
        }

        private static async Task<string> ExtractAsync(Stream archive, string directory, CancellationToken token)
        {
            using (var zip = new ZipArchive(archive, ZipArchiveMode.Read))
            {
                var entry = zip.GetEntry("Impulse.exe");
                if (zip.Entries.Count != 1 || entry == null || entry.Length <= 0 || entry.Length > 512 * 1024 * 1024)
                    throw new InvalidDataException();

                var temp = Path.Combine(directory, Path.GetRandomFileName() + ".part");
                var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                try
                {
                    using (file)
                    using (var input = entry.Open())
                        await CopyAsync(input, file, entry.Length, null, token);
                    token.ThrowIfCancellationRequested();
                    InternetFile.Mark(temp);
                    return Publish(temp, directory);
                }
                finally
                {
                    File.Delete(temp);
                }
            }
        }

        private static string Publish(string temp, string directory)
        {
            for (int i = 0; ; i++)
            {
                var path = Path.Combine(directory, i == 0 ? "Impulse.exe" : $"Impulse ({i}).exe");
                if (Directory.Exists(path)) continue;
                try
                {
                    File.Move(temp, path);
                    return path;
                }
                catch (IOException) when (File.Exists(path)) { }
            }
        }
    }
}
