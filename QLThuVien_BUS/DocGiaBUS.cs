using QLThuVien_DAO;
using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_BUS
{
    public class DocGiaBUS
    {
        private DocGiaDAO docGiaDAO = new DocGiaDAO();

        public List<DocGiaDTO> LayDSDocGia()
        {
            return docGiaDAO.LayTatCaDocGia();
        }

        public bool Them(DocGiaDTO dg)
        {
            return docGiaDAO.ThemDocGia(dg);
        }

        public bool CapNhat(DocGiaDTO dg)
        {
            return docGiaDAO.CapNhatDocGia(dg);
        }

        public bool Xoa(string maDG)
        {
            return docGiaDAO.XoaDocGia(maDG);
        }

        public List<DocGiaDTO> TimKiem(string maDG)
        {
            return docGiaDAO.TimKiemDocGia(maDG);
        }
        public List<DocGiaDTO> ThongKeDocGiaTheoGioiTinh(string gioiTinh)
        {
            return docGiaDAO.ThongKeDocGiaTheoGioiTinh(gioiTinh);
        }
    }
}
