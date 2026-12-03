using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Pinga.Core;

namespace Pinga.Gui;

/// <summary>
/// Dedicated double-buffered graph control. Paints directly in OnPaint with cached GDI+
/// resources so resizing is instant, crisp, and completely free of flicker or handle leaks.
/// </summary>
public sealed class GraphCanvas : Control
{
    private static readonly Color BgColor = Color.FromArgb(14, 15, 18);
    private static readonly Color GridColor = Color.FromArgb(30, 33, 40);
    private static readonly Color GridTextColor = Color.FromArgb(110, 118, 132);
    private static readonly Color TimeoutColor = Color.FromArgb(220, 235, 70, 70);

    private readonly Pen _gridPen = new(GridColor, 1.0f);
    private readonly Pen _timeoutPen = new(TimeoutColor, 1.5f);
    private readonly SolidBrush _gridTextBrush = new(GridTextColor);
    private readonly Font _axisFont = new("Segoe UI", 7.5f, FontStyle.Regular);

    // Cached per-color GDI+ resources keyed by (hex, alpha, widthTenths, dashed)
    private readonly Dictionary<(string Hex, byte Alpha, int WidthTenths, bool Dashed), Pen> _penCache = new();
    private readonly Dictionary<(string Hex, byte Alpha), SolidBrush> _brushCache = new();

    private IReadOnlyList<Target> _targets = Array.Empty<Target>();
    private long _currentRound;
    private double _smoothedMaxMs = 50.0;

    public int SelectedTargetId { get; set; } = -1;
    public bool ShowAverages { get; set; } = false;
    public bool AutoScaleY { get; set; } = true;
    public bool SqrtScaleY { get; set; } = false;
    public double FixedMaxMs { get; set; } = 100.0;
    public double CurrentMaxMs => _smoothedMaxMs;
    public bool CompactMode { get; set; }
    // 3px per 50ms tick = 60px/sec horizontal scroll speed across all targets
    public int PixelsPerTick { get; set; } = 3;

    public event Action<int>? TargetClicked;
    public event Action<bool, double>? ScaleChanged;

    public GraphCanvas()
    {
        SetStyle(
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.ResizeRedraw,
            true);
        UpdateStyles();

        BackColor = BgColor;
        Cursor = Cursors.Default;
    }

    public void SetTargets(IReadOnlyList<Target> targets, long currentRound)
    {
        _targets = targets;
        _currentRound = currentRound;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left) return;

