using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class Provider
    {
        public static string ConnectionString = @"Data Source=DDOT\MSSQLSERVER01;Initial Catalog=QuanLyThuCung_DB;
                                                    Integrated Security=True;Trust Server Certificate=True";
        SqlConnection? Connection { get; set; }

        public void Connect()
        {
            try
            {
                if (Connection == null)
                    Connection = new SqlConnection(ConnectionString);
                if (Connection.State != ConnectionState.Closed)
                    Connection.Close();
                Connection.Open();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DisConnect()
        {
            if (Connection != null && Connection.State == ConnectionState.Open)
                Connection.Close();
        }

        public DataTable Select(CommandType commandType, string sqlSQL, params SqlParameter[] parameters)
        {
            DataTable dt;
            try
            {
                Connect();
                SqlCommand cmd = Connection.CreateCommand();
                cmd.CommandType = commandType;
                cmd.CommandText = sqlSQL;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                DisConnect();
            }
            return dt;
        }

        public int ExecuteNonQuery(CommandType commandType, string sqlSQL, params SqlParameter[] parameters)
        {
            int nRow = 0;
            try
            {
                Connect();
                SqlCommand cmd = Connection.CreateCommand();
                cmd.CommandType = commandType;
                cmd.CommandText = sqlSQL;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                nRow = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                DisConnect();
            }
            return nRow;
        }

    }
}
