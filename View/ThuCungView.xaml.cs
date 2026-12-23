using System.Data;
using System.Diagnostics;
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
using ViewModel;
using Model;
using _25521851_BT06;

namespace View
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class ThuCungView : Window
    {
        public ThuCungView()
        {
            InitializeComponent();
        }


        
        ThuCungModel tcChon = null; 
        List<string> lstThongBao = new List<string> { "Thêm thành công", "Xoá thành công", "Sửa thành công" }; 
        List<string> lstThongBaoLoi = new List<string> { "Thú cưng đã tồn tại", "Tên không hợp lệ ",
            "Ngày nhận không hợp lệ", "Tình trạng không được để trống", "Cấp độ không được để trống",
            "Chưa chọn thú cưng cần xoá", "Chưa chọn thú cưng cần xem chi tiết"}; 

        List<string> lstTinhTrang = new List<string> { "Khỏe mạnh", "Đang điều trị", "Cần theo dõi" };
        List<string> lstCapDo = new List<string> { "Cơ bản", "Đặt biệt", "Nâng cao" };

        public ThuCungModel TcChon { get => tcChon; set => tcChon = value; }

        
        private void HienThiManHinh()
        {
            cbbCapDo.ItemsSource = lstCapDo;
            cbbTinhTrang.ItemsSource = lstTinhTrang; 

            ThuCungViewModel QLTC = new ThuCungViewModel();
            DataTable dt = QLTC.LayTatCaThuCung();

            if(dt != null && dt.Rows.Count > 0)
            {
                int maTCMoi = int.Parse(((string)dt.Compute("MAX(MaThuCung)", "")).Substring(2)) + 1;
                tbMaThuCung.Text = "TC" + maTCMoi.ToString("D3");
                dgThuCung.ItemsSource = dt.DefaultView; 
            }
            else
            {
                tbMaThuCung.Text = "TC001";
            }
            GanDuLieuLenManHinh(null); 

        }
        
        private void GanDuLieuLenManHinh(ThuCungModel tc)
        {
            if (tc != null)
            {
                tbMaThuCung.Text = tc.MaThuCung;
                tbTenThuCung.Text = tc.TenThuCung;
                cbbCapDo.SelectedValue = tc.CapDo.ToString(); 
                cbbTinhTrang.SelectedValue = tc.TinhTrang.ToString();
                dpNgayNhanChamSoc.SelectedDate = tc.NgayNhanChamSoc;
            }
            else
            {
                tbTenThuCung.Text = "";
                cbbCapDo.SelectedIndex = 0;
                cbbTinhTrang.SelectedIndex = 0; 
                dpNgayNhanChamSoc.SelectedDate = DateTime.Now; 
            }
        }
        
        private ThuCungModel LayDuLieuTuManHinh()
        {
            ThuCungModel tc = new ThuCungModel();

            tc.MaThuCung = tbMaThuCung.Text;
            tc.TenThuCung = tbTenThuCung.Text;
            tc.NgayNhanChamSoc = dpNgayNhanChamSoc.SelectedDate.Value;
            tc.TinhTrang = cbbTinhTrang.SelectedValue.ToString();
            tc.CapDo = cbbCapDo.SelectedValue.ToString();
            
            return tc;
        }
        
        private int KiemTraHopLe()
        {
            if (tbTenThuCung.Text.Equals("")) 
                return 1;
            else if (dpNgayNhanChamSoc.SelectedDate == null)
                return 2;
            else if (cbbTinhTrang.SelectedItem == null)
                return 3;
            else if (cbbCapDo.SelectedItem == null)
                return 4;
            else if (KiemTraTonTaiThuCung(tbMaThuCung.Text) == true)
                return 0;
            else return 100;            
        }
        private bool KiemTraTonTaiThuCung(string MaTC) {
            ThuCungViewModel QLTC = new ThuCungViewModel();
            return QLTC.KiemTraTonTaiThuCung(MaTC); 
        }
        private void DgThuCung_SelectionChanged(object sender, SelectionChangedEventArgs e) 
        {
            if (dgThuCung.SelectedItem != null) {
                DataRowView? row = dgThuCung.SelectedItem as DataRowView;
                if (row != null) {
                    tcChon = new ThuCungModel(); 
                    tcChon.MaThuCung = row["MaThuCung"].ToString(); 
                    tcChon.TenThuCung = row["TenThuCung"].ToString(); 
                    tcChon.CapDo = row["CapDo"].ToString(); 
                    tcChon.TinhTrang = row["TinhTrang"].ToString(); 
                    tcChon.NgayNhanChamSoc = Convert.ToDateTime(row["NgayNhanChamSoc"]); 
                }
                GanDuLieuLenManHinh(tcChon);
            }
            else 
            {
                tcChon = null;
            }
        }
        private void ThuCungView_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                HienThiManHinh();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }

        }
        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int kt = KiemTraHopLe(); 
                if(kt != 100)
                {
                    MessageBox.Show(lstThongBaoLoi[kt]); 
                    HienThiManHinh(); 
                    return; 
                }
                ThuCungModel tc = LayDuLieuTuManHinh(); 
                ThuCungViewModel QLTC = new ThuCungViewModel();
                int nrow = QLTC.ThemThuCung(tc); 
                if(nrow > 0)
                {
                    MessageBox.Show(lstThongBao[0]); 
                    HienThiManHinh() ;
                }
            }
            catch(Exception ex) { Debug.WriteLine(ex); }
        }
        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (tcChon == null)
            {
                MessageBox.Show(lstThongBaoLoi[5]);
                HienThiManHinh();
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xoá?", "Xác nhận xoá"
                ,                             
                MessageBoxButton.YesNo,                       
                MessageBoxImage.Warning                       
            );

            if (result == MessageBoxResult.Yes)
            {
                
                try
                {
                    ThuCungViewModel QLTC = new ThuCungViewModel();
                    int nrow = QLTC.XoaThuCung(tcChon);
                    if (nrow > 0)
                    {
                        MessageBox.Show(lstThongBao[1]);
                        HienThiManHinh();
                    }
                }
                catch (Exception ex) { Debug.WriteLine(ex); }
            }
        }
        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int kt = KiemTraHopLe(); 
                if(kt != 100 && kt != 0)
                {
                    MessageBox.Show(lstThongBaoLoi[kt]); 
                    HienThiManHinh(); 
                    return; 
                }
                ThuCungViewModel QLTC = new ThuCungViewModel();
                ThuCungModel tc = LayDuLieuTuManHinh(); 
                int nrow = QLTC.SuaThuCung(tc); 
                if(nrow > 0)
                {
                    MessageBox.Show(lstThongBao[2]); 
                    HienThiManHinh() ;
                }
            }
            catch(Exception ex) { Debug.WriteLine(ex); }
        }
        private void btnTimKiem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string text = tbTimKiem.Text;
                ThuCungViewModel QLTC = new ThuCungViewModel();
                DataTable dt = QLTC.TimKiemThuCungTheoTen(text);
                if(dt != null)
                    dgThuCung.ItemsSource = dt.DefaultView; 
            }
            catch (Exception ex) { Debug.WriteLine(ex); }

        }

        void LayDuLieuTuForm(string message)
        {
            MessageBox.Show(message);
            HienThiManHinh(); 
        }

        private void btnXemChiTiet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (tcChon == null)
                {
                    MessageBox.Show(lstThongBaoLoi[6]);
                    HienThiManHinh();
                    return;
                }
                SecondWindow sw = new SecondWindow();
                sw.tcChon = tcChon;
                sw.sendData = LayDuLieuTuForm;
                sw.Show();

            }
            catch (Exception ex) { Debug.WriteLine(ex); }

        }

        private void btnThoat_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}