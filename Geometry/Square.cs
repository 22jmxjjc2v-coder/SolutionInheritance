using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Geometry
{
    internal class Square : Shape
    {
        public double Side { get; set; }

        public Square(double side, Color color) : base(color)
        {
            this.Side = side;
        }
    }
}
