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

namespace De4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<KhachHang> danhSach = new List<KhachHang>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            if(string.IsNullOrWhiteSpace(maKH)||
                string.IsNullOrWhiteSpace(hoTen)||
                dpNgayMua.SelectedDate == null||
                cbKhuVuc.SelectedItem == null||
                string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui long nhap day du tat ca cac truong du lieu", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if(danhSach.Any(x=>x.HoTen.Equals(hoTen, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ho ten khach hang nay da ton tai!", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtHoTen.Focus();
                return;
            }

            if(dpNgayMua.SelectedDate.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("Ngay mua khong duoc sau ngay hien tai!", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpNgayMua.Focus();
                return;
            }
            if(!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("SL ban phai la so nguyen lon hon 0", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSoLuong.Focus();
                return;
            }
            // doc du lieu tu cac o dac biet 
            DateTime ngayMua = dpNgayMua.SelectedDate.Value;
            string khuVuc = (cbKhuVuc.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            KhachHang kh = new KhachHang
            {
                MaKH = maKH,
                HoTen = hoTen,
                NgayMua = ngayMua,
                KhuVuc = khuVuc,
                SLBan = soLuong
            };
            danhSach.Add(kh);

            // lam moi datagrid
            dgDanhSach.ItemsSource = null;
            dgDanhSach.ItemsSource = danhSach;

            // clear form nhap lieu
            txtMaKH.Clear();
            txtHoTen.Clear();
            dpNgayMua.SelectedDate = null;
            cbKhuVuc.SelectedItem = null;
            txtSoLuong.Clear();
            txtMaKH.Focus();
        }

        private void btnWindow2_Click(object sender, RoutedEventArgs e)
        {
            KhachHang chon = dgDanhSach.SelectedItem as KhachHang;
            if(chon == null)
            {
                MessageBox.Show("Vui long chon mot khach hang", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            Window2 w2 = new Window2(chon);
            w2.ShowDialog();
        }
    }
}
