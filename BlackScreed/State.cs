//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows;
//using ClickableTransparentOverlay;
//using ImGuiNET;

//namespace BlackScreed
//{
//    public class Scr
//    {
//        public int X { get; set; }
//        public int Y { get; set; }
//        public int Width { get; set; }
//        public int Height { get; set; }
//        public State State { get; set; }
        
//        public Scr(Screen screen)
//        {
//            X = screen.Bounds.X;
//            Y = screen.Bounds.Y;
//            Width = screen.Bounds.Width;
//            Height = screen.Bounds.Height - 1;
//            State = new State();
//        }
//    }
//    public static class g
//    {
//        public static int opacity = 128;
//        static g()
//        {

//        }
//    }

//    public static class GlobalState
//    {
//        public static bool OpenSettings { get; set; }
//        public static float Opacity { get; set; } = 0.9f;

//        static GlobalState()
//        {
           
//        }
//    }

//    public class State
//    {
//        public static float Opacity { get; set; } = 0.9f;
//    }
//}
