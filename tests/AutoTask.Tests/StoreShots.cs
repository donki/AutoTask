using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using SocAutoTask.AppServices;
using SocAutoTask.Desktop;
using SocAutoTask.Desktop.Services;
using SocAutoTask.Editing;
using SocAutoTask.Format;
using SocAutoTask.Localization;
using SocAutoTask.Model;
using SocAutoTask.Playback;

namespace SocAutoTask.Tests;

/// <summary>Solo corre con AUTOTASK_STORE_SHOTS=&lt;carpeta&gt; (lo pone tools\capturas-store.ps1).</summary>
public sealed class StoreShotFactAttribute : FactAttribute
{
    public const string Variable = "AUTOTASK_STORE_SHOTS";

    public StoreShotFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(Variable)))
            Skip = $"Capturas de la Store: solo con {Variable}=<carpeta> (tools\\capturas-store.ps1)";
    }
}

/// <summary>
/// Capturas de la ficha de la Microsoft Store (1600×900) con datos de demostracion, en español e
/// ingles: las ventanas de verdad, fuera de la pantalla y sin activarse (arnes <see cref="Ui"/>),
/// capturadas con PrintWindow y compuestas sobre un fondo con un titulo. No se graba ni se
/// reproduce nada: los estados «grabando» y «reproduciendo» se ponen a mano.
/// </summary>
public sealed class StoreShots : UiTest
{
    private const int W = 1600, H = 900;

    /// <summary>Una macro inventada: rellenar un formulario de prueba y guardarlo.</summary>
    private static List<MacroEvent> DemoEvents()
    {
        var list = new List<MacroEvent>
        {
            MacroEvent.Move(640, 360),
            MacroEvent.Move(702, 381, 16),
            MacroEvent.Move(768, 396, 16),
            MacroEvent.Move(812, 402, 16),
            MacroEvent.Down(MouseButton.Left, 812, 402, 120),
            MacroEvent.Up(MouseButton.Left, 812, 402, 85),
        };
        void Press(ushort vk, ushort scan)
        {
            list.Add(MacroEvent.Key(true, vk, scan, delay: 110));
            list.Add(MacroEvent.Key(false, vk, scan, delay: 70));
        }
        Press(0x44, 0x20);   // D
        Press(0x45, 0x12);   // E
        Press(0x4D, 0x32);   // M
        Press(0x4F, 0x18);   // O
        Press(0x09, 0x0F);   // Tab
        Press(0x31, 0x02);   // 1
        Press(0x32, 0x03);   // 2
        list.Add(MacroEvent.WaitFor(500));
        list.Add(MacroEvent.WheelAt(812, 520, -120, 40));
        list.Add(MacroEvent.WheelAt(812, 520, -120, 30));
        list.Add(MacroEvent.Move(860, 610, 200));
        list.Add(MacroEvent.Move(905, 642, 16));
        list.Add(MacroEvent.Down(MouseButton.Left, 905, 642, 140));
        list.Add(MacroEvent.Up(MouseButton.Left, 905, 642, 90));
        list.Add(MacroEvent.Key(true, 0xA2, 0x1D, delay: 300));   // Ctrl
        list.Add(MacroEvent.Key(true, 0x53, 0x1F, delay: 60));    // S
        list.Add(MacroEvent.Key(false, 0x53, 0x1F, delay: 80));
        list.Add(MacroEvent.Key(false, 0xA2, 0x1D, delay: 40));
        list.Add(MacroEvent.WaitFor(1000));
        list.Add(MacroEvent.Move(640, 360, 120));
        return list;
    }

    private static readonly Dictionary<string, string[]> Captions = new()
    {
        ["es"] =
        [
            "Graba una vez y repítelo: igual, más rápido o en bucle",
            "Editor de eventos: recorta, simplifica y cambia las esperas",
            "Velocidad, repeticiones y cuenta atrás a tu medida",
            "Atajos globales y parada de emergencia, en claro u oscuro",
        ],
        ["en"] =
        [
            "Record once, play it back: the same, faster or in a loop",
            "Event editor: trim, simplify and change the waits",
            "Speed, repeats and countdown your way",
            "Global shortcuts and emergency stop, light or dark",
        ],
    };

