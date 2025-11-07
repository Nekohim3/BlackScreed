//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Cryptography.X509Certificates;
//using System.Text;
//using System.Threading.Tasks;
//using ScreenHelper;

//namespace BlackScreenManager
//{
//    public class Scr
//    {
//        public int    X         { get; set; }
//        public int    Y         { get; set; }
//        public int    Width     { get; set; }
//        public int    Height    { get; set; }
//        public string Name      { get; set; }
//        public int    Index     { get; set; }
//        public bool   IsPrimary { get; set; }
//        public Scr(Screen screen)
//        {
//            X         = screen.Bounds.X;
//            Y         = screen.Bounds.Y;
//            Width     = screen.Bounds.Width;
//            Height    = screen.Bounds.Height - 1;
//            Name      = screen.DeviceName;
//            IsPrimary = screen.Primary;
//        }
//    }
//}
