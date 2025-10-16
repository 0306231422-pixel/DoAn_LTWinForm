using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_DAO
{
    public class PhieuMuonTraDAO
    {
        public List<PhieuMuonTraDTO> LayTatCaPhieuMuonTra()
        {
            List<PhieuMuonTraDTO> dsPhieuMuonTra = new List<PhieuMuonTraDTO>();
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string selectQuery = @"SELECT pm.MaPhieu, pm.MaDocGia, pm.MaSach, pm.SoLuong, pm.NgayMuon, pm.NgayTra, pm.TrangThai, pm.TinhTrang
                                      FROM PhieuMuonTra pm
                                      JOIN Sach s ON pm.MaSach = s.MaSach
                                      JOIN DocGia dg ON pm.MaDocGia = dg.MaDocGia
                                      WHERE pm.TinhTrang = '1' AND s.TinhTrang = '1' AND dg.TinhTrang = '1'";
                conn.Open();
                SqlDataReader dr = Dataprovider.TruyVan(selectQuery, conn);

                while (dr.Read())
                {
                    PhieuMuonTraDTO phieu = new PhieuMuonTraDTO
                    {
                        MaPhieu = dr["MaPhieu"].ToString(),
                        MaDocGia = dr["MaDocGia"].ToString(),
                        MaSach = dr["MaSach"].ToString(),
                        SoLuong = int.Parse(dr["SoLuong"].ToString()),
                        NgayMuon = DateTime.Parse(dr["NgayMuon"].ToString()),
                        NgayTra = DateTime.Parse(dr["NgayTra"].ToString()),
                        TrangThai = dr["TrangThai"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString()
                    };
                    dsPhieuMuonTra.Add(phieu);
                }
                dr.Close();
            }
            return dsPhieuMuonTra;
        }

        public List<PhieuMuonTraDTO> TimKiemPhieu(string kieuTim, string tuKhoa)
        {
            List<PhieuMuonTraDTO> ds = new List<PhieuMuonTraDTO>();
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string column = kieuTim == "MaDocGia" ? "pm.MaDocGia" : "pm.MaSach";
                string sql = $@"SELECT pm.MaPhieu, pm.MaDocGia, pm.MaSach, pm.SoLuong, pm.NgayMuon, pm.NgayTra, pm.TrangThai, pm.TinhTrang
                                FROM PhieuMuonTra pm
                                JOIN Sach s ON pm.MaSach = s.MaSach
                                JOIN DocGia dg ON pm.MaDocGia = dg.MaDocGia
                                WHERE {column} LIKE @tuKhoa
                                  AND pm.TinhTrang = '1' AND s.TinhTrang = '1' AND dg.TinhTrang = '1'";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PhieuMuonTraDTO phieu = new PhieuMuonTraDTO
                    {
                        MaPhieu = reader["MaPhieu"].ToString(),
                        MaDocGia = reader["MaDocGia"].ToString(),
                        MaSach = reader["MaSach"].ToString(),
                        SoLuong = int.Parse(reader["SoLuong"].ToString()),
                        NgayMuon = DateTime.Parse(reader["NgayMuon"].ToString()),
                        NgayTra = DateTime.Parse(reader["NgayTra"].ToString()),
                        TrangThai = reader["TrangThai"].ToString(),
                        TinhTrang = reader["TinhTrang"].ToString()
                    };
                    ds.Add(phieu);
                }
                reader.Close();
            }
            return ds;
        }

        public bool Them(PhieuMuonTraDTO phieu)
        {
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string query = @"INSERT INTO PhieuMuonTra (MaPhieu, MaDocGia, MaSach, SoLuong, NgayMuon, NgayTra, TrangThai, TinhTrang)
                                VALUES (@MaPhieu, @MaDocGia, @MaSach, @SoLuong, @NgayMuon, @NgayTra, @TrangThai, '1')";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieu", phieu.MaPhieu);
                cmd.Parameters.AddWithValue("@MaDocGia", phieu.MaDocGia);
                cmd.Parameters.AddWithValue("@MaSach", phieu.MaSach);
                cmd.Parameters.AddWithValue("@SoLuong", phieu.SoLuong);
                cmd.Parameters.AddWithValue("@NgayMuon", phieu.NgayMuon);
                cmd.Parameters.AddWithValue("@NgayTra", phieu.NgayTra);
                cmd.Parameters.AddWithValue("@TrangThai", phieu.TrangThai);
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }

        public bool CapNhat(PhieuMuonTraDTO phieu)
        {
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string query = @"UPDATE PhieuMuonTra SET MaDocGia = @MaDocGia, MaSach = @MaSach, SoLuong = @SoLuong,
                                NgayMuon = @NgayMuon, NgayTra = @NgayTra, TrangThai = @TrangThai
                                WHERE MaPhieu = @MaPhieu";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieu", phieu.MaPhieu);
                cmd.Parameters.AddWithValue("@MaDocGia", phieu.MaDocGia);
                cmd.Parameters.AddWithValue("@MaSach", phieu.MaSach);
                cmd.Parameters.AddWithValue("@SoLuong", phieu.SoLuong);
                cmd.Parameters.AddWithValue("@NgayMuon", phieu.NgayMuon);
                cmd.Parameters.AddWithValue("@NgayTra", phieu.NgayTra);
                cmd.Parameters.AddWithValue("@TrangThai", phieu.TrangThai);
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }

        public bool Xoa(string maPhieu)
        {
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string query = "UPDATE PhieuMuonTra SET TinhTrang = '0' WHERE MaPhieu = @MaPhieu";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }

        public bool KiemTraMaPhieuTonTai(string maPhieu)
        {
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string query = "SELECT COUNT(*) FROM PhieuMuonTra WHERE MaPhieu = @MaPhieu";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

    }

}
