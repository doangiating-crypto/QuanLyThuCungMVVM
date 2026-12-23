namespace Model
{
    public class ThuCungModel
    {
        string _maThuCung;
        string _tenThuCung;
        DateTime _ngayNhanChamSoc;
        string _tinhTrang;
        string _capDo; 

        public ThuCungModel() { }

        //ADD NULLABLE 

        public string MaThuCung { get => _maThuCung; set => _maThuCung = value; }
        public string TenThuCung { get => _tenThuCung; set => _tenThuCung = value; }
        public string? TinhTrang { get => _tinhTrang; set => _tinhTrang = value; }
        public string? CapDo { get => _capDo; set => _capDo = value; }
        public DateTime? NgayNhanChamSoc { get => _ngayNhanChamSoc; set => _ngayNhanChamSoc = (DateTime)value; }
    }
}
