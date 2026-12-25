# Gromit-MPX for Windows

A Windows-native compatibility port of [Gromit-MPX](https://github.com/bk138/gromit-mpx) 1.9.0. The upstream project targets Linux (GTK/X11/Wayland). This port uses C#/.NET 8, WPF, Windows low-level input hooks, and a notification-area (system tray) icon.

> **Status:** The supplied source archive does not contain a prebuilt Windows executable. Build and runtime validation on Windows are still required.

## Features

- Transparent, always-on-top drawing overlay.
- System-tray controls for drawing mode, clear, visibility, undo/redo, opacity, configuration reload/open, and exit.
- Drawing tools: freehand pen, eraser, line, rectangle, circle, smooth, orthogonal, and recolor.
- Arrowheads and optional line-length labels.
- Configurable tools, colors, sizes, button mappings, and modifier keys through `gromit-mpx.cfg`.
- Command-line controls and single-instance command forwarding.
- Persisted overlay opacity and debug logging.

## Default shortcuts

| Shortcut | Action |
|---|---|
| `F9` | Toggle drawing mode |
| `Shift + F9` | Clear the drawing |
| `Ctrl + F9` | Toggle drawing-layer visibility |
| `Alt + F9` | Exit |
| `F8` | Undo |
| `Shift + F8` | Redo |

The hotkey and undo key can be changed in the configuration file or at startup. When drawing mode is active, the overlay captures mouse hit-testing so that applications underneath do not receive hover/click interaction. Press `F9` to return to normal desktop interaction.

## Build

Requirements:
- Windows 10 or Windows 11, x64
- .NET 8 SDK

1. Extract the source archive.
2. Run `build-windows.bat`.
3. Run `bin\Release\net8.0-windows\win-x64\publish\Gromit-MPX.exe`.

The publish is configured as self-contained. Keep the complete publish directory, including its `data` folder, when testing or distributing the build. `run-windows.bat` builds first if the executable is missing, then starts it.

## Configuration and command line

The default configuration is copied to `%APPDATA%\Gromit-MPX\gromit-mpx.cfg`. After editing it, use **Reload configuration** in the tray menu or restart the app.

Examples of supported commands:

```text
Gromit-MPX.exe --toggle
Gromit-MPX.exe --clear
Gromit-MPX.exe --visibility
Gromit-MPX.exe --undo
Gromit-MPX.exe --redo
Gromit-MPX.exe --quit
Gromit-MPX.exe --reload
Gromit-MPX.exe --open-config
Gromit-MPX.exe --opacity 0.75
Gromit-MPX.exe --line 200 200 400 400 "#C4A7E7" 6
Gromit-MPX.exe --active
Gromit-MPX.exe --debug
Gromit-MPX.exe --config "D:\My Settings\gromit-mpx.cfg"
Gromit-MPX.exe --key F12 --undo-key F11
Gromit-MPX.exe --version
Gromit-MPX.exe --help
```

## Platform limitations

This is a compatibility port, not a byte-for-byte reproduction of the Linux backend.

- Only the primary Windows pointer is supported; XInput2 multi-pointer is not implemented.
- Tablet pressure and the stylus rear eraser are not supported.
- XInput device-name mappings are not available in this Windows backend.
- Smooth/orthogonal geometry and some erase/recolor behavior use Windows-native approximations.
- Mixed-DPI and multi-monitor behavior needs further hands-on testing.

See [FEATURE-PARITY.md](FEATURE-PARITY.md), [PORTING-NOTES.md](PORTING-NOTES.md), and [BUILD-VALIDATION.md](BUILD-VALIDATION.md) for details.

## License and attribution

This port is distributed under **GNU GPL v2 or later**, in line with the upstream project. Preserve the accompanying license and upstream author credits. The original project and its authors retain their respective copyrights.
