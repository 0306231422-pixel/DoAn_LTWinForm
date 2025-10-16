using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_DAO
{
    public class SachDAO
    {
        List<SachDTO> dsSach = new List<SachDTO>();
        public List<SachDTO> LayTatCaSach()
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string selectQuery = "SELECT * " +
                "FROM Sach s , TacGia tg , NhaXuatBan nxb ,TheLoai tl " +
                "WHERE s.MaTacGia=tg.MaTacGia AND s.MaNhaXB=nxb.MaNhaXB AND s.MaTheLoai=tl.MaTheLoai";
            conn.Open();
            SqlDataReader dr = Dataprovider.TruyVan(selectQuery, conn);

            while (dr.Read())
            {
                SachDTO sach = new SachDTO();
                sach.MaSach = dr["MaSach"].ToString();
                sach.TenSach = dr["TenSach"].ToString();
                sach.MaTacGia = dr["TenTacGia"].ToString();
                sach.MaTheLoai = dr["TenTheLoai"].ToString();
                sach.MaNhaXB = dr["TenNhaXB"].ToString();
                sach.TinhTrang = dr["TinhTrang"].ToString();

                dsSach.Add(sach);
            }

            dr.Close();
            conn.Close();

            return dsSach;
        }
        public List<SachDTO> TimKiemSach(string kieuTim, string tuKhoa)
        {
            List<SachDTO> ds = new List<SachDTO>();
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string column;
            switch (kieuTim)
            {
                case "MaSach":
                    column = "s.MaSach";
                    break;
                case "MaTacGia":
                    column = "tg.TenTacGia";
                    break;
                case "MaTheLoai":
                    column = "tl.TenTheLoai";
                    break;
                case "MaNhaXB":
                    column = "nxb.TenNhaXB";
                    break;
                default:
                    throw new ArgumentException("Kiểu tìm không hợp lệ.");
            }

            string sql = $@"SELECT s.MaSach, s.TenSach, tg.TenTacGia, tl.TenTheLoai, nxb.TenNhaXB, s.TinhTrang
                            FROM Sach s
                            JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                            JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai
                            JOIN NhaXuatBan nxb ON s.MaNhaXB = nxb.MaNhaXB
                            WHERE {column} LIKE @tuKhoa
                              AND s.TinhTrang = '1'
                              AND tg.TinhTrang = '1'
                              AND tl.TinhTrang = '1'
                              AND nxb.TinhTrang = '1'";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                SachDTO sach = new SachDTO
                {
                    MaSach = reader["MaSach"].ToString(),
                    TenSach = reader["TenSach"].ToString(),
                    MaTacGia = reader["TenTacGia"].ToString(),
                    MaTheLoai = reader["TenTheLoai"].ToString(),
                    MaNhaXB = reader["TenNhaXB"].ToString(),
                    TinhTrang = reader["TinhTrang"].ToString()
                };
                ds.Add(sach);
            }
            reader.Close();
            conn.Close();
            return ds;
        }
        public List<SachDTO> LayDSSach()
        {
            List<SachDTO> ds = new List<SachDTO>();
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "SELECT * " +
                "FROM Sach s , TacGia tg , NhaXuatBan nxb ,TheLoai tl " +
                "WHERE s.MaTacGia=tg.MaTacGia AND s.MaNhaXB=nxb.MaNhaXB " +
                "AND s.MaTheLoai=tl.MaTheLoai And nxb.TinhTrang='1' " +
                "And s.TinhTrang='1' And tg.TinhTrang='1' And tl.TinhTrang='1'";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                SachDTO sach = new SachDTO
                {
                    MaSach = dr["MaSach"].ToString(),
                    TenSach = dr["TenSach"].ToString(),
                    MaTacGia = dr["TenTacGia"].ToString(),
                    MaTheLoai = dr["TenTheLoai"].ToString(),
                    MaNhaXB = dr["TenNhaXB"].ToString(),
                    TinhTrang = dr["TinhTrang"].ToString()
                };
                ds.Add(sach);
            }
            dr.Close();
            conn.Close();
            return ds;
        }

        public bool Them(SachDTO sach)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "INSERT INTO Sach (MaSach, TenSach, MaTacGia, MaTheLoai, MaNhaXB, TinhTrang) VALUES (@MaSach, @TenSach, @MaTacGia, @MaTheLoai, @MaNhaXB, '1')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaSach", sach.MaSach);
            cmd.Parameters.AddWithValue("@TenSach", sach.TenSach);
            cmd.Parameters.AddWithValue("@MaTacGia", sach.MaTacGia);
            cmd.Parameters.AddWithValue("@MaTheLoai", sach.MaTheLoai);
            cmd.Parameters.AddWithValue("@MaNhaXB", sach.MaNhaXB);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool CapNhat(SachDTO sach)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "UPDATE Sach SET TenSach = @TenSach, MaTacGia = @MaTacGia, MaTheLoai = @MaTheLoai, MaNhaXB = @MaNhaXB WHERE MaSach = @MaSach";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaSach", sach.MaSach);
            cmd.Parameters.AddWithValue("@TenSach", sach.TenSach);
            cmd.Parameters.AddWithValue("@MaTacGia", sach.MaTacGia);
            cmd.Parameters.AddWithValue("@MaTheLoai", sach.MaTheLoai);
            cmd.Parameters.AddWithValue("@MaNhaXB", sach.MaNhaXB);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool Xoa(string maSach)
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string query = "UPDATE Sach SET TinhTrang = '0' WHERE MaSach = @MaSach";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaSach", maSach);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }
        public List<SachDTO> LayDanhSachSachChoPhieu()
        {
            List<SachDTO> ds = new List<SachDTO>();
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string query = @"SELECT s.MaSach, s.TenSach, s.TinhTrang
                                FROM Sach s
                                JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                                JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai
                                JOIN NhaXuatBan nxb ON s.MaNhaXB = nxb.MaNhaXB
                                WHERE s.TinhTrang = '1' AND tg.TinhTrang = '1'
                                      AND tl.TinhTrang = '1' AND nxb.TinhTrang = '1'";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    SachDTO sach = new SachDTO
                    {
                        MaSach = dr["MaSach"].ToString(),
                        TenSach = dr["TenSach"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString()
                    };
                    ds.Add(sach);
                }
                dr.Close();
            }
            return ds;
        }

        public List<SachDTO> TimKiemSachChoPhieu(string tuKhoa)
        {
            List<SachDTO> ds = new List<SachDTO>();
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string query = @"SELECT s.MaSach, s.TenSach, s.TinhTrang
                                FROM Sach s
                                JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                                JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai
                                JOIN NhaXuatBan nxb ON s.MaNhaXB = nxb.MaNhaXB
                                WHERE (s.MaSach LIKE @tuKhoa OR s.TenSach LIKE @tuKhoa)
                                      AND s.TinhTrang = '1' AND tg.TinhTrang = '1'
                                      AND tl.TinhTrang = '1' AND nxb.TinhTrang = '1'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    SachDTO sach = new SachDTO
                    {
                        MaSach = dr["MaSach"].ToString(),
                        TenSach = dr["TenSach"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString()
                    };
                    ds.Add(sach);
                }
                dr.Close();
            }
            return ds;
        }
       
    }
}
