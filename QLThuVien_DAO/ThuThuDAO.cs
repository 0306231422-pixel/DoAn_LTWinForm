using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_DAO
{
    public class ThuThuDAO
    {
        List<ThuThuDTO> dsThuThu = new List<ThuThuDTO>();

        public List<ThuThuDTO> LayTatCaThuThu()
        {
            SqlConnection conn = Dataprovider.TaoKetNoi();
            string selectThuThu = "SELECT * FROM ThuThu WHERE TinhTrang='1' ";
            conn.Open();

            SqlDataReader dr = Dataprovider.TruyVan(selectThuThu, conn);

            while (dr.Read())
            {
                ThuThuDTO thuThu = new ThuThuDTO();
                thuThu.MaThuThu = dr["MaThuThu"].ToString();
                thuThu.HoTen = dr["HoTen"].ToString();
                thuThu.GioiTinh = dr["GioiTinh"].ToString();
                thuThu.NgaySinh = DateTime.Parse(dr["NgaySinh"].ToString());
                thuThu.SDT = dr["SDT"].ToString();
                thuThu.Email = dr["Email"].ToString();
                thuThu.DiaChi = dr["DiaChi"].ToString();
                thuThu.MatKhau = dr["MatKhau"].ToString();
                thuThu.ChucVu = dr["ChucVu"].ToString();
                thuThu.TrangThai = dr["TrangThai"].ToString();
                thuThu.TinhTrang = dr["TinhTrang"].ToString();

                dsThuThu.Add(thuThu);
            }

            dr.Close();
            conn.Close();

            return dsThuThu;
        }
        public ThuThuDTO KiemTraDangNhap_TheoMaVaMatKhau(string maThuThu, string matKhau)
        {
            ThuThuDTO thuThu = null;
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string sql = @"SELECT * FROM ThuThu 
                            WHERE MaThuThu = @ma AND MatKhau = @mk 
                            AND TrangThai = N'Hoạt Động' AND TinhTrang = '1'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", maThuThu);
                cmd.Parameters.AddWithValue("@mk", matKhau);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    thuThu = new ThuThuDTO
                    {
                        MaThuThu = dr["MaThuThu"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        GioiTinh = dr["GioiTinh"].ToString(),
                        NgaySinh = DateTime.Parse(dr["NgaySinh"].ToString()),
                        SDT = dr["SDT"].ToString(),
                        Email = dr["Email"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        MatKhau = dr["MatKhau"].ToString(),
                        ChucVu = dr["ChucVu"].ToString(),
                        TrangThai = dr["TrangThai"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString()
                    };
                }
                dr.Close();
            }
            return thuThu;
        }
        public bool ThemThuThu(ThuThuDTO tt)
        {
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string sql = @"INSERT INTO ThuThu (MaThuThu, HoTen, GioiTinh, NgaySinh, SDT, Email, DiaChi, MatKhau, ChucVu, TrangThai, TinhTrang)
                       VALUES (@ma, @ten, @gt, @ngaysinh, @sdt, @email, @diachi, @matkhau, @chucvu, @trangthai, '1')";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", tt.MaThuThu);
                cmd.Parameters.AddWithValue("@ten", tt.HoTen);
                cmd.Parameters.AddWithValue("@gt", tt.GioiTinh);
                cmd.Parameters.AddWithValue("@ngaysinh", tt.NgaySinh);
                cmd.Parameters.AddWithValue("@sdt", tt.SDT);
                cmd.Parameters.AddWithValue("@email", tt.Email);
                cmd.Parameters.AddWithValue("@diachi", tt.DiaChi);
                cmd.Parameters.AddWithValue("@matkhau", tt.MatKhau);
                cmd.Parameters.AddWithValue("@chucvu", tt.ChucVu);
                cmd.Parameters.AddWithValue("@trangthai", tt.TrangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatThuThu(ThuThuDTO tt)
        {
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string sql = @"UPDATE ThuThu SET HoTen=@ten, GioiTinh=@gt, NgaySinh=@ngaysinh, SDT=@sdt, Email=@email,
                       DiaChi=@diachi, MatKhau=@matkhau, ChucVu=@chucvu, TrangThai=@trangthai
                       WHERE MaThuThu=@ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", tt.MaThuThu);
                cmd.Parameters.AddWithValue("@ten", tt.HoTen);
                cmd.Parameters.AddWithValue("@gt", tt.GioiTinh);
                cmd.Parameters.AddWithValue("@ngaysinh", tt.NgaySinh);
                cmd.Parameters.AddWithValue("@sdt", tt.SDT);
                cmd.Parameters.AddWithValue("@email", tt.Email);
                cmd.Parameters.AddWithValue("@diachi", tt.DiaChi);
                cmd.Parameters.AddWithValue("@matkhau", tt.MatKhau);
                cmd.Parameters.AddWithValue("@chucvu", tt.ChucVu);
                cmd.Parameters.AddWithValue("@trangthai", tt.TrangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaThuThu(string maThuThu)
        {
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string sql = "UPDATE ThuThu SET TinhTrang='0' WHERE MaThuThu=@ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", maThuThu);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<ThuThuDTO> TimKiemThuThu(string ma)
        {
            List<ThuThuDTO> ds = new List<ThuThuDTO>();
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string sql = "SELECT * FROM ThuThu WHERE MaThuThu LIKE @ma AND TinhTrang='1'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", "%" + ma + "%");
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ds.Add(new ThuThuDTO
                    {
                        MaThuThu = dr["MaThuThu"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        GioiTinh = dr["GioiTinh"].ToString(),
                        NgaySinh = DateTime.Parse(dr["NgaySinh"].ToString()),
                        SDT = dr["SDT"].ToString(),
                        Email = dr["Email"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        MatKhau = dr["MatKhau"].ToString(),
                        ChucVu = dr["ChucVu"].ToString(),
                        TrangThai = dr["TrangThai"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString()
                    });
                }
            }
            return ds;
        }
        public List<ThuThuDTO> ThongKeThuThu(string tieuChi, string giaTri)
        {
            List<ThuThuDTO> ds = new List<ThuThuDTO>();
            using (SqlConnection conn = Dataprovider.TaoKetNoi())
            {
                string query = "SELECT * FROM ThuThu WHERE TinhTrang = '1'";
                if (!string.IsNullOrEmpty(tieuChi))
                {
                    query += tieuChi == "ChucVu" ? " AND ChucVu = @GiaTri" : " AND TrangThai = @GiaTri";
                }
                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(tieuChi))
                {
                    cmd.Parameters.AddWithValue("@GiaTri", giaTri);
                }
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ds.Add(new ThuThuDTO
                    {
                        MaThuThu = dr["MaThuThu"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        GioiTinh = dr["GioiTinh"].ToString(),
                        NgaySinh = DateTime.Parse(dr["NgaySinh"].ToString()),
                        SDT = dr["SDT"].ToString(),
                        Email = dr["Email"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        MatKhau = dr["MatKhau"].ToString(),
                        ChucVu = dr["ChucVu"].ToString(),
                        TrangThai = dr["TrangThai"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString()
                    });
                }
                dr.Close();
            }
            return ds;
        }
    }

}
