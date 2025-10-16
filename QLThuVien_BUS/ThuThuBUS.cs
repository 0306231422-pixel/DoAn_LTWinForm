using QLThuVien_DAO;
using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_BUS
{
    public class ThuThuBUS
    {
        public List<ThuThuDTO> LayDSThuThu()
        {
            ThuThuDAO thuThuDao = new ThuThuDAO();
            return thuThuDao.LayTatCaThuThu();
        }
        public ThuThuDTO DangNhapThuThu(string maThuThu, string matKhau)
        {
            ThuThuDAO dao = new ThuThuDAO();
            return dao.KiemTraDangNhap_TheoMaVaMatKhau(maThuThu, matKhau);
        }
        public bool ThemThuThu(ThuThuDTO tt)
        {
            ThuThuDAO dao = new ThuThuDAO();
            return dao.ThemThuThu(tt);
        }

        public bool CapNhatThuThu(ThuThuDTO tt)
        {
            ThuThuDAO dao = new ThuThuDAO();
            return dao.CapNhatThuThu(tt);
        }

        public bool XoaThuThu(string ma)
        {
            ThuThuDAO dao = new ThuThuDAO();
            return dao.XoaThuThu(ma);
        }

        public List<ThuThuDTO> TimKiemThuThu(string ma)
        {
            ThuThuDAO dao = new ThuThuDAO();
            return dao.TimKiemThuThu(ma);
        }
        public List<ThuThuDTO> ThongKeThuThu(string tieuChi, string giaTri)
        {
            ThuThuDAO dao = new ThuThuDAO();
            return dao.ThongKeThuThu(tieuChi, giaTri);
        }
    }
}
