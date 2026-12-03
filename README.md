# Pinga

A lightweight, discrete network latency monitor for Windows with zero third-party dependencies. Pinga runs both as a sleek dark-mode desktop graph (**PingaWin**) and as a live terminal utility (**pinga**), backed by a shared asynchronous ICMP engine.

**[Download the latest release](https://github.com/MJTnetau/Pinga/releases)**

---

## Architecture

The solution (`Pinga.sln`) is split into three projects:

- **`Pinga.Core`** — Shared .NET 8 class library containing the async ICMP ping engine (`PingManager`, `PingUtility`), thread-safe fixed ring buffers (`Target`), and `config.txt` persistence (`ConfigStore`).
  - Uses a shared 50 ms master clock so hosts with different ping intervals (e.g., `100ms` for a local router, `500ms–1000ms` for remote servers) stay aligned on the same timeline.
  - Reserves a slot for each ping before it leaves (up to 8 overlapping in-flight pings per target) so late or out-of-order replies fill their own slot and timeouts leave clean gaps.
- **`Pinga.Cli`** (`pinga.exe`) — Terminal client with flicker-free ANSI output, Unicode sparklines, a numeric grid mode, and a `--gui` launcher.
- **`Pinga.Gui`** (`PingaWin.exe`) — Discrete dark-mode Windows Forms graph with system tray support, Mini mode, and square-root (`Sqrt`) vertical scaling.

---

## Command-Line Version (`pinga.exe`)

Run directly from `cmd`, PowerShell, or Windows Terminal with live ANSI color sparklines and latency stats:

![Pinga Terminal View](docs/screenshots/terminal.png)

### Usage Examples

```powershell
# Ping hosts from config.txt (or default targets if none exists)
.\pinga

# Ping specific hosts with per-host millisecond intervals
.\pinga 10.1.1.1@100 1.1.1.1@500 8.8.8.8@500

# Detailed numeric 5x10 grid view
.\pinga 1.1.1.1 8.8.8.8 -i 250 --table

# Launch the desktop GUI detached from the terminal
.\pinga --gui
```

### CLI Options

| Flag | Description |
| :--- | :--- |
| `-i, --interval <ms>` | Default ping interval for CLI hosts in ms (default: `100`, min: `50`) |
| `-t, --timeout <ms>` | Ping timeout in ms (default: `1000`) |
| `-n, --count <N>` | Stop after `N` pings per target |
| `-c, --config <path>` | Path to a custom `config.txt` |
| `-T, --table` | Detailed per-host summary + 5×10 numeric ping grid |
| `-g, --gui` | Launch `PingaWin.exe` detached |
| `-h, --help` | Show usage help |

---

## Windows GUI Version (`PingaWin.exe`)

A dark-mode, full-bleed 2-column latency chart designed to stay out of your way:

![Pinga Windows GUI](docs/screenshots/windows.png)

### Highlights & Controls
- **Single-click** a target in the right sidebar to highlight its line (click again or click the chart to clear).
- **Double-click** a target to open the inline editor panel at the bottom of the sidebar (`Name`, `Host / IP`, `Every`, `Colour`, `Remove`).
- **`+ Add`** adds a new target and focuses the `Host / IP` field immediately.
- **`Sqrt`** toggles square-root vertical scaling so low-latency local hosts (`1–5ms`) and distant servers (`150–250ms`) are both clearly readable on the same chart.
- **Mouse wheel** over the chart zooms the vertical scale manually; **mouse wheel** over the target list scrolls the list vertically.
- **Right-click** the chart or target list for `Always on Top`, `Averages`, `Auto Scale`, `Mini Mode`, or `Hide to Tray`.
- Closing the window minimizes it to the **system tray** (with live latency in the tray tooltip); right-click the tray icon to exit completely.

### Mini Mode

Click **`Mini`** (or press `Ctrl+M`) for a borderless, draggable compact widget you can park in a corner of your screen. Double-click the chart or press `Esc` / `Ctrl+M` to restore.

![Pinga Mini Mode](docs/screenshots/mini.png)

---

## Configuration (`config.txt`)

Targets are stored in simple CSV format:

```text
Name,Hostname,HexColour,IntervalMs
Router,10.1.1.1,00BCF2,100
Cloudflare,1.1.1.1,5BE362,500
Google DNS,8.8.8.8,FF8000,500
Cisco,cisco.com,FF0080,1000
```

Pinga looks for `config.txt` next to the executable first; if not present, it reads/writes `%APPDATA%\Pinga\config.txt`.

---

## Building from Source

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows (`win-x64`)

### Build the Solution
```powershell
git clone https://github.com/MJTnetau/Pinga.git
cd Pinga
dotnet build Pinga.sln
```

### Publish Standalone Single-File Executables
```powershell
dotnet publish Pinga.Gui\Pinga.Gui.csproj -c Release -o publish
dotnet publish Pinga.Cli\Pinga.Cli.csproj -c Release -o publish
```

This produces two clean single-file executables in `publish\`:
- `publish\PingaWin.exe` (~220 KB)
- `publish\pinga.exe` (~208 KB)

### Using `publish.ps1`

A convenience PowerShell script (`publish.ps1`) is included in the repository root to clean the output directory, publish both `PingaWin.exe` and `pinga.exe` in Release mode, and print the output sizes:

```powershell
# Default: framework-dependent single-file EXEs (~220 KB, requires .NET 8 Desktop Runtime)
.\publish.ps1

# Custom output folder
.\publish.ps1 -OutDir C:\Tools\Pinga

# Self-contained single-file EXEs (bundles the .NET 8 runtime; runs on PCs without .NET installed)
.\publish.ps1 -SelfContained
```
