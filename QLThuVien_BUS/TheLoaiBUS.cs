using QLThuVien_DAO;
using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_BUS
{
    public class TheLoaiBUS
    {
        public List<TheLoaiDTO> LayDSTheLoai()
        {
            TheLoaiDAO theLoaiDao = new TheLoaiDAO();
            return theLoaiDao.LayTatCaTheLoai();
        }
        TheLoaiDAO dao = new TheLoaiDAO();
        public List<TheLoaiDTO> LayDSTheloai()
        {
            return dao.LayDSTheloai();
        }

        public bool ThemTheLoai(TheLoaiDTO tl)
        {
            return dao.ThemTheLoai(tl);
        }

        public bool CapNhatTheLoai(TheLoaiDTO tl)
        {
            return dao.CapNhatTheLoai(tl);
        }

        public bool XoaTheLoai(string ma)
        {
            return dao.XoaTheLoai(ma);
        }

    }
}
