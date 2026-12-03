using System.Runtime.InteropServices;
using Pinga.Core;

namespace Pinga.Gui;

public sealed class MainForm : Form
{
    private static readonly Color SurfaceDark = Color.FromArgb(14, 15, 18);
    private static readonly Color SidebarDark = Color.FromArgb(18, 20, 25);
    private static readonly Color PanelDark = Color.FromArgb(24, 27, 33);
    private static readonly Color InputDark = Color.FromArgb(34, 38, 46);
    private static readonly Color TextPrimary = Color.FromArgb(228, 232, 240);
    private static readonly Color TextMuted = Color.FromArgb(148, 156, 170);

    private readonly string? _configPath;
    private readonly PingManager _pingManager;
    private readonly GraphCanvas _graphCanvas;
    private readonly Panel _rightColumn;
    private readonly Panel _sidebarTopBar;
    private readonly TargetListCanvas _targetList;
    private readonly Panel _targetEditorPanel;
    private readonly TextBox _txtName;
    private readonly TextBox _txtHost;
    private readonly ComboBox _cboTargetRate;
    private readonly Button _btnColour;
    private readonly Button _btnRemove;
    private readonly CheckBox _chkSqrtScale;
    private readonly NotifyIcon _notifyIcon;
    private readonly ColorDialog _colorDialog = new();
    private readonly System.Windows.Forms.Timer _trayTooltipTimer;

    private static readonly int[] TargetRateOptionsMs = [50, 100, 200, 250, 500, 1000, 2000];

    private int _selectedTargetId = -1;
    private bool _compactMode;
    private bool _allowClose;
    private bool _suppressEditorEvents;
    private int _repaintQueued;
    private Point _dragStart;
    private bool _draggingCompact;

    public MainForm(string? configPath = null, bool startCompact = false)
    {
        _configPath = configPath;
        _pingManager = new PingManager { PingTimeoutMs = 1000 };

        Text = "Pinga";
        BackColor = SurfaceDark;
        ForeColor = TextPrimary;
        Font = new Font("Segoe UI", 9f);
        MinimumSize = new Size(340, 160);
        Size = new Size(920, 440);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;

        // Load icon from the executable itself (works in single-file standalone builds with no loose .ico file)
        if (!string.IsNullOrEmpty(Environment.ProcessPath) && File.Exists(Environment.ProcessPath))
        {
            Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath);
        }
        if (Icon is null)
        {
            string iconPath = Path.Combine(AppContext.BaseDirectory, "MJT64green2.ico");
            if (File.Exists(iconPath))
            {
                Icon = new Icon(iconPath);
            }
        }

        // Right sidebar column: top controls (+ Add, Mini, Sqrt), target list, and bottom editor (when selected)
        _rightColumn = new Panel
        {
            Dock = DockStyle.Right,
            Width = 220,
            BackColor = SidebarDark
        };

