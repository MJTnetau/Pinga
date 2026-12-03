using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Pinga.Core;

namespace Pinga.Gui;

/// <summary>
/// Sleek, double-buffered target list displayed in the right-hand column beside the graph.
/// Clicking a target selects it; clicking it again or clicking empty space deselects it.
/// </summary>
public sealed class TargetListCanvas : Control
{
    private static readonly Color BgColor = Color.FromArgb(14, 15, 18);
    private static readonly Color HoverBg = Color.FromArgb(30, 34, 42);
    private static readonly Color SelectedBg = Color.FromArgb(36, 42, 54);
    private static readonly Color MutedTextColor = Color.FromArgb(150, 158, 172);

    private readonly SolidBrush _hoverBrush = new(HoverBg);
    private readonly SolidBrush _selectedBrush = new(SelectedBg);
    private readonly SolidBrush _mutedTextBrush = new(MutedTextColor);
    private readonly SolidBrush _scrollThumbBrush = new(Color.FromArgb(72, 78, 92));
    private readonly Font _subFont = new("Segoe UI", 7.5f, FontStyle.Regular);
    private readonly Font _nameFont = new("Segoe UI", 8.5f, FontStyle.Regular);
    private readonly Font _nameBoldFont = new("Segoe UI", 8.5f, FontStyle.Bold);
    private readonly Dictionary<(string Hex, byte Alpha), SolidBrush> _brushCache = new();
    private readonly List<(int TargetId, Rectangle Bounds)> _hitBoxes = new();

    private IReadOnlyList<Target> _targets = Array.Empty<Target>();
    private int _hoveredTargetId = -1;
    private int _scrollOffset;

    public int SelectedTargetId { get; set; } = -1;
    public bool CompactMode { get; set; }

    public event Action<int>? TargetClicked;
    public event Action<int>? TargetDoubleClicked;

    public TargetListCanvas()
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

    public void SetTargets(IReadOnlyList<Target> targets)
    {
        _targets = targets;
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int newHover = HitTest(e.Location);
        if (newHover != _hoveredTargetId)
        {
            _hoveredTargetId = newHover;
            Cursor = newHover >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoveredTargetId != -1)
        {
            _hoveredTargetId = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left) return;

        int clicked = HitTest(e.Location);
        if (clicked >= 0)
        {
            int next = SelectedTargetId == clicked ? -1 : clicked;
            SelectedTargetId = next;
            TargetClicked?.Invoke(next);
            Invalidate();
        }
        else if (SelectedTargetId != -1)
        {
            SelectedTargetId = -1;
            TargetClicked?.Invoke(-1);
            Invalidate();
        }
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        if (e.Button != MouseButtons.Left) return;

        int clicked = HitTest(e.Location);
        if (clicked >= 0)
        {
            SelectedTargetId = clicked;
            TargetDoubleClicked?.Invoke(clicked);
            Invalidate();
        }
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        ScrollBy(e.Delta);
    }

    public void ScrollBy(int wheelDelta)
    {
        int maxScroll = GetMaxScrollOffset();
        if (maxScroll <= 0)
        {
            if (_scrollOffset != 0)
            {
                _scrollOffset = 0;
                Invalidate();
            }
            return;
        }

        int step = RowHeight;
        int next = Math.Clamp(_scrollOffset - Math.Sign(wheelDelta) * step, 0, maxScroll);
        if (next != _scrollOffset)
        {
            _scrollOffset = next;
            Invalidate();
        }
    }

    private int TopPadding => CompactMode ? 8 : 14;
    private int RowHeight => CompactMode ? 22 : 34;

    private int GetTotalContentHeight() => TopPadding + _targets.Count * RowHeight + 6;

    private int GetMaxScrollOffset() => Math.Max(0, GetTotalContentHeight() - ClientSize.Height);

    private int HitTest(Point pt)
    {
        foreach (var (targetId, bounds) in _hitBoxes)
        {
            if (bounds.Contains(pt)) return targetId;
        }
        return -1;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BgColor);

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        _hitBoxes.Clear();

