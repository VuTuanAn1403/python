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
using System.Windows.Shapes;
using WpfApp2.Models;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for ThongKeUI.xaml
    /// </summary>
    public partial class ThongKeUI : Window
    {
        public ThongKeUI()
        {
            InitializeComponent();
        }

        private QlbenhNhanContext qlbenhNhanContext = new QlbenhNhanContext();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var ds = from p in qlbenhNhanContext.BenhNhans
                     join q in qlbenhNhanContext.KhoaKhams
                     on p.Makhoa equals q.Makhoa
                     group p by  new {p.Makhoa , q.Tenkhoa} into g
                     select new
                     {
                         g.Key.Makhoa,
                         g.Key.Tenkhoa,
                         TongVienPhi = g.Sum(x => x.SongayNv * 1000)
                     };

            tb.ItemsSource = ds.ToList();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var main = new MainWindow();
            main.Show();
        }
    }
}
