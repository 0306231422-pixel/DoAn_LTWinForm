using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_DAO
{
    public class NhaXuatBanDAO
    {
        List<NhaXuatBanDTO> dsNhaXuatBan = new List<NhaXuatBanDTO>();

        public List<NhaXuatBanDTO> LayTatCaNhaXuatBan()
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "SELECT * FROM NhaXuatBan WHERE TinhTrang='1'";
            conn.Open();
            SqlDataReader dr = Dataprovider.TruyVan(query, conn);

            while (dr.Read())
            {
                NhaXuatBanDTO nxb = new NhaXuatBanDTO
                {
                    MaNhaXB = dr["MaNhaXB"].ToString(),
                    TenNhaXB = dr["TenNhaXB"].ToString(),
                    GhiChu = dr["GhiChu"].ToString(),
                    TinhTrang = dr["TinhTrang"].ToString()
                };

                dsNhaXuatBan.Add(nxb);
            }

            dr.Close();
            conn.Close();

            return dsNhaXuatBan;
        }

        public List<NhaXuatBanDTO> LayDSNhaXuatBan()
        {
            List<NhaXuatBanDTO> ds = new List<NhaXuatBanDTO>();
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "SELECT * FROM NhaXuatBan WHERE TinhTrang = '1'";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                NhaXuatBanDTO nxb = new NhaXuatBanDTO
                {
                    MaNhaXB = dr["MaNhaXB"].ToString(),
                    TenNhaXB = dr["TenNhaXB"].ToString(),
                    GhiChu = dr["GhiChu"].ToString(),
                    TinhTrang = dr["TinhTrang"].ToString()
                };
                ds.Add(nxb);
            }
            dr.Close();
            conn.Close();
            return ds;
        }

        public bool Them(NhaXuatBanDTO nxb)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "INSERT INTO NhaXuatBan (MaNhaXB, TenNhaXB, GhiChu, TinhTrang) VALUES (@Ma, @Ten, @GhiChu, '1')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", nxb.MaNhaXB);
            cmd.Parameters.AddWithValue("@Ten", nxb.TenNhaXB);
            cmd.Parameters.AddWithValue("@GhiChu", nxb.GhiChu);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool CapNhat(NhaXuatBanDTO nxb)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "UPDATE NhaXuatBan SET TenNhaXB = @Ten, GhiChu = @GhiChu WHERE MaNhaXB = @Ma";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", nxb.MaNhaXB);
            cmd.Parameters.AddWithValue("@Ten", nxb.TenNhaXB);
            cmd.Parameters.AddWithValue("@GhiChu", nxb.GhiChu);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool Xoa(string ma)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "UPDATE NhaXuatBan SET TinhTrang = '0' WHERE MaNhaXB = @Ma";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", ma);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }
    }
}
