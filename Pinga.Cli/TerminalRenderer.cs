using System.Runtime.InteropServices;
using System.Text;
using Pinga.Core;

namespace Pinga.Cli;

internal sealed class TerminalRenderer : IDisposable
{
    private static readonly char[] SparkChars = ['▁', '▂', '▃', '▄', '▅', '▆', '▇', '█'];

    private const string Reset = "\x1b[0m";
    private const string Dim = "\x1b[90m";
    private const string Bold = "\x1b[1m";
    private const string Green = "\x1b[92m";
    private const string Yellow = "\x1b[93m";
    private const string Red = "\x1b[91m";
    private const string Cyan = "\x1b[96m";
    private const string ClearEol = "\x1b[K";
    private const string ClearBelow = "\x1b[J";
    private const string HideCursor = "\x1b[?25l";
    private const string ShowCursor = "\x1b[?25h";

    private readonly bool _useAnsi;
    private bool _initialized;
    private bool _disposed;

    public TerminalRenderer()
    {
        Console.OutputEncoding = Encoding.UTF8;
        _useAnsi = !Console.IsOutputRedirected && EnableVirtualTerminal();
    }

    public void Begin()
    {
        if (_initialized) return;
        _initialized = true;

        if (_useAnsi)
        {
            Console.Write(HideCursor);
            Console.Clear();
        }
    }

    private string Ansi(string code) => _useAnsi ? code : string.Empty;

    public void RenderSparklineView(IReadOnlyList<Target> targets, int intervalMs, DateTime startUtc)
    {
        var sb = new StringBuilder(2048);

        if (_useAnsi)
        {
            sb.Append("\x1b[H"); // Cursor home (no flicker)
        }

        var uptime = DateTime.UtcNow - startUtc;
        int windowWidth = SafeWindowWidth();
        int sparkWidth = Math.Clamp(windowWidth - 78, 12, 48);

        string reset = Ansi(Reset);
        string dim = Ansi(Dim);
        string bold = Ansi(Bold);
        string cyan = Ansi(Cyan);
        string clearEol = Ansi(ClearEol);

        sb.Append($"{bold}{cyan}PINGA{reset} {dim}| interval {intervalMs}ms | uptime {uptime:hh\\:mm\\:ss} | Ctrl+C to quit{reset}{clearEol}\n");
        sb.Append($"{dim}{new string('─', Math.Min(windowWidth - 1, 120))}{reset}{clearEol}\n");
        sb.Append($"{dim}{"HOST",-18} {"IP",-15} {"LAST",7} {"AVG",7} {"MIN",6} {"MAX",6} {"LOSS",6}  GRAPH{reset}{clearEol}\n");

        foreach (var target in targets)
        {
            var stats = target.GetStats(rollingWindow: 50);
            var samples = target.GetSamplesSnapshot();

            string name = Truncate(target.Name, 18);
            string ip = Truncate(target.IP?.ToString() ?? "resolving...", 15);

            string lastStr = FormatLast(stats.LastSample);
            string avgStr = stats.RollingAverageMs >= 0 ? $"{stats.RollingAverageMs,5:F1}ms" : "    -- ";
            string minStr = stats.MinPingMs >= 0 ? $"{stats.MinPingMs,4}ms" : "   -- ";
            string maxStr = stats.MaxPingMs >= 0 ? $"{stats.MaxPingMs,4}ms" : "   -- ";
            double loss = stats.TotalPings > 0 ? 100.0 - stats.SuccessRate : 0.0;
            string lossColor = Ansi(loss > 5 ? Red : loss > 0 ? Yellow : Dim);
            string lossStr = $"{lossColor}{loss,5:F1}%{reset}";

            string spark = BuildSparkline(samples, sparkWidth);
            string hexColor = HexToAnsiForeground(target.Colour);

            sb.Append($"{hexColor}{name,-18}{reset} {dim}{ip,-15}{reset} {lastStr} {avgStr} {minStr} {maxStr} {lossStr}  {spark}{clearEol}\n");
        }

        sb.Append(Ansi(ClearBelow));
        Console.Write(sb.ToString());
    }