        _sidebarTopBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 32,
            BackColor = PanelDark,
            Padding = new Padding(6, 4, 6, 4)
        };

        var btnAddTop = CreateFlatButton("+ Add", 58);
        btnAddTop.Click += BtnAdd_Click;

        var btnCompact = CreateFlatButton("Mini", 48);
        btnCompact.Click += (_, _) => SetCompactMode(!_compactMode);

        _chkSqrtScale = new CheckBox
        {
            Text = "Sqrt",
            AutoSize = true,
            Dock = DockStyle.Right,
            ForeColor = TextMuted,
            Padding = new Padding(4, 3, 4, 0),
            Cursor = Cursors.Hand
        };
        _chkSqrtScale.CheckedChanged += (_, _) =>
        {
            _graphCanvas!.SqrtScaleY = _chkSqrtScale.Checked;
            _graphCanvas.Invalidate();
        };

        _sidebarTopBar.Controls.Add(_chkSqrtScale);
        _sidebarTopBar.Controls.Add(btnCompact);
        _sidebarTopBar.Controls.Add(btnAddTop);

        _targetList = new TargetListCanvas { Dock = DockStyle.Fill };
        _targetList.TargetClicked += targetId => SelectTarget(targetId, openEditor: false);
        _targetList.TargetDoubleClicked += targetId => SelectTarget(targetId, openEditor: true);

        _targetEditorPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 148,
            BackColor = PanelDark,
            Padding = new Padding(8, 6, 8, 8),
            Visible = false
        };

        var lblName = new Label { Text = "Name", ForeColor = TextMuted, Location = new Point(8, 6), AutoSize = true };
        var btnCloseEditor = new Button
        {
            Text = "✕",
            FlatStyle = FlatStyle.Flat,
            BackColor = PanelDark,
            ForeColor = TextMuted,
            Location = new Point(190, 2),
            Size = new Size(24, 20),
            Cursor = Cursors.Hand
        };
        btnCloseEditor.FlatAppearance.BorderSize = 0;
        btnCloseEditor.FlatAppearance.MouseOverBackColor = InputDark;
        btnCloseEditor.Click += (_, _) => _targetEditorPanel.Visible = false;

        _txtName = new TextBox
        {
            BackColor = InputDark,
            ForeColor = TextPrimary,
            BorderStyle = BorderStyle.FixedSingle,
            Location = new Point(8, 24),
            Width = 204
        };
        _txtName.Leave += (_, _) => ApplyTargetEdits();
        _txtName.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { ApplyTargetEdits(); e.SuppressKeyPress = true; } };

        var lblHost = new Label { Text = "Host / IP", ForeColor = TextMuted, Location = new Point(8, 52), AutoSize = true };
        _txtHost = new TextBox
        {
            BackColor = InputDark,
            ForeColor = TextPrimary,
            BorderStyle = BorderStyle.FixedSingle,
            Location = new Point(8, 70),
            Width = 128
        };
        _txtHost.Leave += (_, _) => ApplyTargetEdits();
        _txtHost.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { ApplyTargetEdits(); e.SuppressKeyPress = true; } };

        var lblRate = new Label { Text = "Every", ForeColor = TextMuted, Location = new Point(142, 52), AutoSize = true };
        _cboTargetRate = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = InputDark,
            ForeColor = TextPrimary,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(142, 70),
            Width = 70
        };
        foreach (int ms in TargetRateOptionsMs)
        {
            _cboTargetRate.Items.Add($"{ms}ms");
        }
        _cboTargetRate.SelectedIndex = 4; // 500ms default
        _cboTargetRate.SelectedIndexChanged += (_, _) =>
        {
            if (!_suppressEditorEvents) ApplyTargetEdits();
        };

        _btnColour = new Button
        {
            Text = "Colour",
            FlatStyle = FlatStyle.Flat,
            BackColor = InputDark,
            ForeColor = TextPrimary,
            Location = new Point(8, 106),
            Size = new Size(98, 28),
            Cursor = Cursors.Hand
        };
        _btnColour.FlatAppearance.BorderColor = Color.FromArgb(60, 66, 78);
        _btnColour.Click += BtnColour_Click;

        _btnRemove = new Button
        {
            Text = "Remove",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(120, 42, 46),
            ForeColor = Color.White,
            Location = new Point(114, 106),
            Size = new Size(98, 28),
            Cursor = Cursors.Hand
        };
        _btnRemove.FlatAppearance.BorderSize = 0;
        _btnRemove.Click += BtnRemove_Click;

        _targetEditorPanel.Controls.AddRange([lblName, btnCloseEditor, _txtName, lblHost, _txtHost, lblRate, _cboTargetRate, _btnColour, _btnRemove]);

        _rightColumn.Controls.Add(_targetList);
        _rightColumn.Controls.Add(_targetEditorPanel);
        _rightColumn.Controls.Add(_sidebarTopBar);

        // Full-bleed graph canvas (left column)
        _graphCanvas = new GraphCanvas { Dock = DockStyle.Fill };
        _graphCanvas.TargetClicked += targetId => SelectTarget(targetId, openEditor: false);
        _graphCanvas.DoubleClick += (_, _) => { if (_compactMode) SetCompactMode(false); };
        _graphCanvas.MouseDown += GraphCanvas_MouseDown;
        _graphCanvas.MouseMove += GraphCanvas_MouseMove;
        _graphCanvas.MouseUp += (_, _) => _draggingCompact = false;

        // Route mouse wheel by cursor position: chart zooms Y-scale, target list scrolls vertically
        MouseWheel += (_, e) =>
        {
            var graphPt = _graphCanvas.PointToClient(Cursor.Position);
            if (_graphCanvas.ClientRectangle.Contains(graphPt))
            {
                _graphCanvas.AdjustVerticalScale(e.Delta);
                return;
            }

            var listPt = _targetList.PointToClient(Cursor.Position);
            if (_targetList.ClientRectangle.Contains(listPt))
            {
                _targetList.ScrollBy(e.Delta);
            }
        };

        // Right-click context menu on the graph & target list
        var graphMenu = new ContextMenuStrip();
        graphMenu.Items.Add("+ Add Target", null, BtnAdd_Click);
        graphMenu.Items.Add("Toggle Mini Mode (Ctrl+M)", null, (_, _) => SetCompactMode(!_compactMode));
        graphMenu.Items.Add("Toggle Always on Top", null, (_, _) => TopMost = !TopMost);
        graphMenu.Items.Add("Toggle Averages", null, (_, _) =>
        {
            _graphCanvas.ShowAverages = !_graphCanvas.ShowAverages;
            _graphCanvas.Invalidate();
        });
        graphMenu.Items.Add("Toggle Auto Scale", null, (_, _) =>
        {
            if (_graphCanvas.AutoScaleY)
            {
                _graphCanvas.FixedMaxMs = Math.Max(20.0, Math.Round(_graphCanvas.CurrentMaxMs));
                _graphCanvas.AutoScaleY = false;
            }
            else
            {
                _graphCanvas.AutoScaleY = true;
            }
            _graphCanvas.Invalidate();
        });
        graphMenu.Items.Add("Toggle Sqrt Scale", null, (_, _) => _chkSqrtScale.Checked = !_chkSqrtScale.Checked);
        graphMenu.Items.Add(new ToolStripSeparator());
        graphMenu.Items.Add("Hide to Tray", null, (_, _) => Hide());
        graphMenu.Items.Add("Exit", null, (_, _) => ExitApplication());
        _graphCanvas.ContextMenuStrip = graphMenu;
        _targetList.ContextMenuStrip = graphMenu;

        // 2-column layout only: full-bleed chart + right sidebar
        Controls.Add(_graphCanvas);
        Controls.Add(_rightColumn);

        // System tray icon + menu
        var trayMenu = new ContextMenuStrip();
        trayMenu.Items.Add("Show / Hide", null, (_, _) => ToggleVisibility());
        trayMenu.Items.Add("Mini Mode", null, (_, _) => { ShowWindow(); SetCompactMode(!_compactMode); });
        trayMenu.Items.Add("Always on Top", null, (_, _) => TopMost = !TopMost);
        trayMenu.Items.Add(new ToolStripSeparator());
        trayMenu.Items.Add("Exit", null, (_, _) => ExitApplication());

        _notifyIcon = new NotifyIcon
        {
            Icon = Icon ?? SystemIcons.Application,
            Text = "Pinga",
            Visible = true,
            ContextMenuStrip = trayMenu
        };
        _notifyIcon.DoubleClick += (_, _) => ShowWindow();

        // Update tray tooltip every 2 seconds (very cheap, keeps tray useful while hidden)
        _trayTooltipTimer = new System.Windows.Forms.Timer { Interval = 2000 };
        _trayTooltipTimer.Tick += (_, _) => UpdateTrayTooltip();
        _trayTooltipTimer.Start();

        _pingManager.DataUpdated += OnPingDataUpdated;

        Load += (_, _) =>
        {
            EnableDarkTitleBar();
            LoadTargets();
            _pingManager.Start();
            if (startCompact) SetCompactMode(true);
        };

        FormClosing += MainForm_FormClosing;
        KeyDown += MainForm_KeyDown;
    }

    private void LoadTargets()
    {
        var configs = ConfigStore.Load(_configPath);
        if (configs.Count == 0)
        {
            configs = ConfigStore.GetDefaultTargets();
        }

        foreach (var cfg in configs)
        {
            _pingManager.AddTarget(cfg.Name, cfg.Hostname, cfg.Colour, cfg.IntervalMs);
        }

        SyncViews();
    }

    private void SyncViews()
    {
        var targets = _pingManager.GetTargets();
        _graphCanvas.SetTargets(targets, _pingManager.CurrentRound);
        _targetList.SetTargets(targets);
    }

    private void SaveTargets()
    {
        try
        {
            ConfigStore.Save(_pingManager.GetTargets(), _configPath);
        }
        catch
        {
            // Avoid crashing UI on transient IO errors
        }
    }

    private void SelectTarget(int targetId, bool openEditor = false)
    {
        _selectedTargetId = targetId;
        _graphCanvas.SelectedTargetId = targetId;
        _targetList.SelectedTargetId = targetId;

        var target = targetId >= 0 ? _pingManager.GetTargetById(targetId) : null;
        if (target is null)
        {
            _selectedTargetId = -1;
            _graphCanvas.SelectedTargetId = -1;
            _targetList.SelectedTargetId = -1;
            _targetEditorPanel.Visible = false;
            _graphCanvas.Invalidate();
            _targetList.Invalidate();
            return;
        }

        _suppressEditorEvents = true;
        try
        {
            _txtName.Text = target.Name;
            _txtHost.Text = target.Hostname;
            int rateIdx = Array.IndexOf(TargetRateOptionsMs, target.IntervalMs);
            _cboTargetRate.SelectedIndex = rateIdx >= 0 ? rateIdx : 4;
            _btnColour.BackColor = ColorTranslator.FromHtml("#" + target.Colour);

            if (openEditor && !_compactMode)
            {
                _targetEditorPanel.Visible = true;
            }
        }
        finally
        {
            _suppressEditorEvents = false;
        }

        _graphCanvas.Invalidate();
        _targetList.Invalidate();
    }

    private void ApplyTargetEdits()
    {
        if (_selectedTargetId < 0) return;

        string name = _txtName.Text.Trim();
        string host = _txtHost.Text.Trim();
        if (string.IsNullOrEmpty(host)) return;

        // If user just typed a host on a newly added target, default Name to that host too
        if (string.IsNullOrEmpty(name) || string.Equals(name, "New Host", StringComparison.OrdinalIgnoreCase))
        {
            name = host;
            _txtName.Text = name;
        }

        int intervalMs = _cboTargetRate.SelectedIndex >= 0 && _cboTargetRate.SelectedIndex < TargetRateOptionsMs.Length
            ? TargetRateOptionsMs[_cboTargetRate.SelectedIndex]
            : 500;

        _pingManager.UpdateTarget(_selectedTargetId, name, host, intervalMs: intervalMs);
        SyncViews();
        SaveTargets();
    }

    private void BtnColour_Click(object? sender, EventArgs e)
    {
        if (_selectedTargetId < 0) return;

        var target = _pingManager.GetTargetById(_selectedTargetId);
        if (target is null) return;

        _colorDialog.Color = ColorTranslator.FromHtml("#" + target.Colour);
        if (_colorDialog.ShowDialog(this) == DialogResult.OK)
        {
            string hex = (_colorDialog.Color.ToArgb() & 0x00FFFFFF).ToString("X6");
            _pingManager.UpdateTarget(_selectedTargetId, colour: hex);
            _btnColour.BackColor = _colorDialog.Color;
            SyncViews();
            SaveTargets();
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (_compactMode) SetCompactMode(false);

        int count = _pingManager.GetTargets().Count;
        string colour = ConfigStore.GetPaletteColour(count);
        var added = _pingManager.AddTarget("New Host", "1.1.1.1", colour);

        SyncViews();
        SelectTarget(added.Id, openEditor: true);
        SaveTargets();
        _txtHost.Focus();
        _txtHost.SelectAll();
    }

    private void BtnRemove_Click(object? sender, EventArgs e)
    {
        if (_selectedTargetId < 0) return;

        if (_pingManager.RemoveTargetById(_selectedTargetId))
        {
            SelectTarget(-1);
            SyncViews();
            SaveTargets();
        }
    }

    private void OnPingDataUpdated()
    {
        // Zero UI work when hidden in tray or minimized
        if (!Visible || WindowState == FormWindowState.Minimized || IsDisposed)
        {
            return;
        }

        // Coalesce bursty replies into a single BeginInvoke repaint
        if (Interlocked.Exchange(ref _repaintQueued, 1) == 0)
        {
            try
            {
                BeginInvoke(() =>
                {
                    Interlocked.Exchange(ref _repaintQueued, 0);
                    if (!IsDisposed && Visible && WindowState != FormWindowState.Minimized)
                    {
                        SyncViews();
                    }
                });
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
                Interlocked.Exchange(ref _repaintQueued, 0);
            }
        }
    }

    private void UpdateTrayTooltip()
    {
        var targets = _pingManager.GetTargets();
        if (targets.Count == 0)
        {
            _notifyIcon.Text = "Pinga";
            return;
        }

        // NotifyIcon.Text has a 63-char limit in WinForms
        var parts = new List<string>();
        foreach (var t in targets.Take(3))
        {
            var stats = t.GetStats(10);
            string ms = stats.LastSample is { IsSuccess: true } s ? $"{s.RoundtripMs}ms" : "T/O";
            parts.Add($"{t.Name}:{ms}");
        }

        string text = "Pinga " + string.Join(" | ", parts);
        _notifyIcon.Text = text.Length <= 63 ? text : text[..63];
    }

    private void SetCompactMode(bool compact)
    {
        _compactMode = compact;
        _graphCanvas.CompactMode = compact;
        _targetList.CompactMode = compact;
        _sidebarTopBar.Visible = !compact;
        if (compact)
        {
            _targetEditorPanel.Visible = false;
            _rightColumn.Width = 135;
            FormBorderStyle = FormBorderStyle.None;
            if (Height > 220) Size = new Size(Math.Min(Width, 560), 170);
        }
        else
        {
            _rightColumn.Width = 220;
            FormBorderStyle = FormBorderStyle.Sizable;
            if (Height < 300) Size = new Size(Math.Max(Width, 820), 420);
            EnableDarkTitleBar();
        }
        _graphCanvas.Invalidate();
        _targetList.Invalidate();
    }

    private void ToggleVisibility()
    {
        if (Visible) Hide();
        else ShowWindow();
    }

    private void ShowWindow()
    {
        Show();
        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
        }
        Activate();
        SyncViews();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_allowClose && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        _trayTooltipTimer.Stop();
        _pingManager.DataUpdated -= OnPingDataUpdated;
        _pingManager.Dispose();
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _colorDialog.Dispose();
    }

    private void ExitApplication()
    {
        _allowClose = true;
        Close();
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.M)
        {
            SetCompactMode(!_compactMode);
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Escape)
        {
            if (_compactMode)
            {
                SetCompactMode(false);
                e.Handled = true;
            }
            else if (_selectedTargetId >= 0)
            {
                SelectTarget(-1);
                e.Handled = true;
            }
        }
    }

    private void GraphCanvas_MouseDown(object? sender, MouseEventArgs e)
    {
        if (_compactMode && e.Button == MouseButtons.Left)
        {
            _draggingCompact = true;
            _dragStart = e.Location;
        }
    }

    private void GraphCanvas_MouseMove(object? sender, MouseEventArgs e)
    {
        if (_compactMode && _draggingCompact)
        {
            Location = new Point(Location.X + e.X - _dragStart.X, Location.Y + e.Y - _dragStart.Y);
        }
    }

    private static Button CreateFlatButton(string text, int width)
    {
        var btn = new Button
        {
            Text = text,
            Width = width,
            Dock = DockStyle.Left,
            FlatStyle = FlatStyle.Flat,
            BackColor = PanelDark,
            ForeColor = TextPrimary,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = InputDark;
        return btn;
    }

    #region Windows 10/11 Dark Title Bar

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private void EnableDarkTitleBar()
    {
        if (!OperatingSystem.IsWindows()) return;
        try
        {
            int useDark = 1;
            _ = DwmSetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int));
        }
        catch
        {
            // Ignore on older Windows versions
        }
    }

    #endregion
}
