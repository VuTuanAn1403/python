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
    /// Interaction logic for ThongKe2.xaml
    /// </summary>
    public partial class ThongKe2 : Window
    {
        public ThongKe2()
        {
            InitializeComponent();
        }

        private QlbanHangContext qlbanHangContext = new QlbanHangContext();
        private void HTDL()
        {
            //var sp = from p in qlbanHangContext.SanPhams
            //         join a in qlbanHangContext.LoaiSanPhams
            //         on p.MaLoai equals a.MaLoai
            //         where p.MaLoai == "L1"
            //         select new
            //         {
            //            p.MaSp,
            //            p.TenSp,
            //            a.TenLoai,
            //            p.DonGia,
            //            p.SoLuong,
            //            ThanhTien = p.DonGia * p.SoLuong
            //         }; 

            var sp = from p in qlbanHangContext.SanPhams
                     join a in qlbanHangContext.LoaiSanPhams
                     on p.MaLoai equals a.MaLoai
                     group p by new { p.MaLoai, a.TenLoai } into g
                     select new
                     {
                         g.Key.MaLoai,
                         g.Key.TenLoai,
                         TongTien = g.Sum(a => a.DonGia * a.SoLuong)
                     };

            tb.ItemsSource = sp.ToList();
        }
        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            HTDL();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var b2 = new Bai2();
            b2.Show();
        }
    }
}
