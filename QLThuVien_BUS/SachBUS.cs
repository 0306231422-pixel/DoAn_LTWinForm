using QLThuVien_DAO;
using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_BUS
{
    public class SachBUS
    {
        SachDAO sachDAO = new SachDAO();
        public List<SachDTO> LayDSSach()
        {
            return sachDAO.LayTatCaSach();
        }
        public List<SachDTO> TimKiemSach(string kieuTim, string tuKhoa)
        {
            return dao.TimKiemSach(kieuTim, tuKhoa);
        }

        SachDAO dao = new SachDAO();
        public List<SachDTO> LayDSSach1()
        {
            return dao.LayDSSach();
        }
        public bool Them(SachDTO sach)
        {
            return dao.Them(sach);
        }
        public bool CapNhat(SachDTO sach)
        {
            return dao.CapNhat(sach);
        }
        public bool Xoa(string maSach)
        {
            return dao.Xoa(maSach);
        }

        public List<SachDTO> LayDanhSachSachChoPhieu()
        {
            return dao.LayDanhSachSachChoPhieu();
        }

        public List<SachDTO> TimKiemSachChoPhieu(string tuKhoa)
        {
            return dao.TimKiemSachChoPhieu(tuKhoa);
        }
       
    }
}
