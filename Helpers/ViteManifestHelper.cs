using System.Text.Json;
using System.Text.Json.Serialization;

namespace BookManagementSystem.Helpers;

/// <summary>
/// Reads Vite's generated manifest.json (build.manifest = true in vite.config.js)
/// so we can render the correct hashed script/css tags in production, without
/// depending on any Laravel-specific tooling.
/// </summary>
public static class ViteManifestHelper
{
    private class ManifestEntry
    {
        [JsonPropertyName("file")]
        public string File { get; set; } = "";

        [JsonPropertyName("css")]
        public List<string>? Css { get; set; }
    }

    private static Dictionary<string, ManifestEntry>? _cache;

    private static Dictionary<string, ManifestEntry> LoadManifest(string webRootPath)
    {
        if (_cache != null) return _cache;

        // Vite 5 writes the manifest to <outDir>/.vite/manifest.json by default.
        var path = Path.Combine(webRootPath, "build", ".vite", "manifest.json");
        if (!File.Exists(path))
        {
            path = Path.Combine(webRootPath, "build", "manifest.json");
        }

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Vite manifest not found at '{path}'. Run 'npm run build' first.");
        }

        var json = File.ReadAllText(path);
        _cache = JsonSerializer.Deserialize<Dictionary<string, ManifestEntry>>(json)
                 ?? new Dictionary<string, ManifestEntry>();

        return _cache;
    }

    public static (string ScriptSrc, List<string> CssHrefs) GetAsset(string webRootPath, string entry)
    {
        var manifest = LoadManifest(webRootPath);

        if (!manifest.TryGetValue(entry, out var value))
        {
            throw new KeyNotFoundException($"Vite manifest entry not found: {entry}");
        }

        var cssHrefs = (value.Css ?? new List<string>())
            .Select(css => $"/build/{css}")
            .ToList();

        return ($"/build/{value.File}", cssHrefs);
    }
}
