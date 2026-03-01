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
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class Page1 : Page {
        public Page1() {
            InitializeComponent();
        }
        private void Calculate(object sender, RoutedEventArgs e) {
            try {
                double x = Convert.ToDouble(tb_x.Text);
                double y = Convert.ToDouble(tb_y.Text);
                double z = Convert.ToDouble(tb_z.Text);
                double v = (1 + Math.Pow(Math.Sin(x + y), 2))
                    / (Math.Abs(x - (2 * y) / (1 + x * x * y * y)))
                    * Math.Pow(x, Math.Abs(y))
                    + Math.Pow(Math.Cos(Math.Atan(1 / z)), 2);
                rb_result.Text = v.ToString();
            } catch (Exception) {
                MessageBox.Show("Ошибка при вычислении. Проверьте корректность параметров.");
            }
        }

        private void Clear(object sender, RoutedEventArgs e) {
            tb_x.Clear();
            tb_y.Clear();
            tb_z.Clear();
            rb_result.Clear();
        }
    }
}