    /// <summary>
    /// Detailed PingaGPT9-style summary + 5x10 numeric grid per host.
    /// </summary>
    public void RenderTableView(IReadOnlyList<Target> targets, int intervalMs, DateTime startUtc)
    {
        var sb = new StringBuilder(4096);

        if (_useAnsi)
        {
            sb.Append("\x1b[H");
        }

        string reset = Ansi(Reset);
        string dim = Ansi(Dim);
        string bold = Ansi(Bold);
        string cyan = Ansi(Cyan);
        string red = Ansi(Red);
        string clearEol = Ansi(ClearEol);

        var uptime = DateTime.UtcNow - startUtc;
        sb.Append($"{bold}{cyan}PINGA{reset} {dim}[table mode] | interval {intervalMs}ms | uptime {uptime:hh\\:mm\\:ss} | Ctrl+C to quit{reset}{clearEol}\n\n");

        foreach (var target in targets)
        {
            var stats = target.GetStats(rollingWindow: 50);
            var samples = target.GetSamplesSnapshot();
            string hexColor = HexToAnsiForeground(target.Colour);
            string ip = target.IP?.ToString() ?? "unresolved";

            sb.Append($"{hexColor}--- {target.Name} ({target.Hostname} -> {ip}) ---{reset}{clearEol}\n");
            sb.Append($"Pings: {stats.SuccessfulPings}/{stats.TotalPings} ({stats.SuccessRate:F2}%) | ");
            sb.Append($"Rolling Avg: {(stats.RollingAverageMs >= 0 ? $"{stats.RollingAverageMs:F2}ms" : "--")} | ");
            sb.Append($"All-Time Avg: {(stats.AllTimeAverageMs >= 0 ? $"{stats.AllTimeAverageMs:F2}ms" : "--")} | ");
            sb.Append($"Min/Max: {(stats.MinPingMs >= 0 ? $"{stats.MinPingMs}/{stats.MaxPingMs}ms" : "--")}{clearEol}\n");

            const int cols = 10;
            const int maxSlots = 50;
            int startIdx = Math.Max(0, samples.Length - maxSlots);
            int count = samples.Length - startIdx;
            int rows = Math.Max(1, (count + cols - 1) / cols);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int idx = r * cols + c;
                    if (idx < count)
                    {
                        var s = samples[startIdx + idx];
                        if (s.IsSuccess)
                        {
                            sb.Append($"{Ansi(LatencyColor(s.RoundtripMs))}{s.RoundtripMs,5}ms{reset} ");
                        }
                        else if (s.Status == PingStatus.Pending)
                        {
                            sb.Append($"{dim}   ... {reset} ");
                        }
                        else
                        {
                            sb.Append($"{red}   T/O {reset} ");
                        }
                    }
                }
                sb.Append($"{clearEol}\n");
            }
            sb.Append($"{clearEol}\n");
        }

        sb.Append(Ansi(ClearBelow));
        Console.Write(sb.ToString());
    }

    private string FormatLast(PingSample? sample)
    {
        string reset = Ansi(Reset);
        if (sample is null) return $"{Ansi(Dim)}    -- {reset}";
        if (sample.Value.IsSuccess)
        {
            long ms = sample.Value.RoundtripMs;
            return $"{Ansi(LatencyColor(ms))}{ms,5}ms{reset}";
        }
        return sample.Value.Status == PingStatus.Pending
            ? $"{Ansi(Dim)}   ... {reset}"
            : $"{Ansi(Red)}   T/O {reset}";
    }

    private string BuildSparkline(PingSample[] samples, int width)
    {
        string reset = Ansi(Reset);
        string dim = Ansi(Dim);
        string red = Ansi(Red);

        if (samples.Length == 0)
        {
            return $"{dim}{new string('·', width)}{reset}";
        }

        int start = Math.Max(0, samples.Length - width);
        int sliceLen = samples.Length - start;

        long maxMs = 50; // floor so low-latency jitter doesn't look dramatic
        for (int i = start; i < samples.Length; i++)
        {
            if (samples[i].IsSuccess && samples[i].RoundtripMs > maxMs)
            {
                maxMs = samples[i].RoundtripMs;
            }
        }

        var sb = new StringBuilder(width * 8);
        int pad = width - sliceLen;
        if (pad > 0)
        {
            sb.Append(dim);
            sb.Append('·', pad);
            sb.Append(reset);
        }

        for (int i = start; i < samples.Length; i++)
        {
            var s = samples[i];
            if (s.IsSuccess)
            {
                int bucket = (int)Math.Clamp(
                    Math.Round((double)s.RoundtripMs / maxMs * (SparkChars.Length - 1)),
                    0,
                    SparkChars.Length - 1);
                sb.Append(Ansi(LatencyColor(s.RoundtripMs)));
                sb.Append(SparkChars[bucket]);
            }
            else if (s.Status == PingStatus.Pending)
            {
                sb.Append(dim);
                sb.Append('·');
            }
            else
            {
                sb.Append(red);
                sb.Append('×');
            }
        }

        sb.Append(reset);
        return sb.ToString();
    }

    private static string LatencyColor(long ms) => ms switch
    {
        < 50 => Green,
        < 150 => Yellow,
        _ => Red
    };

    private string HexToAnsiForeground(string hex)
    {
        if (!_useAnsi) return string.Empty;
        string clean = Target.NormalizeHexColour(hex);
        int r = Convert.ToInt32(clean[0..2], 16);
        int g = Convert.ToInt32(clean[2..4], 16);
        int b = Convert.ToInt32(clean[4..6], 16);
        return $"\x1b[38;2;{r};{g};{b}m";
    }

    private static string Truncate(string s, int maxLen) =>
        s.Length <= maxLen ? s : s[..(maxLen - 1)] + "…";

    private static int SafeWindowWidth()
    {
        try
        {
            return Console.WindowWidth > 0 ? Console.WindowWidth : 100;
        }
        catch
        {
            return 100;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (_useAnsi && _initialized)
        {
            Console.Write($"{Reset}{ShowCursor}\n");
        }
    }

    #region Windows ANSI Virtual Terminal Enable

    private const int STD_OUTPUT_HANDLE = -11;
    private const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

    private static bool EnableVirtualTerminal()
    {
        if (!OperatingSystem.IsWindows())
        {
            return true;
        }

        try
        {
            var handle = GetStdHandle(STD_OUTPUT_HANDLE);
            if (!GetConsoleMode(handle, out uint mode))
            {
                return false;
            }
            return SetConsoleMode(handle, mode | ENABLE_VIRTUAL_TERMINAL_PROCESSING);
        }
        catch
        {
            return false;
        }
    }

    #endregion
}
