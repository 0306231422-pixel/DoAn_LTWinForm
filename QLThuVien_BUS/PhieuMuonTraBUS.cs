using QLThuVien_DAO;
using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_BUS
{
    public class PhieuMuonTraBUS
    {

        private PhieuMuonTraDAO dao = new PhieuMuonTraDAO();

        public List<PhieuMuonTraDTO> LayDSPhieuMuonTra()
        {
            return dao.LayTatCaPhieuMuonTra();
        }

        public List<PhieuMuonTraDTO> TimKiemPhieu(string kieuTim, string tuKhoa)
        {
            return dao.TimKiemPhieu(kieuTim, tuKhoa);
        }

        public bool Them(PhieuMuonTraDTO phieu)
        {
            return dao.Them(phieu);
        }

        public bool CapNhat(PhieuMuonTraDTO phieu)
        {
            return dao.CapNhat(phieu);
        }

        public bool Xoa(string maPhieu)
        {
            return dao.Xoa(maPhieu);
        }

        public bool KiemTraMaPhieuTonTai(string maPhieu)
        {
            return dao.KiemTraMaPhieuTonTai(maPhieu);
        }
    }

}
