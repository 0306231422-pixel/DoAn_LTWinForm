using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_DAO
{
    public static class Dataprovider
    {
       static string strKetNoi = "Data Source=.;Initial Catalog=QLThuVien_WinForm;Integrated Security=True";
        public static SqlConnection TaoKetNoi()
        {
            SqlConnection conn=new SqlConnection(strKetNoi);
            return conn;
        }
        public static SqlDataReader TruyVan(string strKetNoi, SqlConnection conn)
        {
            SqlCommand comm = new SqlCommand(strKetNoi,conn);
            return comm.ExecuteReader();
        }
        public static DataTable ExecuteQuery(string query, object[] parameters = null)
        {
            SqlConnection conn = TaoKetNoi();
            SqlCommand command = new SqlCommand(query, conn);
            if (parameters != null)
            {
                string[] paramNames = query.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < parameters.Length; i++)
                {
                    command.Parameters.AddWithValue(paramNames[i], parameters[i]);
                }
            }
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public static int ExecuteNonQuery(string query, object[] parameters = null)
        {
            SqlConnection conn = TaoKetNoi();
            SqlCommand command = new SqlCommand(query, conn);
            if (parameters != null)
            {
                string[] paramNames = query.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < parameters.Length; i++)
                {
                    command.Parameters.AddWithValue(paramNames[i], parameters[i]);
                }
            }
            conn.Open();
            int result = command.ExecuteNonQuery();
            conn.Close();
            return result;
        }
        public static object ExecuteScalar(string query, object[] parameters = null)
        {
            SqlConnection conn = TaoKetNoi();
            SqlCommand command = new SqlCommand(query, conn);
            if (parameters != null)
            {
                string[] paramNames = query.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < parameters.Length; i++)
                {
                    command.Parameters.AddWithValue(paramNames[i], parameters[i]);
                }
            }
            conn.Open();
            object result = command.ExecuteScalar();
            conn.Close();
            return result;
        }
    }
}
