using System;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using ClickableTransparentOverlay;
using ImGuiNET;
using ScreenHelper;

namespace BlackScreenManager
{
    public class Ovr : Overlay
    {
        public string Name { get; set; }
        public int MaxOpacity { get; set; } = 20;
        public int Opacity    { get; set; } = 10;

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
            DrawOverlay();
        }

        private void DrawOverlay()
        {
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
