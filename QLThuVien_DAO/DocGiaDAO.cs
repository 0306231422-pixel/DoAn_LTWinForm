using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_DAO
{

    public class DocGiaDAO
    {
        List<DocGiaDTO> dsDocGia = new List<DocGiaDTO>();
        public List<DocGiaDTO> LayTatCaDocGia()
        {
            List<DocGiaDTO> dsDocGia = new List<DocGiaDTO>();
            string selectDocGia = "SELECT * FROM DocGia WHERE TinhTrang = '1'";

            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                conn.Open();
                SqlDataReader dr = Dataprovider.TruyVan(selectDocGia, conn);
                while (dr.Read())
                {
                    DocGiaDTO docGia = new DocGiaDTO
                    {
                        MaDocGia = dr["MaDocGia"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        GioiTinh = dr["GioiTinh"].ToString(),
                        NgaySinh = DateTime.Parse(dr["NgaySinh"].ToString()),
                        SDT = dr["SDT"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString()
                    };
                    dsDocGia.Add(docGia);
                }
                dr.Close();
            }
            return dsDocGia;
        }

        public bool ThemDocGia(DocGiaDTO dg)
        {
            string query = $"INSERT INTO DocGia (MaDocGia, HoTen, GioiTinh, NgaySinh, SDT, DiaChi, TinhTrang) VALUES ('{dg.MaDocGia}', N'{dg.HoTen}', N'{dg.GioiTinh}', '{dg.NgaySinh:yyyy-MM-dd}', '{dg.SDT}', N'{dg.DiaChi}', '1')";
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatDocGia(DocGiaDTO dg)
        {
            string query = $"UPDATE DocGia SET HoTen = N'{dg.HoTen}', GioiTinh = N'{dg.GioiTinh}', NgaySinh = '{dg.NgaySinh:yyyy-MM-dd}', SDT = '{dg.SDT}', DiaChi = N'{dg.DiaChi}' WHERE MaDocGia = '{dg.MaDocGia}'";
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaDocGia(string maDG)
        {
            string query = $"UPDATE DocGia SET TinhTrang = '0' WHERE MaDocGia = '{maDG}'";
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<DocGiaDTO> TimKiemDocGia(string maDG)
        {
            List<DocGiaDTO> ds = new List<DocGiaDTO>();
            string query = $"SELECT * FROM DocGia WHERE TinhTrang = '1' AND MaDocGia LIKE '%{maDG}%'";
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                conn.Open();
                SqlDataReader dr = Dataprovider.TruyVan(query, conn);
                while (dr.Read())
                {
                    DocGiaDTO dg = new DocGiaDTO
                    {
                        MaDocGia = dr["MaDocGia"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        GioiTinh = dr["GioiTinh"].ToString(),
                        NgaySinh = DateTime.Parse(dr["NgaySinh"].ToString()),
                        SDT = dr["SDT"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString()
                    };
                    ds.Add(dg);
                }
                dr.Close();
            }
            return ds;
        }
        public List<DocGiaDTO> ThongKeDocGiaTheoGioiTinh(string gioiTinh)
        {
            List<DocGiaDTO> ds = new List<DocGiaDTO>();
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string query = "SELECT * FROM DocGia WHERE TinhTrang = '1'";
                if (!string.IsNullOrEmpty(gioiTinh))
                {
                    query += " AND GioiTinh = @GioiTinh";
                }
                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(gioiTinh))
                {
                    cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                }
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DocGiaDTO dg = new DocGiaDTO
                    {
                        MaDocGia = dr["MaDocGia"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        GioiTinh = dr["GioiTinh"].ToString(),
                        NgaySinh = DateTime.Parse(dr["NgaySinh"].ToString()),
                        SDT = dr["SDT"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString()
                    };
                    ds.Add(dg);
                }
                dr.Close();
            }
            return ds;
        }
    }
}
