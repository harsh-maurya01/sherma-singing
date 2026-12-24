using System;
using System.IO;
using System.Media;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
class Sherma : Window
{
    static Stream Asset(string name)
    {
        return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
    }
    static BitmapSource Frame(int id)
    {
        var src = new FormatConvertedBitmap(
            BitmapFrame.Create(Asset("p" + id), BitmapCreateOptions.None, BitmapCacheOption.OnLoad),
            PixelFormats.Bgra32, null, 0);
        // Custom transparent sprites bypass the clip-specific outline extraction.
#if CUSTOM_SPRITES
        src.Freeze();
        return src;
#else
        // The video crop uses dark ink around the silhouette. Flood from outside
        // and inside the gaps between the limbs, keeping the face component.
        const int w = 720, h = 630, n = w * h;
        byte[] b = new byte[4 * n];
        src.CopyPixels(b, w * 4, 0);
        bool[] visible = new bool[n];
        int[] q = new int[n];
        for (int y = 10; y <= 604; y++)
            for (int x = 50; x < 680; x++)
            {
                int i = y * w + x;
                if (y > 555 && !(x >= 305 && x < 334 && y < 591 || x >= 376 && x < 413 && y < 599))
                    continue;
                visible[i] = b[i * 4 + 1] < 23;
            }
        int[] steps = { 1, -1, w, -w };
        int start = 0, count = 0;
        Action<int> seed = i =>
        {
            if (i >= 0 && i < n && !visible[i] && b[4 * i + 3] != 0)
            {
                q[count++] = i;
                b[4 * i + 3] = 0;
            }
        };
        seed(0);
        seed(350 + 570 * w);
        for (int y = 286; y < 342; y++)
            for (int x = 477; x < 505; x++)
            {
                int i = x + y * w;
                if (b[4 * i + 1] > 50 && b[4 * i + 2] < b[4 * i + 1])
                    seed(i);
            }
        while (start < count)
        {
            int i = q[start++];
            foreach (int d in steps)
                seed(i + d);
        }

        // Keep only the connected silhouette containing the face.
        int mid = 370 + w * 215;
        count = 1;
        start = 0;
        q[0] = mid;
        Array.Clear(visible, 0, n);
        visible[mid] = true;
        while (start < count)
        {
            int i = q[start++];
            foreach (int d in steps)
            {
                int j = i + d;
                if (!visible[j] && b[4 * j + 3] > 0)
                {
                    visible[j] = true;
                    q[count++] = j;
                }
            }
        }
        for (int i = 0; i < n; i++)
            if (!visible[i])
                b[4 * i + 3] = 0;
        var result = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, b, 4 * w);
        result.Freeze();
        return result;
#endif
    }
    Image view = new Image();
    BitmapSource[] frames = new BitmapSource[4];
    SoundPlayer song = new SoundPlayer(Asset("audio"));
    DispatcherTimer timer = new DispatcherTimer();
    int phase, ticks;
    bool playing = false;
    MenuItem sound, pause, pin, mirror;
    readonly ScaleTransform direction = new ScaleTransform(1, 1);
    void Audio(bool on)
    {
        if (on)
            song.PlayLooping();
        else
            song.Stop();
        playing = on;
        sound.Header = on ? "Mute singing" : "Play singing";
    }
    MenuItem Add(string title, Action action)
    {
        var m = new MenuItem { Header = title };
        m.Click += delegate
        {
            action();
        };
        ContextMenu.Items.Add(m);
        return m;
    }
    void Scale(double h)
    {
        double cx = Left + Width / 2, bottom = Top + Height;
        Height = h;
        Width = h * 8 / 7;
        Left = cx - Width / 2;
        Top = bottom - h;
    }
    void Home()
    {
        Rect r = SystemParameters.WorkArea;
        Left = r.Right - Width - 16;
        Top = r.Bottom - Height - 6;
    }
    public Sherma()
    {
        Title = "Sherma";
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ResizeMode = ResizeMode.NoResize;
        Topmost = true;
        ShowInTaskbar = false;
        Width = 200;
        Height = 175;
        Home();
        for (int i = 0; i < 4; i++)
            frames[i] = Frame(i);
        view.Source = frames[0];
        Content = view;
        RenderOptions.SetBitmapScalingMode(view, BitmapScalingMode.HighQuality);
        view.RenderTransformOrigin = new Point(0.5, 0.5);
        view.RenderTransform = direction;
        Cursor = Cursors.Hand;
        ContextMenu = new ContextMenu();
        sound = Add("Play singing", () => Audio(!playing));
        pause = Add("Pause animation", () =>
                                       {
                                           timer.IsEnabled = !timer.IsEnabled;
                                           pause.Header = timer.IsEnabled ? "Pause animation" : "Resume animation";
                                       });
        pin = Add("Always on top", () =>
                                   {
                                       Topmost = !Topmost;
                                       pin.IsChecked = Topmost;
                                   });
        pin.IsChecked = true;
        var size = Add("Size", () =>
                               {});
        foreach (int h in new[] { 105, 140, 175, 245, 315 })
        {
            int s = h;
            var item = new MenuItem { Header = h + " px" };
            item.Click += delegate
            {
                Scale(s);
            };
            size.Items.Add(item);
        }
        mirror = Add("Mirror direction", () =>
                                         {
                                             direction.ScaleX = -direction.ScaleX;
                                             mirror.IsChecked = direction.ScaleX < 0;
                                         });
        Add("Reset position", Home);
        ContextMenu.Items.Add(new Separator());
        Add("Quit Sherma", Close);
        MouseLeftButtonDown += (o, e) =>
        {
            if (e.ClickCount == 2)
                Audio(!playing);
            else if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        };
        KeyDown += (o, e) =>
        {
            if (e.Key == Key.Escape)
                Close();
        };
        timer.Interval = TimeSpan.FromMilliseconds(83);
        timer.Tick += delegate
        {
            ticks++;
            phase = (phase + 1) % 4;
            view.Source = frames[phase];
        };
        timer.Start();
        Closed += delegate
        {
            timer.Stop();
            song.Stop();
            song.Dispose();
        };
    }
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--test")
        {
            var app = new Application();
            var s = new Sherma();
            s.song.Load();

            s.Opacity = 0;
            var verify = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(480) };
            s.Loaded += delegate
            {
                s.mirror.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            };
            verify.Tick += delegate
            {
                verify.Stop();
                if (s.ticks < 2)
                    Environment.Exit(5);
                var items = s.ContextMenu.Items;
                Action<int> click = i => ((MenuItem)items[i]).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                if (!s.mirror.IsChecked || s.view.RenderTransform.Value.M11 != -1 ||
                    s.view.RenderTransform.Value.M22 != 1)
                    Environment.Exit(6);
                double left = s.Left;
                var frame = s.view.Source;
                click(4);
                if (s.mirror.IsChecked || s.direction.ScaleX != 1 || s.Left != left || s.view.Source != frame ||
                    !s.timer.IsEnabled)
                    Environment.Exit(7);
                click(1);
                if (s.timer.IsEnabled)
                    Environment.Exit(2);
                click(4);
                if (s.timer.IsEnabled)
                    Environment.Exit(8);
                click(1);
                click(2);
                if (s.Topmost)
                    Environment.Exit(3);
                click(2);
                ((MenuItem)((MenuItem)items[3]).Items[3]).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                if (Math.Abs(s.Height - 245) > 1 || s.direction.ScaleX != -1)
                    Environment.Exit(4);
                click(5);
                click(7);
            };
            verify.Start();
            app.Run(s);
            return;
        }
        new Application().Run(new Sherma());
    }
}
