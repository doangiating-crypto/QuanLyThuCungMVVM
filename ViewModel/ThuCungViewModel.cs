
    using Microsoft.Data.SqlClient;
    using Model;
    using System.Data;
//TRY CATCH THROW 
//LOI NGAO, Viet Hoa

namespace ViewModel
{
    public class ThuCungViewModel
    {
        public DataTable LayTatCaThuCung()
        {
            try
            {
                Provider p = new Provider();
                string strSQL = "tc_LayTatCaThuCung";
                DataTable dt = p.Select(CommandType.StoredProcedure, strSQL);
                return dt;
            }
            catch
            {
                throw;
            }

        }
        public int XoaThuCung(ThuCungModel tc)
        {
            try
            {
                Provider p = new Provider();
                string strSQL = "tc_XoaThuCung";
                int kq = p.ExecuteNonQuery(CommandType.StoredProcedure, strSQL,
                    new SqlParameter { ParameterName = "@MaThuCung", Value = tc.MaThuCung }
                    );
                return kq;
            }
            catch { throw; }
        }



        public int ThemThuCung(ThuCungModel tc)
        {
            try
            {
                Provider p = new Provider();
                string strSQL = "tc_ThemThuCung";
                int nRow = p.ExecuteNonQuery(CommandType.StoredProcedure, strSQL,
                        new SqlParameter { ParameterName = "@MaThuCung", Value = tc.MaThuCung },
                        new SqlParameter { ParameterName = "@TenThuCung", Value = tc.TenThuCung },
                        new SqlParameter { ParameterName = "@NgayNhanChamSoc", Value = tc.NgayNhanChamSoc },
                        new SqlParameter { ParameterName = "@TinhTrang", Value = tc.TinhTrang },
                        new SqlParameter { ParameterName = "@CapDo", Value = tc.CapDo }
                    );
                return nRow;
            }
            catch
            {
                throw;
            }
        }

        public int SuaThuCung(ThuCungModel tc)
        {
            try
            {
                Provider p = new Provider();
                string strSQL = "tc_SuaThuCung";
                int nRow = p.ExecuteNonQuery(CommandType.StoredProcedure, strSQL,
                        new SqlParameter { ParameterName = "@MaThuCung", Value = tc.MaThuCung },
                        new SqlParameter { ParameterName = "@TenThuCung", Value = tc.TenThuCung },
                        new SqlParameter { ParameterName = "@NgayNhanChamSoc", Value = tc.NgayNhanChamSoc },
                        new SqlParameter { ParameterName = "@TinhTrang", Value = tc.TinhTrang },
                        new SqlParameter { ParameterName = "@CapDo", Value = tc.CapDo }
                    );
                return nRow;
            }
            catch
            {
                throw;
            }
        }

        public DataTable TimKiemThuCungTheoTen(string TenTC)
        {
            try
            {
                Provider p = new Provider();
                string strSQL = "tc_TimKiemThuCungTheoTen";
                DataTable dt = p.Select(CommandType.StoredProcedure, strSQL,
                        new SqlParameter { ParameterName = "@TenThuCung", Value = TenTC }
                    );
                return dt;
            }
            catch
            {
                throw;
            }
        }

        public bool KiemTraTonTaiThuCung(string MaTC)
        {
            try
            {
                Provider p = new Provider();
                string strSQL = "tc_KiemTraTonTaiThuCung";
                DataTable dt = p.Select(CommandType.StoredProcedure, strSQL,
                        new SqlParameter { ParameterName = "@MaThuCung", Value = MaTC }
                    );
                if(dt!= null && dt.Rows.Count > 0)
                return true;
            }
            catch
            {
                throw;
            }
            return false; 
        }


    }
}