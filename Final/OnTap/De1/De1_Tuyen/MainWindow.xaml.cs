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
using Microsoft.EntityFrameworkCore;
using De1_Tuyen.Models;

namespace De1_Tuyen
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadComBoxKhoa();
            LoadData();
        }
        private void LoadComBoxKhoa()
        {
            using (var db = new QuanLySinhVienDbContext())
            {
                cbKhoa.ItemsSource = db.KhoaTts.ToList();
                cbKhoa.DisplayMemberPath = "TenKhoa";
                cbKhoa.SelectedValuePath = "MaKhoa";
            }
        }
        private void LoadData()
        {
            using (var db = new QuanLySinhVienDbContext())
            {
                var ds = db.SinhViens
                    .Include(sv => sv.MaKhoaNavigation)
                    .OrderByDescending(sv => sv.SoLanXs)
                    .ToList()
                    .Select(sv => new
                    {
                        sv.MaSv,
                        sv.HoTen,
                        sv.SoLanXs,
                        sv.MaKhoa,
                        TenKhoa = sv.MaKhoaNavigation != null ? sv.MaKhoaNavigation.TenKhoa : "",
                        TienThuong = (sv.SoLanXs >= 5) ? 500000 :
                                     (sv.SoLanXs > 1) ? 200000 : 0
                    })
                    .ToList();
                dgDanhSach.ItemsSource = ds;
            }
        }

        private void dgDanhSach_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDanhSach.SelectedItem == null) return;

            dynamic chon = dgDanhSach.SelectedItem;

            txtMaSV.Text = chon.MaSv.ToString();
            txtHoTen.Text = chon.HoTen.ToString();
            txtSoLanXS.Text = chon.SoLanXs.ToString();
            cbKhoa.SelectedValue = chon.MaKhoa;
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtMaSV.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtSoLanXS.Text) ||
                cbKhoa.SelectedValue == null)
            {
                MessageBox.Show("Vui long nhap day du thong tin!", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if(!int.TryParse(txtMaSV.Text,out int maSV))
            {
                MessageBox.Show("Ma sinh vien phai so nguyen!", "CANH BAO", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtMaSV.Focus();
                return;
            }

            if (!int.TryParse(txtSoLanXS.Text, out int soLanXS)|| soLanXS<1)
            {
                MessageBox.Show("Ma sinh vien phai so nguyen!", "CANH BAO", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSoLanXS.Focus();
                return;
            }

            using (var db = new QuanLySinhVienDbContext())
            {
                if(db.SinhViens.Any(sv=>sv.MaSv == maSV))
                {
                    MessageBox.Show("Ma SV nay da ton tai!", "Trung ma", MessageBoxButton.OK, MessageBoxImage.Error);
                    txtMaSV.Focus() ;
                    return;
                }
                double tienThuong = (soLanXS >= 5) ? 500_000 :
                                    (soLanXS > 1) ? 200_000 : 0;
                SinhVien svMoi = new SinhVien
                {
                    MaSv = maSV,
                    HoTen = txtHoTen.Text.Trim(),
                    SoLanXs = soLanXS,
                    TienThuong = tienThuong,
                    MaKhoa = (int)cbKhoa.SelectedValue
                };
                db.SinhViens.Add(svMoi);
                db.SaveChanges();
            }
            LoadData();
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtSoLanXS.Clear();
            cbKhoa.SelectedItem = null;
            txtMaSV.Focus();
            MessageBox.Show("Them sinh vien thanh cong!", "Thong bao");
        }

        private void btnTim_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new QuanLySinhVienDbContext())
            {
                var ds = db.SinhViens
                    .Include(sv => sv.MaKhoaNavigation)
                    .Where(sv =>  sv.MaKhoa ==1)
                    .OrderByDescending(sv => sv.SoLanXs)
                    .ToList()
                    .Select(sv => new
                    {
                        sv.MaSv,
                        sv.HoTen,
                        sv.SoLanXs,
                        sv.MaKhoa,
                        TenKhoa = sv.MaKhoaNavigation != null ? sv.MaKhoaNavigation.TenKhoa : "",
                        TienThuong = (sv.SoLanXs >= 5) ? 500000 :
                                     (sv.SoLanXs > 1) ? 200000 : 0
                    })
                    .ToList();
                Window2 w2 = new Window2(ds);
                w2.ShowDialog();
            }
        }
    }
}