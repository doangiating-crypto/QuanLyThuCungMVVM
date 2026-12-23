using Model;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Windows;
using ViewModel;

namespace _25521851_BT06
{
    /// <summary>
    /// Interaction logic for SecondWindow.xaml
    /// </summary>
    public partial class SecondWindow : Window{
        private ThuCungModel _tc;
        public delegate void SendDataDelegate(string message);
        public SendDataDelegate sendData;
        List<string> lstThongBao = new List<string> { "Thêm thành công", "Xoá thành công", "Sửa thành công" };
        List<string> lstThongBaoLoi = new List<string> { "Thú cưng đã tồn tại", "Tên không hợp lệ ",
            "Ngày nhận không hợp lệ", "Tình trạng không được để trống", "Cấp độ không được để trống",
            "Chưa chọn thú cưng cần xoá", "Chưa chọn thú cưng cần xem chi tiết"};

        List<string> lstTinhTrang = new List<string> { "Khỏe mạnh", "Đang điều trị", "Cần theo dõi" };
        List<string> lstCapDo = new List<string> { "Cơ bản", "Đặt biệt", "Nâng cao" };
        private void GanDuLieuLenManHinh(ThuCungModel tc)
        {
            tbMaThuCung.Text = tc.MaThuCung.ToString();
            tbTenThuCung.Text = tc.TenThuCung.ToString();
            cbbCapDo.SelectedValue = tc.CapDo.ToString();
            cbbTinhTrang.SelectedValue = tc.TinhTrang.ToString();
            dpNgayNhanChamSoc.SelectedDate = tc.NgayNhanChamSoc;
        }

        private void HienThiManHinh()
        {
            cbbCapDo.ItemsSource = lstCapDo;
            cbbTinhTrang.ItemsSource = lstTinhTrang;
            GanDuLieuLenManHinh(tcChon);
        }

        private ThuCungModel LayDuLieuTuManHinh()
        {
            ThuCungModel tc = new ThuCungModel();
            tc.MaThuCung = tbMaThuCung.Text.ToString();
            tc.TenThuCung = tbTenThuCung.Text.ToString();
            tc.CapDo = cbbCapDo.SelectedValue.ToString();
            tc.TinhTrang = cbbTinhTrang.SelectedValue.ToString();
            tc.NgayNhanChamSoc = dpNgayNhanChamSoc.SelectedDate;

            return tc;
        }
        private bool KiemTraTrung()
        {
            ThuCungViewModel qltc = new ThuCungViewModel();
            return qltc.KiemTraTonTaiThuCung(tbMaThuCung.Text); 
        }
        private int KiemTraHopLe()
        {
            if (tbTenThuCung.Text.Equals(""))
                return 1;
            else if (cbbCapDo.SelectedValue == null)
                return 2;
            else if (cbbTinhTrang.SelectedValue == null)
                return 3;
            else if (dpNgayNhanChamSoc.SelectedDate == null)
                return 4;
            else if (KiemTraTrung() == true)
                return 0;
            else
                return 100; 
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            HienThiManHinh();
        }

        private void btnCapNhap_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int kt = KiemTraHopLe();
                if (kt != 100 && kt != 0)
                {
                    MessageBox.Show(lstThongBaoLoi[kt]);
                    HienThiManHinh();
                    return; 
                }

                ThuCungViewModel qltc = new ThuCungViewModel();
                ThuCungModel tc = LayDuLieuTuManHinh();
                int kq = qltc.SuaThuCung(tc);
                if (kq > 0)
                {
                    sendData?.Invoke(lstThongBao[2]);
                    Close(); 
                }
            }catch(Exception ex) { Debug.WriteLine(ex.Message); }
        }


        public SecondWindow()
        {
            InitializeComponent();
        }

        public ThuCungModel tcChon { get => _tc; set => _tc = value; }



    }
}
