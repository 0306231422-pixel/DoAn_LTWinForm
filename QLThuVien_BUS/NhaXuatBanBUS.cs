using QLThuVien_DAO;
using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_BUS
{
    public class NhaXuatBanBUS
    {
        public List<NhaXuatBanDTO> LayDSNhaXuatBan()
        {
            NhaXuatBanDAO nxbDAO = new NhaXuatBanDAO();
            return nxbDAO.LayTatCaNhaXuatBan();
        }
        NhaXuatBanDAO dao = new NhaXuatBanDAO();

        public List<NhaXuatBanDTO> LayDSNhaXuatBan1()
        {
            return dao.LayDSNhaXuatBan();
        }

        public bool Them(NhaXuatBanDTO nxb)
        {
            return dao.Them(nxb);
        }

        public bool CapNhat(NhaXuatBanDTO nxb)
        {
            return dao.CapNhat(nxb);
        }

        public bool Xoa(string ma)
        {
            return dao.Xoa(ma);
        }
    }
}
