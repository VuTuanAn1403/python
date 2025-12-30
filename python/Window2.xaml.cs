using OnTap.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
using OnTap.Models;
namespace OnTap
{
    /// <summary>
    /// Interaction logic for Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }
        private void www(object sender, RoutedEventArgs e)
        {
            QlbanHangContext db = new QlbanHangContext();
            var thongke = from i in db.SanPhams
                          join j in db.LoaiSanPhams
                          on i.MaLoai equals j.MaLoai
                          where i.MaLoai == "L1"
                          select new
                          {
                              i.MaSP,
                              i.TenSP,
                              j.TenLoai,
                              i.DonGia,
                              i.SoLuong,
                              ThanhTien = i.DonGia * i.SoLuong
                          };
            dvgthongke.ItemsSource = thongke.ToList();
        }

        private void dvgthongke_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