        // Clicking empty graph area clears highlight
        if (SelectedTargetId != -1)
        {
            SelectedTargetId = -1;
            TargetClicked?.Invoke(-1);
            Invalidate();
        }
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        AdjustVerticalScale(e.Delta);
    }

    public void AdjustVerticalScale(int wheelDelta)
    {
        // Scrolling on the chart adjusts the fixed vertical scale (and disables auto-scale)
        if (AutoScaleY)
        {
            FixedMaxMs = Math.Max(20.0, NiceCeiling(_smoothedMaxMs));
            AutoScaleY = false;
        }

        double factor = wheelDelta > 0 ? 0.8 : 1.25;
        FixedMaxMs = Math.Clamp(Math.Round(FixedMaxMs * factor), 10.0, 5000.0);
        ScaleChanged?.Invoke(AutoScaleY, FixedMaxMs);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BgColor);

        int w = ClientSize.Width;
        int h = ClientSize.Height;
        if (w < 40 || h < 30) return;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        // Full-bleed chart area with no border; keep breathing space on the right for line endpoints
        var plot = new Rectangle(0, 0, w, h);
        int rightLeadPx = CompactMode ? 14 : 28;

        var targets = _targets;
        var snapshots = new (Target Target, PingSample[] Samples, TargetStats Stats)[targets.Count];
        long visibleMaxMs = 40;
        int maxVisibleRounds = Math.Max(2, (plot.Width - rightLeadPx) / Math.Max(1, PixelsPerTick));
        long minVisibleRound = _currentRound - maxVisibleRounds;

        for (int i = 0; i < targets.Count; i++)
        {
            var t = targets[i];
            var samples = t.GetSamplesSnapshot();
            var stats = t.GetStats(50);
            snapshots[i] = (t, samples, stats);

            for (int s = samples.Length - 1; s >= 0; s--)
            {
                if (samples[s].RoundIndex < minVisibleRound) break;
                if (samples[s].IsSuccess && samples[s].RoundtripMs > visibleMaxMs)
                {
                    visibleMaxMs = samples[s].RoundtripMs;
                }
            }
        }

        double yMax;
        if (AutoScaleY)
        {
            // Smoothly adapt Y-axis ceiling to visible data
            double targetCeiling = NiceCeiling(visibleMaxMs * 1.15);
            _smoothedMaxMs = _smoothedMaxMs + (targetCeiling - _smoothedMaxMs) * 0.25;
            if (Math.Abs(_smoothedMaxMs - targetCeiling) < 0.5)
            {
                _smoothedMaxMs = targetCeiling;
            }
            yMax = Math.Max(20.0, _smoothedMaxMs);
        }
        else
        {
            yMax = Math.Clamp(FixedMaxMs, 10.0, 5000.0);
            _smoothedMaxMs = yMax;
        }

        DrawGrid(g, plot, yMax);

        // Clip drawing to plot area
        var prevClip = g.Clip;
        g.SetClip(plot);

        if (ShowAverages)
        {
            DrawAverageLines(g, plot, snapshots, yMax);
        }

        DrawSeries(g, plot, snapshots, maxVisibleRounds, rightLeadPx, yMax);

        g.Clip = prevClip;
    }

    private static readonly double[] SqrtGridTicks = [0, 5, 10, 25, 50, 100, 150, 200, 300, 500, 750, 1000, 2000, 5000];

    private void DrawGrid(Graphics g, Rectangle plot, double yMax)
    {
        if (SqrtScaleY)
        {
            float lastLabelY = float.MaxValue;
            foreach (double ms in SqrtGridTicks)
            {
                if (ms > yMax * 1.01) break;

                float y = MapY(ms, yMax, plot);
                if (y < plot.Top - 1 || y > plot.Bottom + 1) continue;

                // Avoid crowding labels on small windows
                if (Math.Abs(lastLabelY - y) < 16f) continue;

                if (ms > 0)
                {
                    g.DrawLine(_gridPen, plot.Left, y, plot.Right, y);
                }

                string label = $"{ms:0}";
                var size = g.MeasureString(label, _axisFont);
                float labelY = ms == 0 ? y - size.Height - 1 : y - size.Height + 1;
                if (labelY < plot.Top + 2) labelY = y + 2;
                g.DrawString(label, _axisFont, _gridTextBrush, plot.Left + 6, labelY);
                lastLabelY = y;
            }
        }
        else
        {
            int gridLines = CompactMode ? 3 : 5;
            double step = NiceStep(yMax / gridLines);
            if (step <= 0) step = 10;

            for (double ms = 0; ms <= yMax + 0.01; ms += step)
            {
                float y = MapY(ms, yMax, plot);
                if (y < plot.Top - 1 || y > plot.Bottom + 1) continue;

                if (ms > 0)
                {
                    g.DrawLine(_gridPen, plot.Left, y, plot.Right, y);
                }

                string label = $"{ms:0}";
                var size = g.MeasureString(label, _axisFont);
                float labelY = ms == 0 ? y - size.Height - 1 : y - size.Height + 1;
                if (labelY < plot.Top + 2) labelY = y + 2;
                g.DrawString(label, _axisFont, _gridTextBrush, plot.Left + 6, labelY);
            }
        }
    }

    private void DrawAverageLines(
        Graphics g,
        Rectangle plot,
        (Target Target, PingSample[] Samples, TargetStats Stats)[] snapshots,
        double yMax)
    {
        foreach (var (target, _, stats) in snapshots)
        {
            if (stats.RollingAverageMs < 0) continue;

            bool isSelected = SelectedTargetId == target.Id;
            byte alpha = SelectedTargetId == -1 ? (byte)75 : (isSelected ? (byte)150 : (byte)30);
            var pen = GetPen(target.Colour, alpha, 1.0f, dashed: true);

            float y = MapY(stats.RollingAverageMs, yMax, plot);
            g.DrawLine(pen, plot.Left, y, plot.Right, y);
        }
    }

    private void DrawSeries(
        Graphics g,
        Rectangle plot,
        (Target Target, PingSample[] Samples, TargetStats Stats)[] snapshots,
        int maxVisibleRounds,
        int rightLeadPx,
        double yMax)
    {
        int stepX = Math.Max(1, PixelsPerTick);
        long minVisibleRound = _currentRound - maxVisibleRounds - 20; // small overscan so lines enter left edge smoothly

        // Draw non-selected targets first, then selected target on top
        foreach (var (target, samples, _) in snapshots.OrderBy(s => s.Target.Id == SelectedTargetId ? 1 : 0))
        {
            if (samples.Length == 0) continue;

            bool isSelected = SelectedTargetId == target.Id;
            bool dimmed = SelectedTargetId != -1 && !isSelected;

            byte alpha = dimmed ? (byte)55 : (byte)230;
            float width = isSelected ? 2.25f : 1.35f;
            var pen = GetPen(target.Colour, alpha, width, dashed: false);
            var dotBrush = GetBrush(target.Colour, alpha);

            int stepTicks = Math.Max(1, (int)Math.Round((double)target.IntervalMs / PingManager.TickResolutionMs));
            float prevX = 0, prevY = 0;
            long prevRound = -1;
            bool hasPrev = false;
            bool prevConnected = false;
            float lastGoodX = 0, lastGoodY = 0;
            bool hasLastGood = false;

            for (int i = 0; i < samples.Length; i++)
            {
                var sample = samples[i];
                if (sample.RoundIndex < minVisibleRound) continue;

                // Strictly align every target on the shared 50ms clock with breathing room before the right edge
                long ageRounds = Math.Max(0, _currentRound - sample.RoundIndex);
                float x = plot.Right - rightLeadPx - ageRounds * stepX;

                if (sample.IsSuccess)
                {
                    float y = MapY(sample.RoundtripMs, yMax, plot);
                    bool contiguous = hasPrev && (sample.RoundIndex - prevRound) <= stepTicks;
                    if (contiguous)
                    {
                        g.DrawLine(pen, prevX, prevY, x, y);
                        prevConnected = true;
                    }
                    else
                    {
                        // If the previous successful point was isolated between gaps, draw a dot so it remains visible
                        if (hasPrev && !prevConnected)
                        {
                            g.FillEllipse(dotBrush, prevX - 1.5f, prevY - 1.5f, 3f, 3f);
                        }
                        prevConnected = false;
                    }

                    prevX = x;
                    prevY = y;
                    prevRound = sample.RoundIndex;
                    hasPrev = true;
                    lastGoodX = x;
                    lastGoodY = y;
                    hasLastGood = true;
                }
                else
                {
                    // Draw a dot if the preceding good point was isolated before this gap
                    if (hasPrev && !prevConnected)
                    {
                        g.FillEllipse(dotBrush, prevX - 1.5f, prevY - 1.5f, 3f, 3f);
                    }

                    if (sample.Status == PingStatus.Pending)
                    {
                        // Reserved slot for an in-flight ping: leave a gap until it replies
                        g.DrawLine(_gridPen, x, plot.Bottom - 1, x, plot.Bottom - 5);
                    }
                    else
                    {
                        // Unreplied / timed-out ping: leave a gap in the line and mark with a red tick at the bottom
                        g.DrawLine(_timeoutPen, x, plot.Bottom - 1, x, plot.Bottom - 8);
                    }

                    hasPrev = false;
                    prevConnected = false;
                }
            }

            // Subtle endpoint dot on the most recent successful sample
            if (hasLastGood && !dimmed)
            {
                g.FillEllipse(dotBrush, lastGoodX - 2.5f, lastGoodY - 2.5f, 5f, 5f);
            }
        }
    }

    private float MapY(double ms, double yMax, Rectangle plot)
    {
        double clamped = Math.Clamp(ms, 0, yMax);
        double ratio = SqrtScaleY
            ? Math.Sqrt(clamped) / Math.Sqrt(yMax)
            : clamped / yMax;
        return (float)(plot.Bottom - 2 - ratio * (plot.Height - 6));
    }

    private static double NiceCeiling(double value)
    {
        if (value <= 25) return 25;
        if (value <= 50) return 50;
        if (value <= 100) return 100;
        if (value <= 200) return 200;
        if (value <= 500) return Math.Ceiling(value / 50.0) * 50.0;
        return Math.Ceiling(value / 100.0) * 100.0;
    }

    private static double NiceStep(double rawStep)
    {
        if (rawStep <= 5) return 5;
        if (rawStep <= 10) return 10;
        if (rawStep <= 25) return 25;
        if (rawStep <= 50) return 50;
        if (rawStep <= 100) return 100;
        return Math.Ceiling(rawStep / 50.0) * 50.0;
    }

    private Pen GetPen(string hex, byte alpha, float width, bool dashed)
    {
        var key = (hex, alpha, (int)Math.Round(width * 10), dashed);
        if (!_penCache.TryGetValue(key, out var pen))
        {
            var baseColor = ParseHex(hex);
            pen = new Pen(Color.FromArgb(alpha, baseColor), width)
            {
                LineJoin = LineJoin.Round,
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            if (dashed)
            {
                pen.DashStyle = DashStyle.Dash;
            }
            _penCache[key] = pen;
        }
        return pen;
    }

    private SolidBrush GetBrush(string hex, byte alpha)
    {
        var key = (hex, alpha);
        if (!_brushCache.TryGetValue(key, out var brush))
        {
            var baseColor = ParseHex(hex);
            brush = new SolidBrush(Color.FromArgb(alpha, baseColor));
            _brushCache[key] = brush;
        }
        return brush;
    }

    private static Color ParseHex(string hex)
    {
        string clean = Target.NormalizeHexColour(hex);
        return ColorTranslator.FromHtml("#" + clean);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _gridPen.Dispose();
            _timeoutPen.Dispose();
            _gridTextBrush.Dispose();
            _axisFont.Dispose();

            foreach (var p in _penCache.Values) p.Dispose();
            foreach (var b in _brushCache.Values) b.Dispose();
            _penCache.Clear();
            _brushCache.Clear();
        }
        base.Dispose(disposing);
    }
}

