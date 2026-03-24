using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ParticuleEngine.Utils
{
    public static class WindowHelper
    {
        public static Vector2 CenterWindow(int height, int width)
        {
            return new Vector2(height/2, width/2);
        }
    }
}