        int totalHeight = GetTotalContentHeight();
        int maxScroll = Math.Max(0, totalHeight - ClientSize.Height);
        if (_scrollOffset > maxScroll) _scrollOffset = maxScroll;
        if (_scrollOffset < 0) _scrollOffset = 0;

        bool hasScroll = maxScroll > 0;
        int padLeft = 8;
        int padRight = hasScroll ? 12 : 8;
        int rowHeight = RowHeight;
        int y = TopPadding - _scrollOffset;
        int rowWidth = Math.Max(40, ClientSize.Width - padLeft - padRight);

        foreach (var target in _targets)
        {
            int rowBottom = y + rowHeight;
            if (rowBottom >= 0 && y <= ClientSize.Height)
            {
                var rowRect = new Rectangle(padLeft, y, rowWidth, rowHeight - 2);
                _hitBoxes.Add((target.Id, rowRect));

                var stats = target.GetStats(50);
                bool isSelected = SelectedTargetId == target.Id;
                bool isHovered = _hoveredTargetId == target.Id;
                bool dimmed = SelectedTargetId != -1 && !isSelected;

                if (isSelected)
                {
                    g.FillRectangle(_selectedBrush, rowRect);
                }
                else if (isHovered)
                {
                    g.FillRectangle(_hoverBrush, rowRect);
                }

                byte alpha = dimmed ? (byte)95 : (byte)255;
                var swatchBrush = GetBrush(target.Colour, alpha);
                g.FillEllipse(swatchBrush, rowRect.Left + 5, rowRect.Top + 6, 7, 7);

                string latest = stats.LastSample is { IsSuccess: true } s
                    ? $"{s.RoundtripMs}ms"
                    : stats.LastSample?.Status == PingStatus.Pending ? "…" : "T/O";

                var nameFont = isSelected ? _nameBoldFont : _nameFont;
                var textBrush = GetBrush(target.Colour, alpha);
                g.DrawString(target.Name, nameFont, textBrush, rowRect.Left + 16, rowRect.Top + 1);

                var latestSize = g.MeasureString(latest, nameFont);
                g.DrawString(latest, nameFont, textBrush, rowRect.Right - latestSize.Width - 3, rowRect.Top + 1);

                if (!CompactMode)
                {
                    string rateLabel = $"{target.IntervalMs}ms";
                    string sub = stats.RollingAverageMs >= 0
                        ? $"avg {stats.RollingAverageMs:0.0}ms  @{rateLabel}"
                        : $"{target.IP?.ToString() ?? target.Hostname}  @{rateLabel}";
                    g.DrawString(sub, _subFont, _mutedTextBrush, rowRect.Left + 16, rowRect.Top + 16);
                }
            }

            y += rowHeight;
        }

        // Subtle 3px scroll indicator along the right edge when overflowing
        if (hasScroll && ClientSize.Height > 20)
        {
            int trackHeight = ClientSize.Height - 8;
            int thumbHeight = Math.Max(20, (int)Math.Round((double)ClientSize.Height / totalHeight * trackHeight));
            int thumbTop = 4 + (int)Math.Round((double)_scrollOffset / maxScroll * (trackHeight - thumbHeight));
            g.FillRectangle(_scrollThumbBrush, ClientSize.Width - 5, thumbTop, 3, thumbHeight);
        }
    }

    private SolidBrush GetBrush(string hex, byte alpha)
    {
        var key = (hex, alpha);
        if (!_brushCache.TryGetValue(key, out var brush))
        {
            var baseColor = ColorTranslator.FromHtml("#" + Target.NormalizeHexColour(hex));
            brush = new SolidBrush(Color.FromArgb(alpha, baseColor));
            _brushCache[key] = brush;
        }
        return brush;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _hoverBrush.Dispose();
            _selectedBrush.Dispose();
            _mutedTextBrush.Dispose();
            _scrollThumbBrush.Dispose();
            _subFont.Dispose();
            _nameFont.Dispose();
            _nameBoldFont.Dispose();
            foreach (var b in _brushCache.Values) b.Dispose();
            _brushCache.Clear();
        }
        base.Dispose(disposing);
    }
}

