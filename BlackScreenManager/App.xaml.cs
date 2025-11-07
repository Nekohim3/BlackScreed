using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO.MemoryMappedFiles;
using System.Windows;
using System.Windows.Forms;
using Gma.System.MouseKeyHook;
using Application = System.Windows.Application;
using Keys = System.Windows.Forms.Keys;
using Screen = ScreenHelper.Screen;

namespace BlackScreenManager
{
    public class OtherScreen
    {
        public  MemoryMappedFile?         Mmf      { get; set; } //0-(byte)opacity, 1-(byte)maxopacity, 9-(bool)close
        public  MemoryMappedViewAccessor? Accessor { get; set; }
        public  Process                   Process  { get; set; }
        public  int                       X        { get; set; }
        public  int                       Y        { get; set; }
        public  int                       Width    { get; set; }
        public  int                       Height   { get; set; }
        public  string                    Name     { get; set; }
        private int                       _opacity = 10;
        public int Opacity
        {
            get => _opacity;
            set
            {
                _opacity = value;
                SetOpacity();
            }
        }
        public int Index
        {
            get
            {
                try
                {
                    return Convert.ToInt32(Name.Replace("DISPLAY", ""));
                }
                catch (Exception e)
                {
                    return -1;
                }
            }
        }

        public OtherScreen(Screen screen)
        {
            X        = screen.Bounds.X;
            Y        = screen.Bounds.Y;
            Width    = screen.Bounds.Width;
            Height   = screen.Bounds.Height - 1;
            Name     = screen.DeviceName.Replace("\\", "").Replace(".", "");
            Mmf      = MemoryMappedFile.CreateOrOpen($"{Name}.data", 10, MemoryMappedFileAccess.ReadWrite);
            Accessor = Mmf.CreateViewAccessor();
            Accessor.Write(0, (byte)10);
            Accessor.Write(1, (byte)20);
            Accessor.Write(9, false);
            Process = new Process { StartInfo = { FileName = "blackScreed.exe", Arguments = Name } };
            Process.Start();
        }

        public void SetOpacity()
        {
            Accessor!.Write(0, (byte)Opacity);
        }
    }
    public partial class App : Application
    {
        public static IKeyboardMouseEvents? GlobalHook;

        public static  Ovr?              Overlay;
        public static  List<OtherScreen> Other         = new List<OtherScreen>();
        public static  bool              IsOverlayOpen = false;
        private static bool              Shift;
        private static bool              Alt;

        static App()
        {
            Overlay = new Ovr(Screen.PrimaryScreen!);
        }
        
        public static void StartHook()
        {
            if (GlobalHook != null) return;
            GlobalHook = Hook.GlobalEvents();
            GlobalHook.MouseWheel += GlobalHookOnMouseWheel;
            GlobalHook.KeyDown   += GlobalHookOnKeyDown;
            GlobalHook.KeyUp += GlobalHook_KeyUp;
            
        }

        public static void StopHook()
        {
            if (GlobalHook == null) return;
            GlobalHook.MouseWheel -= GlobalHookOnMouseWheel;
            GlobalHook.KeyDown   -= GlobalHookOnKeyDown;
            GlobalHook.KeyUp -= GlobalHook_KeyUp;
            GlobalHook.Dispose();
            GlobalHook = null;
        }
        
        protected override void OnStartup(StartupEventArgs e)
        {
            ThreadPool.QueueUserWorkItem(async _ => { await Overlay.Run(); });

            Other.AddRange(Screen.AllScreens.Where(_ => !_.Primary).Select(_ => new OtherScreen(_)));

            StartHook();
            base.OnStartup(e);
        }

        private static void GlobalHookOnMouseWheel(object? sender, MouseEventArgs e)
        {
            if (Overlay == null)
                return;
            if (Shift)
            {
                if (Alt)
                {
                    if (e.Delta > 0)
                    {

                        if (Overlay.Opacity < Overlay.MaxOpacity)
                            Overlay.Opacity += 1;
                        foreach (var x in Other)
                            x.Opacity = Overlay.Opacity;
                    }
                    else
                    {

                        if (Overlay.Opacity > 0)
                            Overlay.Opacity -= 1;
                        foreach (var x in Other)
                            x.Opacity = Overlay.Opacity;
                    }
                }
                else
                {
                    if (e.Delta > 0)
                    {
                        var s = Screen.FromPoint(new System.Drawing.Point(e.X, e.Y));
                        if (s.Primary)
                        {
                            if (Overlay.Opacity < Overlay.MaxOpacity)
                                Overlay.Opacity += 1;
                        }
                        else
                        {
                            var o = Other.First(x => x.Name == s.DeviceName.Replace("\\", "").Replace(".", ""));
                            if (o.Opacity < Overlay.MaxOpacity)
                                o.Opacity += 1;
                        }
                    }
                    else
                    {
                        var s = Screen.FromPoint(new System.Drawing.Point(e.X, e.Y));
                        if (s.Primary)
                        {
                            if (Overlay.Opacity > 0)
                                Overlay.Opacity -= 1;
                        }
                        else
                        {
                            var o = Other.First(x => x.Name == s.DeviceName.Replace("\\", "").Replace(".", ""));
                            if (o.Opacity > 0)
                                o.Opacity -= 1;
                        }
                    }
                }
            }
        }

        private static void GlobalHookOnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.LShiftKey)
            {
                Shift = true;
            }
            if(e.KeyCode == Keys.LMenu)
            {
                Alt = true;
            }
            if (e.KeyCode == Keys.Oem3 && Shift)
                Application.Current.Shutdown();
        }

        private static void GlobalHook_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.LShiftKey)
            {
                Shift = false;
            }
            if (e.KeyCode == Keys.LMenu)
            {
                Alt = false;
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            StopHook();
            Overlay?.Close();
            foreach (var x in Other)
            {
                x.Accessor?.Write(9, true);
                    x.Accessor?.Dispose();
                    x.Mmf?.Dispose();
            }
            base.OnExit(e);
        }
    }

}
