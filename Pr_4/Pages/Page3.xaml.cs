using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pr_4.Pages {
    /// <summary>
    /// Interaction logic for Page3.xaml
    /// </summary>
    public partial class Page3 : Page {
        public Page3() {
            InitializeComponent();
            chrt_main.ChartAreas.Add(new ChartArea("Main"));
            var currentSeries = new Series("Значения\nформулы") {
                IsValueShownAsLabel = true
            };
            chrt_main.Series.Add(currentSeries);
        }
        private void Calculate(object sender, RoutedEventArgs e) {
            Series currentSeries = chrt_main.Series.FirstOrDefault();
            currentSeries.ChartType = SeriesChartType.Line;
            currentSeries.Points.Clear();
            try {
                double a = Convert.ToDouble(tb_a.Text);
                double b = Convert.ToDouble(tb_b.Text);
                double x0 = Convert.ToDouble(tb_x0.Text);
                double xk = Convert.ToDouble(tb_xk.Text);
                double dx = Convert.ToDouble(tb_dx.Text);
                if (xk < x0 || dx <= 0 || (dx > (xk - x0))) {
                    MessageBox.Show("Некорректные значения диапазона и/или шага вычислений.");
                    return;
                }
                tb_result.Clear();
                double y;
                for (double x = x0; x <= xk; x += dx) {
                    y = Math.Round(0.1 * a * Math.Pow(x, 3) * Math.Tan(a - b * x), 3);
                    currentSeries.Points.AddXY(x, y);
                    tb_result.Text += $"{x}: {y}\n";
                }
            } catch (Exception) {
                MessageBox.Show("Ошибка при вычислении. Проверьте корректность параметров.");
            }
        }
        private void Clear(object sender, RoutedEventArgs e) {
            tb_a.Clear();
            tb_b.Clear();
            tb_x0.Clear();
            tb_xk.Clear();
            tb_dx.Clear();
            tb_result.Clear();
            Series currentSeries = chrt_main.Series.FirstOrDefault();
            currentSeries.Points.Clear();
        }
    }
}
