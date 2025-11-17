using Sh;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8
{
    internal class Tabul
    {
        public List<Point> points = new List<Point>();

        public void Add(Point point)
        {
            points.Add(point);
        }

        public void GetList(double xn, double xk, double h)
        {
            try
            {
                double x = xn;

                while (x < xk)
                {

                    var sh = new Sh_class(x);
                    double y = Math.Sinh(x);
                    double y_cycle = sh.Sh_cycle();
                    double y_rec = sh.Sh_recursion();
                    var point = new Point(x, y, y_cycle, y_rec);
                    Add(point);
                    x += h;
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}
