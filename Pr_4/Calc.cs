using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pr_4 {
    public class Calc {
        public static double f1(double x, double y, double z) {
            return (1 + Math.Pow(Math.Sin(x + y), 2))
                / (Math.Abs(x - (2 * y) / (1 + x * x * y * y)))
                * Math.Pow(x, Math.Abs(y))
                + Math.Pow(Math.Cos(Math.Atan(1 / z)), 2);
        }
        public static double f2(double x, double y, Func<double, double> f) {
            double c;
            if (x - y == 0) {
                c = Math.Pow(f(x), 2) + y * y + Math.Sin(y);
            } else if (x - y > 0) {
                c = Math.Pow(f(x) - y, 2) + Math.Cos(y);
            } else {
                c = Math.Pow(y - f(x), 2) + Math.Tan(y);
            }
            return c;
        }
        public static double f3(double a, double b, double x) {
            return Math.Round(0.1 * a * Math.Pow(x, 3) * Math.Tan(a - b * x), 3);
        }
    }
}
