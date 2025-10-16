using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_DAO
{
    public class TheLoaiDAO
    {
        List<TheLoaiDTO> dsTheLoai = new List<TheLoaiDTO>();

        public List<TheLoaiDTO> LayTatCaTheLoai()
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "SELECT * FROM TheLoai WHERE TinhTrang='1'";
            conn.Open();

            SqlDataReader dr = Dataprovider.TruyVan(query, conn);

            while (dr.Read())
            {
                TheLoaiDTO theLoai = new TheLoaiDTO();
                theLoai.MaTheLoai = dr["MaTheLoai"].ToString();
                theLoai.TenTheLoai = dr["TenTheLoai"].ToString();
                theLoai.GhiChu = dr["GhiChu"].ToString();
                theLoai.TinhTrang = dr["TinhTrang"].ToString();

                dsTheLoai.Add(theLoai);
            }

            dr.Close();
            conn.Close();

            return dsTheLoai;
        }
        public List<TheLoaiDTO> LayDSTheloai()
        {
            List<TheLoaiDTO> ds = new List<TheLoaiDTO>();
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "SELECT * FROM TheLoai WHERE TinhTrang = '1'";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                TheLoaiDTO tl = new TheLoaiDTO
                {
                    MaTheLoai = dr["MaTheLoai"].ToString(),
                    TenTheLoai = dr["TenTheLoai"].ToString(),
                    GhiChu = dr["GhiChu"].ToString(),
                    TinhTrang = dr["TinhTrang"].ToString()
                };
                ds.Add(tl);
            }
            dr.Close();
            conn.Close();
            return ds;
        }

        public bool ThemTheLoai(TheLoaiDTO tl)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "INSERT INTO TheLoai (MaTheLoai, TenTheLoai, GhiChu, TinhTrang) VALUES (@Ma, @Ten, @GhiChu, '1')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", tl.MaTheLoai);
            cmd.Parameters.AddWithValue("@Ten", tl.TenTheLoai);
            cmd.Parameters.AddWithValue("@GhiChu", tl.GhiChu);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool CapNhatTheLoai(TheLoaiDTO tl)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "UPDATE TheLoai SET TenTheLoai = @Ten, GhiChu = @GhiChu WHERE MaTheLoai = @Ma";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", tl.MaTheLoai);
            cmd.Parameters.AddWithValue("@Ten", tl.TenTheLoai);
            cmd.Parameters.AddWithValue("@GhiChu", tl.GhiChu);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool XoaTheLoai(string maTheLoai)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "UPDATE TheLoai SET TinhTrang = '0' WHERE MaTheLoai = @Ma";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", maTheLoai);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

    }
}
