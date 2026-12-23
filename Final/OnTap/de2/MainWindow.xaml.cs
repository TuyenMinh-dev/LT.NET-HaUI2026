using de2.Models;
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

namespace de2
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
            LoadComboBoxKhoa();
            LoadData();
        }

        private void LoadComboBoxKhoa()
        {
            using (var db = new QlbenhNhanContext())
            {
                cbKhoa.ItemsSource = db.KhoaKhams.ToList();
                cbKhoa.DisplayMemberPath = "Tenkhoa";
                cbKhoa.SelectedValuePath = "Makhoa";

            }
        }
        private void LoadData()
        {
            using (var db = new QlbenhNhanContext()) {
                var ds = db.BenhNhans.
                    Where(bn => bn.SongayNv <= 20).
                    OrderByDescending(bn => bn.SongayNv).
                    ToList().
                    Select(bn => new
                    {
                        Mabn = bn.Mabn.Trim(),
                        bn.Hoten,
                        bn.Makhoa,
                        bn.Diachi,
                        bn.SongayNv,
                        VienPhi = (bn.SongayNv ?? 0) * 60_000
                    }).
                    ToList();
                dgDanhSach.ItemsSource = ds;
            }
        }

       

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            string maBN = txtMaBN.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrWhiteSpace(maBN) ||
                string.IsNullOrWhiteSpace(hoTen) ||
                string.IsNullOrWhiteSpace(diaChi) ||
                string.IsNullOrWhiteSpace(txtSoNgayNamVien.Text)||
                cbKhoa.SelectedValue == null)
            {
                MessageBox.Show("Vui long nhap thong tin day du!", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if(!int.TryParse(txtSoNgayNamVien.Text,out int soNgay) || soNgay <= 0)
            {
                MessageBox.Show("So ngay nhap vien phai la so nguyen va > 0", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSoNgayNamVien.Focus();
                return;
            }
            using (var db = new QlbenhNhanContext())
            {
                if(db.BenhNhans.Any(sv=>sv.Mabn == maBN))
                {
                    MessageBox.Show("Ma SV nay da ton tai!", "Trung ma", MessageBoxButton.OK, MessageBoxImage.Error);
                    txtMaBN.Focus();
                    return;
                }
                BenhNhan bn = new BenhNhan
                {
                    Mabn = maBN,
                    Hoten = hoTen,
                    Diachi = diaChi,
                    SongayNv = soNgay,
                    Makhoa = cbKhoa.SelectedValue.ToString()
                };
                db.BenhNhans.Add(bn);
                db.SaveChanges();
                LoadData();
                clear_All();
                MessageBox.Show("Da them thanh cong mot benh nhan", "Thong bao");
            }
        }
        private void clear_All()
        {
            txtMaBN.Clear();
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtSoNgayNamVien.Clear();
            cbKhoa.SelectedValue= null;
            txtMaBN.Focus() ;
        }

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            string maBN = txtMaBN.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrWhiteSpace(maBN) ||
                string.IsNullOrWhiteSpace(hoTen) ||
                string.IsNullOrWhiteSpace(diaChi) ||
                string.IsNullOrWhiteSpace(txtSoNgayNamVien.Text) ||
                cbKhoa.SelectedValue == null)
            {
                MessageBox.Show("Vui long chon benh nhan!", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtSoNgayNamVien.Text, out int soNgay) || soNgay <= 0)
            {
                MessageBox.Show("So ngay nhap vien phai la so nguyen va > 0", "Canh bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSoNgayNamVien.Focus();
                return;
            }
            // 2. Tìm trong SQL và cập nhật
            using (var db = new QlbenhNhanContext())
            {
                BenhNhan bnSua = db.BenhNhans.Find(maBN);
                if(bnSua == null)
                {
                    MessageBox.Show("Vui long chon benh nhan muon sua thong tin", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                    bnSua.Hoten = hoTen;
                    bnSua.Diachi = diaChi;
                    bnSua.SongayNv = soNgay;
                    bnSua.Makhoa = cbKhoa.SelectedValue.ToString();
                    db.SaveChanges();
            }
            LoadData();
            clear_All();
            MessageBox.Show("Cap nhat thong tin thnah cong!", "Thong bao!");
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {   //1. kiem tra da chon dong nao chua
            if (dgDanhSach.SelectedItem == null)
            {
                MessageBox.Show("Vui long chon benh nhan can xoa!", "Thong bao!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            //2. lay ma benh nhan va hoi yes/no
            dynamic chon = dgDanhSach.SelectedItem;// lay dong vua click
            string maBN = chon.Mabn.Trim();
            var traLoi = MessageBox.Show($"Ban co chac chan muon xoa benh nhan co ma {maBN} - '{chon.Hoten}' khong? ","Xac nhan xoa",MessageBoxButton.YesNo,MessageBoxImage.Question);
            if (traLoi != MessageBoxResult.Yes) return; // dung ham neu khong chon yes
            //3. vao sql de tim va xoa
            using (var db = new QlbenhNhanContext())
            {
                BenhNhan bnXoa = db.BenhNhans.Find(maBN);
                if(bnXoa != null)
                {
                    db.BenhNhans.Remove(bnXoa);
                    db.SaveChanges() ;
                }
            }
            //4. load lai giao dien
            LoadData() ;
            clear_All() ;
            MessageBox.Show("Da xoa benh nhan!", "Thong bao");
        }

        private void btnTK_Click(object sender, RoutedEventArgs e)
        {
            using( var db= new QlbenhNhanContext())
            {
                var dsTK = db.BenhNhans.
                    Include(bn => bn.MakhoaNavigation).
                    ToList().
                    GroupBy(bn => new // tach nhom theo khoa
                    {
                        Makhoa = bn.Makhoa,
                        Tenkhoa = bn.MakhoaNavigation != null ? bn.MakhoaNavigation.Tenkhoa : ""
                    })
                    .Select(g => new
                    {
                        Makhoa = g.Key.Makhoa,
                        Tenkhoa = g.Key.Tenkhoa,
                        TongVienPhi = g.Sum(bn => (bn.SongayNv ?? 0) * 60_000)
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
            txtMaBN.Text = chon.Mabn;
            txtHoTen.Text = chon.Hoten;
            txtDiaChi.Text = chon.Diachi;
            txtSoNgayNamVien.Text = chon.SongayNv.ToString();
            cbKhoa.SelectedValue = chon.Makhoa;
        }
    }
}