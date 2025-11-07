using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using ClickableTransparentOverlay;
using ImGuiNET;
using ScreenHelper;

namespace BlackScreed
{
    public class Ovr : Overlay
    {
        public MemoryMappedFile?         Mmf        { get; set; }
        public MemoryMappedViewAccessor? Accessor   { get; set; }
        public string                    Name       { get; set; }
        public int                     MaxOpacity { get; set; } = 20;
        public int                     Opacity    { get; set; } = 10;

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

        public Ovr(Screen screen) : base(screen.Bounds.X, screen.Bounds.Y, screen.Bounds.Width, screen.Bounds.Height - 1)
        {
            Name     = screen.DeviceName.Replace("\\", "").Replace(".", "");
            VSync    = false;
            FPSLimit = 20;
        }

        protected override void Render()
        {
            if(Process.GetProcessesByName("BlackScreenManager").Length == 0)
                Process.GetCurrentProcess().Kill();
            if (Mmf == null)
                Mmf = MemoryMappedFile.OpenExisting($"{Name}.data");
            else
            {
                if (Accessor == null)
                    Accessor = Mmf.CreateViewAccessor();
                else
                    DrawOverlay();
            }
        }

        private void DrawOverlay()
        {
            if (Accessor!.ReadBoolean(9))
                Process.GetCurrentProcess().Kill();

            Opacity = Accessor!.ReadByte(0);
            MaxOpacity = Accessor!.ReadByte(1);

            ImGui.SetNextWindowPos(new Vector2(0, 0));
            ImGui.SetNextWindowSize(new Vector2(window.Dimensions.Width, window.Dimensions.Height));
            ImGui.SetNextWindowBgAlpha((float)Opacity / (float)MaxOpacity);
            ImGui.GetStyle().WindowBorderSize = 0;
            ImGui.Begin(
                        Name,
                        ImGuiWindowFlags.NoInputs         |
                        ImGuiWindowFlags.NoCollapse       |
                        ImGuiWindowFlags.NoTitleBar       |
                        ImGuiWindowFlags.AlwaysAutoResize |
                        ImGuiWindowFlags.NoResize);
            //ImGui.Text(Name);
            ImGui.End();
        }
    }
}
