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

namespace Pr_4 {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window {
        public MainWindow() {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e) {
            frm_main.Navigate(new Pages.Page1());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e) {
            frm_main.Navigate(new Pages.Page2());
        }

        private void Button_Click_2(object sender, RoutedEventArgs e) {
            frm_main.Navigate(new Pages.Page3());
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e) {
            if (MessageBox.Show("Закрыть приложение?", "Закрыть", MessageBoxButton.YesNo) == MessageBoxResult.No)
                e.Cancel = true;
        }
    }
}
