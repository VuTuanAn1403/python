using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using OnTap.Models;
namespace OnTap
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        QlbanHangContext db = new QlbanHangContext();

        private void HienThiSP()
        {
            var query = from sp in db.SanPhams
                        orderby sp.DonGia
                        select new
                        {
                            sp.MaSP,
                            sp.TenSP,
                            sp.MaLoai,
                            sp.SoLuong,
                            sp.DonGia,
                            ThanhTien = sp.DonGia * sp.SoLuong
                        };
            dgvSanPham.ItemsSource =query.ToList();
        }
        private void HienthiCB()
        {
            var query = from lsp in db.LoaiSanPhams
                        select lsp;
            loaisptxt.ItemsSource=query.ToList();
            loaisptxt.DisplayMemberPath= "TenLoai";
            loaisptxt.SelectedValuePath = "MaLoai";
            loaisptxt.SelectedIndex = 0;
        }

        private void Windowloaded(object sender, RoutedEventArgs e)
        {
            HienThiSP();
            HienthiCB();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private void emtyTxts()
        {
            matxt.Text="";
            tentxt.Text="";
            dongiatxt.Text="";
            soluongtxt.Text="";
            loaisptxt.SelectedIndex=0;
        }
        private void Button_Click(object sender, RoutedEventArgs e) //theem sp
        {
            try
            {
                string ma= matxt.Text.Trim(); 
                string ten= tentxt.Text.Trim();
                string maloai= loaisptxt.SelectedValue.ToString();
                double dongia= double.Parse(dongiatxt.Text.Trim());
                int soluong= int.Parse(soluongtxt.Text.Trim());
                if(dongia<0 || soluong<0)
                {
                    MessageBox.Show("Đơn giá và số lượng phải là số dương");
                    emtyTxts();
                    return;
                }
                if(ma.Length==0 || ten.Length==0)
                {
                    MessageBox.Show("Mã và tên sản phẩm không được để trống");
                    emtyTxts();
                    return;
                }
                var check=db.SanPhams.Find(ma);
                if (check != null)
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại");
                    emtyTxts();
                    return;
                }
                var sanpham= new SanPham
                {
                    MaSP=ma,
                    TenSP=ten,
                    MaLoai=maloai,
                    DonGia=dongia,
                    SoLuong=soluong
                };
                db.Add(sanpham);
                db.SaveChanges();
                HienThiSP();
                emtyTxts();
                MessageBox.Show("Thêm sản phẩm thành công");
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message);
                emtyTxts();
                return;
            }
        }

        private void SuaSP(object sender, RoutedEventArgs e)
        {
            try
            {
                string ma = matxt.Text.Trim();
                string ten = tentxt.Text.Trim();
                string maloai = loaisptxt.SelectedValue.ToString();
                double dongia = double.Parse(dongiatxt.Text.Trim());
                int soluong = int.Parse(soluongtxt.Text.Trim());
                if (dongia < 0 || soluong < 0)
                {
                    MessageBox.Show("Đơn giá và số lượng phải là số dương");
                    emtyTxts();
                    return;
                }
                if (ma.Length == 0 || ten.Length == 0)
                {
                    MessageBox.Show("Mã và tên sản phẩm không được để trống");
                    emtyTxts();
                    return;
                }
                var check = db.SanPhams.Find(ma);
                if (check == null)
                {
                    MessageBox.Show("Mã sản phẩm không tồn tại");
                    emtyTxts();
                    return;
                }
                check.TenSP = ten;
                check.MaLoai = maloai;
                check.DonGia = dongia;
                check.SoLuong = soluong;

                db.Update(check);
                db.SaveChanges();
                HienThiSP();
                emtyTxts();
                MessageBox.Show("sửa sản phẩm thành công");
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa sản phẩm: " + ex.Message);
                emtyTxts();
                return;
            }
        }

        private void XoaSP(object sender, RoutedEventArgs e)
        {
            try
            {
                string ma = matxt.Text.Trim();
                if (ma.Length == 0 )
                {
                    MessageBox.Show("Mã sản phẩm không được để trống");
                    emtyTxts();
                    return;
                }
                var check = db.SanPhams.Find(ma);
                if (check == null)
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại");
                    emtyTxts();
                    return;
                }
                db.Remove(check);
                db.SaveChanges();
                HienThiSP();
                emtyTxts();
                MessageBox.Show("xoa sản phẩm thành công");
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message);
                emtyTxts();
                return;
            }
        }

        private void dgvSanPham_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvSanPham.SelectedItem != null)
            {
                try
                {
                    Type t = dgvSanPham.SelectedItem.GetType();
                    PropertyInfo[] p = t.GetProperties();
                    matxt.Text = p[0].GetValue(dgvSanPham.SelectedItem).ToString();
                    tentxt.Text = p[1].GetValue(dgvSanPham.SelectedItem).ToString();
                    loaisptxt.SelectedValue = p[2].GetValue(dgvSanPham.SelectedItem).ToString();
                    soluongtxt.Text = p[3].GetValue(dgvSanPham.SelectedItem).ToString();
                    dongiatxt.Text = p[4].GetValue(dgvSanPham.SelectedItem).ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("co loi khi chon hang " + ex.Message, "thong bao");
                }
            }
        }
        private void TimSP(object sender, RoutedEventArgs e)
        {
            try
            {
                string ten = tentxt.Text.Trim();

                if ( ten.Length == 0)
                {
                    MessageBox.Show("tên sản phẩm không được để trống");
                    emtyTxts();
                    return;
                }
                var check = (from sp in db.SanPhams
                            where sp.TenSP== ten
                            select new
                            {
                                sp.MaSP,
                                sp.TenSP,
                                sp.MaLoai,
                                sp.SoLuong,
                                sp.DonGia,
                                ThanhTien = sp.DonGia * sp.SoLuong
                            }).ToList();
                if (check.Count == 0)
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại");
                    emtyTxts();
                    return;
                }
                dgvSanPham.ItemsSource = check;
                emtyTxts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm sản phẩm: " + ex.Message);
                emtyTxts();
                return;
            }
        }

        //private void btnTim_Click(object sender, RoutedEventArgs e)
        //{
        //    var queryTim = from sp in db.SanPhams
        //                   join lsp in db.LoaiSanPhams
        //                   on sp.MaLoai equals lsp.MaLoai//điều kiện kết nối 2 bảng
        //                   group sp by lsp.TenLoai into nhom//nhóm dữ liệu theo tên loại sản phẩm .Mỗi nhóm sẽ chứa sản phẩm cùng loại
        //                   select new
        //                   {
        //                       TenLoai = nhom.Key,
        //                       TongSoLuong = nhom.Sum(sp => sp.SoLuong),
        //                       TongTien = nhom.Sum(sp => sp.DonGia * sp.SoLuong)
        //                   };
        //    //Hiển thị sang cửa sổ khác
        //    Window1 myWindow = new Window1();
        //    myWindow.dtgTim.ItemsSource = queryTim.ToList();
        //    myWindow.ShowDialog();
        //}

        // select new
        //   NgayTuyenDung = nv.NgayTuyenDung.ToShortDateString(),
        // hàm thêm ngày tuyển dụng
        //   NgayTuyenDung = dpNgay.SelectedDate.Value,

        private void ThongKe(object sender, RoutedEventArgs e)
        {
            Window2 my=new Window2();
            my.Show();
        }





    }
}