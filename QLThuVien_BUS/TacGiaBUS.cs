using QLThuVien_DAO;
using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_BUS
{
    public class TacGiaBUS
    {
        public List<TacGiaDTO> LayDSTacGia()
        {
            TacGiaDAO tgDAO = new TacGiaDAO();
            return tgDAO.LayTatCaTacGia();
        }
        TacGiaDAO dao = new TacGiaDAO();
        public List<TacGiaDTO> LayDSTacGia1()
        {
            return dao.LayDSTacGia();
        }

        public bool ThemTacGia(TacGiaDTO tg)
        {
            return dao.ThemTacGia(tg);
        }

        public bool CapNhatTacGia(TacGiaDTO tg)
        {
            return dao.CapNhatTacGia(tg);
        }

        public bool XoaTacGia(string ma)
        {
            return dao.XoaTacGia(ma);
        }

    }
}
