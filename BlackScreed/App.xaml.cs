using ImGuiNET;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Windows;
using ScreenHelper;

namespace BlackScreed
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static string Name    = "";
        public static Ovr?   Overlay = null;
        protected override async void OnStartup(StartupEventArgs e)
        {
            if (e.Args.Length == 1)
            {
                Name = e.Args[0];
            }
            else
            {
                Process.GetCurrentProcess().Kill();
            }

            Overlay = new Ovr(Screen.AllScreens.First(_ => _.DeviceName.Contains(Name)));
            await Overlay.Run();
            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Overlay?.Accessor?.Dispose();
            Overlay?.Mmf?.Dispose();
            Overlay?.Close();
            base.OnExit(e);
        }
    }

}
