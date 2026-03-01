using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pr_4.Pages {
    /// <summary>
    /// Interaction logic for Page2.xaml
    /// </summary>
    public partial class Page2 : Page {
        public Page2() {
            InitializeComponent();
        }
        private double f(double x) {
            if (rb_fx_shx.IsChecked == true) {
                return Math.Sinh(x);
            } else if (rb_fx_x2.IsChecked == true) {
                return x * x;
            } else {
                return Math.Exp(x);
            }
        }
        private void Calculate(object sender, RoutedEventArgs e) {
            try {
                double x = Convert.ToDouble(tb_x.Text);
                double y = Convert.ToDouble(tb_y.Text);
                double c;
                if (x - y == 0) {
                    c = Math.Pow(f(x), 2) + y * y + Math.Sin(y);
                } else if (x - y > 0) {
                    c = Math.Pow(f(x) - y, 2) + Math.Cos(y);
                } else {
                    c = Math.Pow(y - f(x), 2) + Math.Tan(y);
                }
                tb_result.Text = c.ToString();
            } catch (Exception) {
                MessageBox.Show("Ошибка при вычислении. Проверьте корректность параметров.");
            }
        }
        private void Clear(object sender, RoutedEventArgs e) {
            tb_x.Clear();
            tb_y.Clear();
            rb_fx_shx.IsChecked = true;
            tb_result.Clear();
        }
    }
}