    [StoreShotFact]
    public void Capturas_DeLaStore()
    {
        var root = Environment.GetEnvironmentVariable(StoreShotFactAttribute.Variable)!;
        foreach (var lang in new[] { "es", "en" })
        {
            var folder = Directory.CreateDirectory(Path.Combine(root, lang)).FullName;
            var file = Temp.File(lang == "es" ? "rellenar-formulario.soctask" : "fill-in-form.soctask");
            var options = new PlaybackOptions { Speed = 2, Repeat = RepeatMode.Times, Times = 5, PauseBetweenMs = 1000 };
            var recording = new Recording(DemoEvents(), options, new ScreenRect(0, 0, 1920, 1080));
            RecordingFile.Save(recording, file);
            var captions = Captions[lang];

            Ui.Run(() =>
            {
                Loc.Use(lang);
                ThemeManager.Apply(AppTheme.Dark);
                Sandbox.IsOn = true;   // sin atajos globales ni bandeja

                // 01: grabando, grabado y reproduciendo
                var recordingBar = Main(null);
                Ui.Call(recordingBar, "SetState", State(recordingBar, "Recording"));
                Ui.Find<TextBlock>(recordingBar, "StatusText").Text = Loc.Format("StatusRecording", EventDescriber.Clock(3900), recording.Count - 2);
                var recordedBar = Main(null);
                recordedBar.Session.SetRecorded(recording);
                Ui.Call(recordedBar, "SetIdleStatus", "StatusRecorded", new object[] { recording.Count, EventDescriber.FormatMs(recording.TotalMs) });
                var playingBar = Main(file);
                Ui.Call(playingBar, "SetState", State(playingBar, "Playing"));
                Ui.Call(playingBar, "ShowPlaybackStatus", new PlaybackStatus { Phase = PlaybackPhase.Playing, Loop = 2, Loops = 5, RemainingLoopMs = 1300, RemainingTotalMs = 10400 }, false);
                var bars = new[] { Capture(recordingBar), Capture(recordedBar), Capture(playingBar) };
                var gap = 36;
                var top = 150 + (H - 150 - 40 - bars.Sum(b => b.PixelHeight) - 2 * gap) / 2;
                var items = new List<(BitmapSource, double, double)>();
                foreach (var b in bars)
                {
                    items.Add((b, (W - b.PixelWidth) / 2.0, top));
                    top += b.PixelHeight + gap;
                }
                Compose(Path.Combine(folder, "01-grabar-y-reproducir.png"), captions[0], items);
                Ui.Call(playingBar, "SetState", State(playingBar, "Idle"));
                foreach (var w in new Window[] { recordingBar, recordedBar, playingBar })
                    Close(w);

                // 02: editor
                var main = Main(file);
                Ui.Expect<EditorWindow>(_ => { });
                var editor = new EditorWindow(recording.Events) { Owner = main };
                Present(editor);
                var grid = Ui.Find<DataGrid>(editor, "Grid");
                Ui.DoEvents();
                foreach (var row in grid.Items.Cast<object>().Skip(6).Take(4))
                    grid.SelectedItems.Add(row);
                var shotEditor = Capture(editor);
                var shotMain = Capture(main);
                Compose(Path.Combine(folder, "02-editor.png"), captions[1],
                [
                    (shotEditor, 150, 160),
                    (shotMain, W - 150 - shotMain.PixelWidth, 160 + shotEditor.PixelHeight - shotMain.PixelHeight - 60),
                ]);
                editor.Close();

                // 03: ajustes de reproduccion
                var settings = DemoSettings();
                var shotSettings = Capture(OpenSettings(main, settings, options));
                Compose(Path.Combine(folder, "03-velocidad-y-repeticiones.png"), captions[2],
                [
                    (shotSettings, 260, 150),
                    (shotMain, 260 + shotSettings.PixelWidth + 70, 150 + 120),
                ]);
                Close(main);

                // 04: atajos y parada de emergencia, en claro
                ThemeManager.Apply(AppTheme.Light);
                main = Main(file);
                var window = OpenSettings(main, settings, options);
                var hotkeys = (FrameworkElement)((FrameworkElement)Ui.Find<FrameworkElement>(window, "RecordHotkeyBox").Parent).Parent;
                var viewer = Ancestor<ScrollViewer>(hotkeys);
                viewer.ScrollToVerticalOffset(hotkeys.TransformToAncestor((Visual)viewer.Content).Transform(new Point()).Y);
                shotSettings = Capture(window);
                shotMain = Capture(main);
                Compose(Path.Combine(folder, "04-atajos-y-parada.png"), captions[3],
                [
                    (shotSettings, 260, 150),
                    (shotMain, 260 + shotSettings.PixelWidth + 70, 150 + 120),
                ]);
                Close(main);
                ThemeManager.Apply(AppTheme.Dark);
                Sandbox.IsOn = false;
            });
        }
    }

