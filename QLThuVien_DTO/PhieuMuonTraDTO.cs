using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLThuVien_DTO
{
    public class PhieuMuonTraDTO
    {
        public string MaPhieu { get; set; }
        public string MaDocGia { get; set; }
        public string MaSach { get; set; }
        public int SoLuong { get; set; }
        public DateTime NgayMuon { get; set; }
        public DateTime NgayTra { get; set; }
        public string TrangThai { get; set; }
        public string TinhTrang { get; set; }
    }
}
