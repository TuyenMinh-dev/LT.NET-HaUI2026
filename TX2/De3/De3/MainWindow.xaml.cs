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

namespace De3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {   private List<DonHang> danhSach = new List<DonHang>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {   //check rong
            string maDon = txtMaDon.Text.Trim();
            string tenSP = txtTenSP.Text.Trim();
            if(string.IsNullOrWhiteSpace(maDon) ||
               string.IsNullOrWhiteSpace(tenSP) ||
                dpNgayBan.SelectedDate == null ||
                cbDanhMuc.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text)||
                string.IsNullOrWhiteSpace(txtDonGia.Text))
            {
                MessageBox.Show("Vui long nhap day du tat ca thong tin", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            //check ma 
            if(danhSach.Any(x=>x.MaDon.Equals(maDon, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ma don nay da ton tai!", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtMaDon.Focus();
                return;
            }
            //ngay ban <= ngay hien tai
            if(dpNgayBan.SelectedDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Ngay ban phai truoc hoac bang ngay hien tai!", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpNgayBan.Focus();
                return;
            }
            if(!int.TryParse(txtSoLuong.Text,out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("So luong phai la so nguyen lon hon 0", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSoLuong.Focus();
                return;
            }
            if (!double.TryParse(txtDonGia.Text, out double donGia) || donGia <= 0)
            {
                MessageBox.Show("Don gia phai la so thuc lon hon 0", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDonGia.Focus();
                return;
            }
            //Đọc dữ liệu từ DatePicker, RadioButton, ComboBox
            DateTime ngayBan = dpNgayBan.SelectedDate.Value;
            string loaiKhach = (radVIP.IsChecked == true) ? "VIP" : "Thuong";
            string danhMuc = (cbDanhMuc.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            //Tạo DonHang và thêm vào List
            DonHang dh = new DonHang
            {
                MaDon = maDon,
                TenSP = tenSP,
                NgayBan = ngayBan,
                LoaiKhach = loaiKhach,
                DanhMuc = danhMuc,
                SoLuong = soLuong,
                DonGia = donGia
            };
            danhSach.Add(dh);

            //Lam moi DataGrid
            dgDanhSach.ItemsSource = null;
            dgDanhSach.ItemsSource = danhSach;

            //lam trang form lai sau khi nhap
            txtMaDon.Clear();
            txtTenSP.Clear();
            dpNgayBan.SelectedDate = null;
            radVIP.IsChecked = true;
            cbDanhMuc.SelectedItem = null;
            txtSoLuong.Clear();
            txtDonGia.Clear();

            txtMaDon.Focus();
        }

        private void btnWindow2_Click(object sender, RoutedEventArgs e)
        {
            if(danhSach.Count == 0)
            {
                MessageBox.Show("Danh sach don hang dang trong", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            double maxTien = danhSach.Max(dh => dh.ThanhTien);
            List<DonHang> dsMax = danhSach.Where(dh => dh.ThanhTien == maxTien).ToList();

            Window2 w2 = new Window2(dsMax);
            w2.ShowDialog();
        }
    }
}