    private static AppSettings DemoSettings() => new() { CountdownSeconds = 3, GuideShown = true };

    private MainWindow Main(string? file)
    {
        var settings = Settings();
        settings.CountdownSeconds = 3;
        var w = new MainWindow(settings) { Title = "sOC AutoTask" };
        Present(w);
        if (file is not null)
            w.OpenFile(file);
        Ui.DoEvents();
        return w;
    }

    private static SettingsWindow OpenSettings(Window owner, AppSettings settings, PlaybackOptions options)
    {
        Ui.Expect<SettingsWindow>(_ => { });
        var w = new SettingsWindow(settings, options) { Owner = owner };
        Present(w);
        Ui.DoEvents();
        // Sin la carpeta temporal de las pruebas (lleva el nombre del usuario).
        Ui.Find<TextBlock>(w, "DataFolderText").Text = Loc.Format("DataFolder", @"%LOCALAPPDATA%\sOCAutoTask");
        return w;
    }

    private static ImageSource? _appIcon;

    private static string FindRepo()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "AutoTask.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("AutoTask.slnx");
    }

    /// <summary>
    /// La ventana, oculta para quien trabaja (DWM la «encubre»: se compone pero no se ve) y en la
    /// pantalla para que DWM la pinte; sin activarse (arnes). El icono, el del exe.
    /// </summary>
    private static void Present(Window w)
    {
        w.Icon = _appIcon ??= BitmapFrame.Create(new Uri(Path.Combine(FindRepo(), "src", "sOCAutoTask", "appicon.ico")));
        var hwnd = new WindowInteropHelper(w).EnsureHandle();
        var cloak = 1;
        DwmSetWindowAttribute(hwnd, 13, ref cloak, sizeof(int));
        w.Show();
        Ui.DoEvents();
        w.Left = 40;
        w.Top = 40;
        Ui.DoEvents();
    }

    private static void Close(Window w)
    {
        if (w is MainWindow)
            w.GetType().GetField("_quitRequested", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(w, true);
        w.Close();
    }

    private static object State(MainWindow w, string name) =>
        Enum.Parse(w.GetType().GetNestedType("UiState", System.Reflection.BindingFlags.NonPublic)!, name);

    private static T Ancestor<T>(DependencyObject d) where T : DependencyObject
    {
        for (var p = VisualTreeHelper.GetParent(d); p is not null; p = VisualTreeHelper.GetParent(p))
            if (p is T t)
                return t;
        throw new InvalidOperationException(typeof(T).Name);
    }

    // ------------------------------------------------------------ captura y composicion

    /// <summary>PrintWindow desde otro hilo (la ventana sigue pintando), recortado al marco visible.</summary>
    private static BitmapSource Capture(Window w)
    {
        for (var i = 0; i < 10; i++)
        {
            Ui.DoEvents();
            Thread.Sleep(80);
        }
        var hwnd = new WindowInteropHelper(w).Handle;
        byte[]? pixels = null;
        int width = 0, height = 0;
        var thread = new Thread(() =>
        {
            GetWindowRect(hwnd, out var r);
            if (DwmGetWindowAttribute(hwnd, 9, out var f, Marshal.SizeOf<RECT>()) != 0)
                f = r;
            int fullW = r.Right - r.Left, fullH = r.Bottom - r.Top;
            var screen = GetDC(IntPtr.Zero);
            var dc = CreateCompatibleDC(screen);
            var bmp = CreateCompatibleBitmap(screen, fullW, fullH);
            var old = SelectObject(dc, bmp);
            PrintWindow(hwnd, dc, 2);
            SelectObject(dc, old);
            var info = new BITMAPINFOHEADER { biSize = 40, biWidth = fullW, biHeight = -fullH, biPlanes = 1, biBitCount = 32 };
            var all = new byte[fullW * fullH * 4];
            GetDIBits(dc, bmp, 0, (uint)fullH, all, ref info, 0);
            DeleteObject(bmp);
            DeleteDC(dc);
            ReleaseDC(IntPtr.Zero, screen);
            int ox = f.Left - r.Left, oy = f.Top - r.Top;
            width = f.Right - f.Left;
            height = f.Bottom - f.Top;
            pixels = new byte[width * height * 4];
            for (var y = 0; y < height; y++)
                Buffer.BlockCopy(all, ((y + oy) * fullW + ox) * 4, pixels, y * width * 4, width * 4);
        });
        thread.Start();
        while (thread.IsAlive)
        {
            Ui.DoEvents();
            Thread.Sleep(5);
        }
        var source = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgr32, null, pixels!, width * 4);
        source.Freeze();
        return source;
    }

    private static void Compose(string file, string caption, IEnumerable<(BitmapSource Image, double X, double Y)> items)
    {
        var canvas = new Canvas
        {
            Width = W,
            Height = H,
            Background = new LinearGradientBrush(Color.FromRgb(0x63, 0x5B, 0xEC), Color.FromRgb(0x33, 0x22, 0xB4), new Point(0, 0), new Point(1, 1)),
        };
        var title = new TextBlock
        {
            Text = caption,
            Width = W,
            TextAlignment = TextAlignment.Center,
            FontFamily = new FontFamily("Segoe UI"),
            FontWeight = FontWeights.SemiBold,
            FontSize = 38,
            Foreground = Brushes.White,
        };
        Canvas.SetTop(title, 48);
        canvas.Children.Add(title);
        foreach (var (image, x, y) in items)
        {
            var border = new Border
            {
                CornerRadius = new CornerRadius(8),
                Background = new ImageBrush(image) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top },
                Width = image.PixelWidth,
                Height = image.PixelHeight,
                Effect = new DropShadowEffect { BlurRadius = 32, ShadowDepth = 8, Opacity = 0.45, Color = Colors.Black },
            };
            Canvas.SetLeft(border, Math.Round(x));
            Canvas.SetTop(border, Math.Round(y));
            canvas.Children.Add(border);
        }
        canvas.Measure(new Size(W, H));
        canvas.Arrange(new Rect(0, 0, W, H));
        canvas.UpdateLayout();
        var target = new RenderTargetBitmap(W, H, 96, 96, PixelFormats.Pbgra32);
        target.Render(canvas);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(target, PixelFormats.Bgr24, null, 0)));
        using var stream = File.Create(file);
        encoder.Save(stream);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFOHEADER
    {
        public uint biSize;
        public int biWidth, biHeight;
        public ushort biPlanes, biBitCount;
        public uint biCompression, biSizeImage;
        public int biXPelsPerMeter, biYPelsPerMeter;
        public uint biClrUsed, biClrImportant;
    }

    [DllImport("user32.dll")] private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);
    [DllImport("dwmapi.dll")] private static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out RECT value, int size);
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
    [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hwnd, IntPtr dc);
    [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleBitmap(IntPtr dc, int w, int h);
    [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] private static extern int GetDIBits(IntPtr dc, IntPtr bmp, uint start, uint lines, byte[] bits, ref BITMAPINFOHEADER info, uint usage);
}
