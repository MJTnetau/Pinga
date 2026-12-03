namespace Pinga.Core;

public readonly record struct TargetConfig(string Name, string Hostname, string Colour, int IntervalMs = 500);

public static class ConfigStore
{
    public static readonly string[] DefaultPalette =
    [
        "00BCF2", // Cyan
        "5BE362", // Green
        "F96706", // Orange
        "A98DF1", // Lavender
        "FF0080", // Magenta
        "FFFF00", // Yellow
        "11D5DF", // Teal
        "FE0406", // Red
    ];

    public static string GetPaletteColour(int index)
    {
        return DefaultPalette[Math.Abs(index) % DefaultPalette.Length];
    }

    /// <summary>
    /// Resolves config.txt: uses a local config.txt beside the executable if present,
    /// otherwise stores under %APPDATA%\Pinga\config.txt so launching from any working directory works.
    /// </summary>
    public static string GetDefaultConfigPath()
    {
        string localPath = Path.Combine(AppContext.BaseDirectory, "config.txt");
        if (File.Exists(localPath))
        {
            return localPath;
        }

        string appDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Pinga");

        return Path.Combine(appDataDir, "config.txt");
    }

    public static List<TargetConfig> Load(string? path = null)
    {
        string resolvedPath = string.IsNullOrWhiteSpace(path) ? GetDefaultConfigPath() : path;
        var list = new List<TargetConfig>();

        if (!File.Exists(resolvedPath))
        {
            return list;
        }

        int colorIdx = 0;
        foreach (var rawLine in File.ReadLines(resolvedPath))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
            {
                continue;
            }

            var parts = line.Split(',');
            if (parts.Length < 2)
            {
                continue;
            }

            string name = parts[0].Trim();
            string hostname = parts[1].Trim();
            string colour = parts.Length >= 3
                ? Target.NormalizeHexColour(parts[2])
                : GetPaletteColour(colorIdx);

            int intervalMs = 500;
            if (parts.Length >= 4 && int.TryParse(parts[3].Trim(), out int parsedVal) && parsedVal > 0)
            {
                // Backward-compatible: small legacy multiplier values (<= 20) convert to ms * 100
                intervalMs = parsedVal <= 20 ? parsedVal * 100 : parsedVal;
                intervalMs = Math.Clamp(intervalMs, PingManager.TickResolutionMs, 60_000);
            }

            if (!string.IsNullOrEmpty(hostname))
            {
                list.Add(new TargetConfig(
                    string.IsNullOrEmpty(name) ? hostname : name,
                    hostname,
                    colour,
                    intervalMs));
                colorIdx++;
            }
        }

        return list;
    }

    public static void Save(IEnumerable<Target> targets, string? path = null)
    {
        string resolvedPath = string.IsNullOrWhiteSpace(path) ? GetDefaultConfigPath() : path;
        string? dir = Path.GetDirectoryName(resolvedPath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        var lines = targets.Select(t => $"{t.Name},{t.Hostname},{Target.NormalizeHexColour(t.Colour)},{t.IntervalMs}");
        File.WriteAllLines(resolvedPath, lines);
    }

    public static List<TargetConfig> GetDefaultTargets() =>
    [
        new("Router", "10.1.1.1", "00BCF2", 100),
        new("Cloudflare", "1.1.1.1", "5BE362", 500),
        new("Google DNS", "8.8.8.8", "F96706", 500),
        new("Quad9", "9.9.9.9", "A98DF1", 1000),
        new("Cisco", "cisco.com", "FF0080", 1000),
    ];
}

