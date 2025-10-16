using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_DAO
{
    public class TacGiaDAO
    {
        List<TacGiaDTO> dsTacGia = new List<TacGiaDTO>();
        public List<TacGiaDTO> LayTatCaTacGia()
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "SELECT * FROM TacGia WHERE TinhTrang='1' ";
            conn.Open();

            SqlDataReader dr = Dataprovider.TruyVan(query, conn);

            while (dr.Read())
            {
                TacGiaDTO tg = new TacGiaDTO();
                tg.MaTacGia = dr["MaTacGia"].ToString();
                tg.TenTacGia = dr["TenTacGia"].ToString();
                tg.GhiChu = dr["GhiChu"].ToString();
                tg.TinhTrang = dr["TinhTrang"].ToString();

                dsTacGia.Add(tg);
            }

            dr.Close();
            conn.Close();

            return dsTacGia;
        }
        public List<TacGiaDTO> LayDSTacGia()
        {
            List<TacGiaDTO> ds = new List<TacGiaDTO>();
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "SELECT * FROM TacGia WHERE TinhTrang = '1'";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                TacGiaDTO tg = new TacGiaDTO
                {
                    MaTacGia = dr["MaTacGia"].ToString(),
                    TenTacGia = dr["TenTacGia"].ToString(),
                    GhiChu = dr["GhiChu"].ToString(),
                    TinhTrang = dr["TinhTrang"].ToString()
                };
                ds.Add(tg);
            }
            dr.Close();
            conn.Close();
            return ds;
        }

        public bool ThemTacGia(TacGiaDTO tg)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "INSERT INTO TacGia (MaTacGia, TenTacGia, GhiChu, TinhTrang) VALUES (@Ma, @Ten, @GhiChu, '1')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", tg.MaTacGia);
            cmd.Parameters.AddWithValue("@Ten", tg.TenTacGia);
            cmd.Parameters.AddWithValue("@GhiChu", tg.GhiChu);
            conn.Open();
            int kq = cmd.ExecuteNonQuery();
            conn.Close();
            return kq > 0;
        }

        public bool CapNhatTacGia(TacGiaDTO tg)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "UPDATE TacGia SET TenTacGia = @Ten, GhiChu = @GhiChu WHERE MaTacGia = @Ma";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", tg.MaTacGia);
            cmd.Parameters.AddWithValue("@Ten", tg.TenTacGia);
            cmd.Parameters.AddWithValue("@GhiChu", tg.GhiChu);
            conn.Open();
            int kq = cmd.ExecuteNonQuery();
            conn.Close();
            return kq > 0;
        }

        public bool XoaTacGia(string ma)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "UPDATE TacGia SET TinhTrang = '0' WHERE MaTacGia = @Ma";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", ma);
            conn.Open();
            int kq = cmd.ExecuteNonQuery();
            conn.Close();
            return kq > 0;
        }

    }
}
