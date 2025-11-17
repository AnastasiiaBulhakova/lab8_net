using System;
using System.ComponentModel;

namespace Sh
{
    [DisplayName("Sh(x) Calculator")]
    [Description("Компонент для обчислення суми ряду гіперболічного синуса sh(x).")]
    [DefaultProperty("X")]
    public class Sh_class
    {
        double x;
        double min = 0.001;   // точність

        public Sh_class(double xx)
        {
            x = xx;
        }

        public Sh_class()
        {
            x = 1;
        }

        [Description("Вхідне значення x для розрахунку sh(x).")]
        [Category("Parameters")]
        [DefaultValue(0.0)]
        public double X
        {
            get { return x; }
            set { x = value; }
        }

        // цикл
        public double Sh_cycle()
        {
            double sum = x;        
            double current = x;    
            int n = 1;

            do
            {
                current *= (x * x) / ((2 * n) * (2 * n + 1));
                sum += current;
                n++;

            } while (Math.Abs(current) >= min);

            return sum;
        }


        //  рекурсія

        public double Sh_recursion()
        {
            double sum = x; 
            Sh_rec(x, 1, ref sum);
            return sum;
        }

        private void Sh_rec(double current, int n, ref double sum)
        {
            current *= (x * x) / ((2 * n) * (2 * n + 1));
            sum += current;

            if (Math.Abs(current) >= min)
                Sh_rec(current, n + 1, ref sum);
        }
    }
}
