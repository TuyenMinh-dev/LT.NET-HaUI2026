using De3.Models;
using Microsoft.EntityFrameworkCore;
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

namespace De3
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
            LoadComboBox();
            LoadData();
        }
        private void LoadComboBox()
        {
            using (var db = new QlduocPhamContext())
            {
                cbDanhMuc.ItemsSource = db.DanhMucThuocs.ToList();
                cbDanhMuc.DisplayMemberPath = "TenDm";
                cbDanhMuc.SelectedValuePath = "MaDm";
            }
        }
        private void LoadData()
        {
            using (var db = new QlduocPhamContext())
            {
                var ds = db.Thuocs.
                    Include(t => t.MaDmNavigation).
                    Where(t => t.SoLuong <= 200).
                    OrderBy(t => t.TenThuoc).ToList().
                    Select(t => new
                    {
                        t.MaThuoc,
                        t.TenThuoc,
                        t.GiaBan,
                        t.SoLuong,
                        t.MaDm,
                        TenDM = t.MaDmNavigation != null ? t.MaDmNavigation.TenDm : "",
                        ThanhTien = (t.GiaBan) * t.SoLuong
                    }).ToList();
                dgDanhSach.ItemsSource = ds;
            }
        }
        private void btnThem_Click(object sender, RoutedEventArgs e)
        {    
            string maThuoc = txtMaThuoc.Text.Trim();
            string tenThuoc = txtTenThuoc.Text.Trim();
            if(string.IsNullOrWhiteSpace(txtMaThuoc.Text)||
                string.IsNullOrWhiteSpace(txtGiaBan.Text)||
                string.IsNullOrWhiteSpace(txtSoLuong.Text)||
                string.IsNullOrWhiteSpace(txtTenThuoc.Text)||
                cbDanhMuc.SelectedValue == null)
            {
                MessageBox.Show("Vui long nhap day du thong tin", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;            
            }
            if(!int.TryParse(txtSoLuong.Text, out int SLG) || SLG <= 0)
            {
                MessageBox.Show("So luong phai la so nguyen", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                txtSoLuong.Focus();
                return;
            }
            if(!double.TryParse(txtGiaBan.Text, out double Gia) || Gia <= 0)
            {
                MessageBox.Show("Gia ban phai la so thuc duong", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                txtGiaBan.Focus();
                return;
            }
            using (var db = new QlduocPhamContext())
            {
                if (db.Thuocs.Any(t => t.MaThuoc == maThuoc))
                {
                    MessageBox.Show("Ma thuoc nay da ton tai!", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtMaThuoc.Focus();
                    return;
                }
                Thuoc thuocMoi = new Thuoc
                {
                    MaThuoc = maThuoc,
                    TenThuoc = tenThuoc,
                    GiaBan = Gia,
                    SoLuong = SLG,
                    MaDm = cbDanhMuc.SelectedValue.ToString()

                };
                db.Thuocs.Add(thuocMoi);
                db.SaveChanges();
                LoadData();
                Clear_All();
                MessageBox.Show("Them thuoc thanh cong!", "Thong bao",
                        MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void Clear_All()
        {
            txtMaThuoc.Clear();
            txtGiaBan.Clear();
            txtSoLuong.Clear();
            txtTenThuoc.Clear();
            cbDanhMuc.SelectedValue = null;
            txtMaThuoc.Focus();
        }

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            string maThuoc = txtMaThuoc.Text.Trim();
            string tenThuoc = txtTenThuoc.Text.Trim();
            if (string.IsNullOrWhiteSpace(txtMaThuoc.Text) ||
                string.IsNullOrWhiteSpace(txtGiaBan.Text) ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                string.IsNullOrWhiteSpace(txtTenThuoc.Text) ||
                cbDanhMuc.SelectedValue == null)
            {
                MessageBox.Show("Vui long chon loai thuoc muon sua", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtSoLuong.Text, out int SLG) || SLG <= 0)
            {
                MessageBox.Show("So luong phai la so nguyen", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                txtSoLuong.Focus();
                return;
            }
            if (!double.TryParse(txtGiaBan.Text, out double Gia) || Gia <= 0)
            {
                MessageBox.Show("Gia ban phai la so thuc duong", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                txtGiaBan.Focus();
                return;
            }
            using (var db = new QlduocPhamContext())
            {
                Thuoc ThuocSua = db.Thuocs.Find(maThuoc);
                if (ThuocSua == null)
                {
                    MessageBox.Show("Vui long chon thuoc muon sua thong tin", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ThuocSua.TenThuoc = tenThuoc;
                ThuocSua.GiaBan = Gia;
                ThuocSua.SoLuong = SLG;
                ThuocSua.MaDm = cbDanhMuc.SelectedValue.ToString();
                db.SaveChanges();
               
            }
            LoadData();
            Clear_All();
            MessageBox.Show("Sua thuoc thanh cong!", "Thong bao",
                    MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            if(dgDanhSach.SelectedItem == null){
                MessageBox.Show("Vui long chon benh nhan can xoa!", "Thong bao!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            dynamic chon = dgDanhSach.SelectedItem;// lay dong vua click
            string maThuoc = chon.MaThuoc.Trim();
            var traLoi = MessageBox.Show($"Ban co chac chan muon xoa benh nhan co ma {maThuoc} - '{chon.TenThuoc}' khong? ", "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (traLoi != MessageBoxResult.Yes) return; // dung ham neu khong chon yes
            //3. vao sql de tim va xoa
            using (var db = new QlduocPhamContext())
            {
                Thuoc ThuocXoa = db.Thuocs.Find(maThuoc);
                if (ThuocXoa != null)
                {
                    db.Thuocs.Remove(ThuocXoa);
                    db.SaveChanges();
                }
            }
            //4. load lai giao dien
            LoadData();
            Clear_All();
            MessageBox.Show("Da xoa benh nhan!", "Thong bao");
        }

        private void btnTim_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new QlduocPhamContext())
            {
                var dsTK = db.Thuocs.
                    Include(t => t.MaDmNavigation).
                    ToList().
                    GroupBy(t => new // tach nhom theo khoa
                    {
                        MaDm = t.MaDm,
                        TenDm = t.MaDmNavigation != null ? t.MaDmNavigation.TenDm : ""
                    })
                    .Select(g => new
                    {
                        MaDm = g.Key.MaDm,
                        TenDm = g.Key.TenDm,
                        TongDM = g.Sum(t => (t.SoLuong ?? 0) * (t.GiaBan ?? 0))
                    })
                    .ToList();
                Window2 w2 = new Window2(dsTK);
                w2.ShowDialog();
            }
        }

        private void dgDanhSach_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDanhSach.SelectedItem == null) return;

            dynamic chon = dgDanhSach.SelectedItem;
            txtMaThuoc.Text = chon.MaThuoc.ToString();
            txtTenThuoc.Text = chon.TenThuoc.ToString();
            txtSoLuong.Text = chon.SoLuong.ToString();
            txtGiaBan.Text = chon.GiaBan.ToString();
            cbDanhMuc.SelectedValue = chon.MaDm;
            
        }
    }
}