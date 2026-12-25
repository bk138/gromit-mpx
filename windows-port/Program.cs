using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Threading;
using System.Windows;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;

namespace GromitMPX.Windows;

internal static class Program
{
    private const string MutexName = @"Local\GromitMPX_Windows_19";
    private const string PipeName = "GromitMPX_Windows_Control";

    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Any(a => a is "--help" or "-h" or "/?"))
        {
            MessageBox.Show(HelpText, "Gromit-MPX for Windows", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (args.Any(a => a is "--version" or "-V"))
        {
            MessageBox.Show("Gromit-MPX for Windows 1.9.0", "Version", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        bool created;
        using var mutex = new Mutex(true, MutexName, out created);
        if (!created)
        {
            var command = args.Length == 0 ? "--toggle" : BuildCommandLine(args);
            try
            {
                using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out);
                client.Connect(1200);
                using var writer = new StreamWriter(client) { AutoFlush = true };
                writer.WriteLine(command);
            }
            catch
            {
                MessageBox.Show("The running Gromit-MPX instance could not be contacted.", "Gromit-MPX",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return;
        }

        var app = new App(args);
        app.InitializeComponent();
        app.Run();
    }

    private static string BuildCommandLine(IEnumerable<string> args) => string.Join(" ", args.Select(arg =>
        arg.Any(char.IsWhiteSpace) ? "\"" + arg.Replace("\"", "\\\\"") + "\"" : arg));

    private const string HelpText =
        "Gromit-MPX for Windows 1.9.0\n\n" +
        "--toggle, -t       Toggle annotation mode\n" +
        "--clear, -c        Clear all annotations\n" +
        "--visibility, -v   Show/hide overlay\n" +
        "--undo, -z         Undo\n" +
        "--redo, -y         Redo\n" +
        "--quit, -q         Quit\n" +
        "--opacity, -o N       Set overlay opacity (0..1)\n" +
        "--active, -a          Start in drawing mode\n" +
        "--debug, -d           Write diagnostics to %APPDATA%\\Gromit-MPX\\debug.log\n" +
        "--config PATH         Use a custom gromit-mpx.cfg\n" +
        "--key KEY, -k KEY     Set toggle hotkey (default F9)\n" +
        "--keycode N, -K N     Set toggle virtual-key code\n" +
        "--undo-key KEY, -u    Set undo hotkey (default F8)\n" +
        "--undo-keycode N, -U  Set undo virtual-key code\n" +
        "--line x1 y1 x2 y2 color width   Draw a line\n\n" +
        "Control: --toggle, --clear, --visibility, --undo, --redo, --quit,\n" +
        "--reload, --open-config.\n\n" +
        "Default hotkeys: F9 toggle, Shift+F9 clear, Ctrl+F9 visibility,\n" +
        "Alt+F9 quit, F8 undo, Shift+F8 redo.";
}