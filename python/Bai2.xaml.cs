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
using WpfApp2.Models;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for Bai2.xaml
    /// </summary>
    public partial class Bai2 : Window
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private QlbanHangContext qlbanHangContext = new QlbanHangContext();

        private void HTDL()
        {
            var ds = from p in qlbanHangContext.SanPhams
                     select new
                     {
                         p.MaSp,
                         p.TenSp,
                         p.MaLoai,
                         p.DonGia,
                         p.SoLuong,
                         ThanhTien = p.DonGia * p.SoLuong
                     }; 

            tbData.ItemsSource = ds.ToList();
        }


        void HTCB()
        {
            var ds =  qlbanHangContext.LoaiSanPhams.ToList();                                
            cbLoai.ItemsSource = ds.ToList();
            cbLoai.DisplayMemberPath = "TenLoai";
            cbLoai.SelectedValuePath = "MaLoai";
            cbLoai.SelectedIndex = 0;
        }

        void emptyTxt()
        {
            txtMa.Text = "";
            txtDonGia.Text = "";
            txtSoLuong.Text = "";
            txtTen.Text = "";
            cbLoai.SelectedIndex = 0;
        }

        private void Button_Click(object sender, RoutedEventArgs e) // them
        {
            try
            {
                if (txtTen.Text.Length == 0 || txtMa.Text.Length == 0 ||
                    txtSoLuong.Text.Length == 0 || txtDonGia.Text.Length == 0)
                {
                    MessageBox.Show("Thong tin khuong duoc rong");
                    emptyTxt();
                    return;
                }
                string ma = txtMa.Text.Trim();
                string ten = txtTen.Text.Trim();
                int donGia = int.Parse(txtDonGia.Text.Trim());
                int soLuong = int.Parse(txtSoLuong.Text.Trim());
                string maLoai = cbLoai.SelectedValue.ToString();

                if (donGia < 0 || soLuong < 0)
                {
                    MessageBox.Show("Don gia hoac so luong khuong duoc la so am");
                    emptyTxt();
                    return;
                }

                var sp = qlbanHangContext.SanPhams.Find(ma);
                if( sp != null)
                {
                    MessageBox.Show("San pham da ton tai");
                    emptyTxt();
                    return;
                }

                var sanPham = new SanPham()
                {
                    MaSp = ma,
                    TenSp = ten,
                    DonGia = donGia,
                    SoLuong = soLuong,
                    MaLoai = maLoai,
                };
                qlbanHangContext.Add(sanPham);
                qlbanHangContext.SaveChanges();
                HTDL();
                emptyTxt();
                MessageBox.Show("Them thanh cong");
                emptyTxt();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thong tin them khong hop le");
                emptyTxt();
                return;
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e) // sua 
        {
            try
            {
                if (txtTen.Text.Length == 0 || txtMa.Text.Length == 0 ||
                    txtSoLuong.Text.Length == 0 || txtDonGia.Text.Length == 0)
                {
                    MessageBox.Show("Thong tin khuong duoc rong");
                    emptyTxt();
                    return;
                }
                string ma = txtMa.Text.Trim();
                string ten = txtTen.Text.Trim();
                int donGia = int.Parse(txtDonGia.Text.Trim());
                int soLuong = int.Parse(txtSoLuong.Text.Trim());
                string maLoai = cbLoai.SelectedValue.ToString();

                var sp = qlbanHangContext.SanPhams.Find(ma);

                if (donGia < 0 || soLuong < 0)
                {
                    MessageBox.Show("Don gia hoac so luong khuong duoc la so am");
                    emptyTxt();
                    return;
                }

                if (sp == null)
                {
                    MessageBox.Show("Khong tim thay san pham can sua");
                    emptyTxt();
                    return;
                }

                sp.TenSp = ten;
                sp.DonGia = donGia;
                sp.SoLuong = soLuong;
                sp.MaLoai = maLoai;
               
                qlbanHangContext.Update(sp);
                qlbanHangContext.SaveChanges();
                HTDL();
                emptyTxt();
                MessageBox.Show("Sua thanh cong");
                emptyTxt();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thong tin sua khong hop le");
                emptyTxt();
                return;
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e) // xoa 
        {
            try
            {
                if (txtTen.Text.Length == 0)
                {
                    MessageBox.Show("Thong tin khuong duoc rong");
                    emptyTxt();
                    return;
                }
                string ma = txtMa.Text.Trim();

                var sp = qlbanHangContext.SanPhams.Find(ma);
                if (sp == null)
                {
                    MessageBox.Show("Khong tim thay san pham can xoa");
                    emptyTxt();
                    return;
                }
                var check = MessageBox.Show("Thong Bao", "Co chac xoa khong", MessageBoxButton.YesNo);
                if (check == MessageBoxResult.Yes)
                {

                    qlbanHangContext.Remove(sp);
                    qlbanHangContext.SaveChanges();
                    HTDL();
                    emptyTxt();
                    MessageBox.Show("Xoa thanh cong");
                    emptyTxt();
                    return;
                }
                else
                {
                    emptyTxt();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Co loi xay ra khi xoa");
                emptyTxt();
                return;
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e) // tim 
        {
            try
            {
                string loai = cbLoai.SelectedValue.ToString().Trim();

                var sp = (from p in qlbanHangContext.SanPhams
                         where p.MaLoai == loai
                         select new
                         {
                             p.MaSp,
                             p.TenSp,
                             p.MaLoai,
                             p.DonGia,
                             p.SoLuong,
                             ThanhTien = p.DonGia * p.SoLuong
                         }).ToList();

                tbData.ItemsSource = sp;
                emptyTxt();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Co loi xay ra khi tim san pham theo loai");
                emptyTxt();
                return;
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e) // thong ke
        {
            var tKeUI = new ThongKe2();
            tKeUI.Show();
            this.Close();
        }

        private void tbData_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            try
            {
                if(tbData.SelectedItem != null)
                {
                    Type t = tbData.SelectedItem.GetType();
                    PropertyInfo[] p = t.GetProperties();

                    txtMa.Text = p[0].GetValue(tbData.SelectedValue).ToString();
                    txtTen.Text = p[1].GetValue(tbData.SelectedValue).ToString();
                    txtDonGia.Text = p[3].GetValue(tbData.SelectedValue).ToString();
                    txtSoLuong.Text = p[4].GetValue(tbData.SelectedValue).ToString();
                    cbLoai.SelectedValue = p[2].GetValue(tbData.SelectedValue).ToString();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("co loi khi con hang");
                return;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            HTDL();
            HTCB();
        }
    }
}
