using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace Meadow.Horizon.Updates;

public sealed record AvailableUpdate(Version Version, Uri DownloadUrl, string Sha256, long Size, Uri ReleasePage);

public sealed class UpdateException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>Fragt GitHub nach dem neuesten Release und laedt es auf Wunsch. Installiert nichts von selbst.</summary>
public sealed class UpdateChecker
{
    public const string Repository = "BenjaminBiber/Meadow.Horizon";
    public const string AssetName = "Meadow.Horizon.exe";

    private const long MaxSize = 500L * 1024 * 1024;

    private readonly HttpClient _http;

    public UpdateChecker(HttpClient http)
    {
        _http = http;
        // GitHub verlangt einen User-Agent; er verraet bewusst nur das Programm.
        _http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("Meadow.Horizon", null));
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
    }

    /// <summary>Das neuere Release oder null. Selbst gebaute Staende (0.0.0-dev) melden nie ein Update.</summary>
    public async Task<AvailableUpdate?> CheckAsync(string currentVersion, CancellationToken cancellationToken)
    {
        if (ReleaseVersion.Parse(currentVersion) is not { } current)
        {
            return null;
        }

        try
        {
            using var response = await _http.GetAsync(
                $"https://api.github.com/repos/{Repository}/releases/latest", cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            var release = await response.Content.ReadFromJsonAsync<Release>(cancellationToken);
            return release is null ? null : Select(release, current);
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or TaskCanceledException
                                   && !cancellationToken.IsCancellationRequested)
        {
            throw new UpdateException($"GitHub ist nicht erreichbar: {ex.Message}", ex);
        }
    }

    /// <summary>Laedt die neue EXE nach <paramref name="target"/> und prueft ihre Pruefsumme.</summary>
    public async Task DownloadAsync(AvailableUpdate update, string target, CancellationToken cancellationToken)
    {
        try
        {
            using (var response = await _http.GetAsync(
                       update.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken))
            {
                response.EnsureSuccessStatusCode();
                await using var source = await response.Content.ReadAsStreamAsync(cancellationToken);
                await using var file = File.Create(target);
                await source.CopyToAsync(file, cancellationToken);
            }

            await using var written = File.OpenRead(target);
            var actual = Convert.ToHexStringLower(await SHA256.HashDataAsync(written, cancellationToken));
            if (written.Length != update.Size || !string.Equals(actual, update.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                throw new UpdateException("Die geladene Datei stimmt nicht mit dem Release überein. Es wurde nichts geändert.");
            }
        }
        catch (Exception ex)
        {
            File.Delete(target);
            if (ex is HttpRequestException or IOException)
            {
                throw new UpdateException($"Das Update ließ sich nicht laden: {ex.Message}", ex);
            }

            throw;
        }
    }

    internal static AvailableUpdate? Select(Release release, Version current)
    {
        const string prefix = "sha256:";
        if (release.Draft || release.Prerelease
            || ReleaseVersion.Parse(release.TagName) is not { } version || version <= current)
        {
            return null;
        }

        // Ohne Pruefsumme oder von fremder Adresse gibt es kein Update.
        var asset = release.Assets?.FirstOrDefault(a => a.Name == AssetName);
        return asset is { Digest: { } digest, DownloadUrl: { } url } && asset.Size is > 0 and <= MaxSize
               && digest.StartsWith(prefix, StringComparison.Ordinal)
               && url.AbsoluteUri.StartsWith($"https://github.com/{Repository}/releases/download/", StringComparison.OrdinalIgnoreCase)
            ? new AvailableUpdate(version, url, digest[prefix.Length..], asset.Size,
                new Uri($"https://github.com/{Repository}/releases/tag/{release.TagName}"))
            : null;
    }

    internal sealed record Release(
        [property: JsonPropertyName("tag_name")] string? TagName,
        [property: JsonPropertyName("draft")] bool Draft,
        [property: JsonPropertyName("prerelease")] bool Prerelease,
        [property: JsonPropertyName("assets")] IReadOnlyList<Asset>? Assets);

    internal sealed record Asset(
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("size")] long Size,
        [property: JsonPropertyName("digest")] string? Digest,
        [property: JsonPropertyName("browser_download_url")] Uri? DownloadUrl);
}
