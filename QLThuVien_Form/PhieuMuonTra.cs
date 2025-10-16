using QLThuVien_BUS;
using QLThuVien_DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLThuVien_Form
{

    public partial class frm_QLPhieu : Form
    {
        public delegate void DataChangedEventHandler();
        public event DataChangedEventHandler OnDataChanged;

        private PhieuMuonTraBUS bus = new PhieuMuonTraBUS();
        private bool isThem = false;
        private bool isGiaHan = false;
        public frm_QLPhieu()
        {
            InitializeComponent();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát chức năng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (this.Parent != null)
                {
                    this.Parent.Controls.Remove(this);
                }
            }
        }
        private void frm_QLPhieu_Load(object sender, EventArgs e)
        {
            dgv_dsPhieuMuonTra.AutoGenerateColumns = false;
            LoadDS();
            txt_MaPhieu.Enabled = false;
            cb_MaDocGia.Enabled = false;
            cb_TenSach.Enabled = false;
            dtp_NgayMuon.Enabled = false;
            dtp_NgayTra.Enabled = false;
            numUD_SoLuong.Enabled = false;
            dtp_NgayMuon.Value = DateTime.Now;
            dtp_NgayTra.Value = DateTime.Now.AddDays(3);
            numUD_SoLuong.Value = 1;
            LoadComboBox();
        }
        private void LoadDS()
        {
            dgv_dsPhieuMuonTra.DataSource = bus.LayDSPhieuMuonTra();
            dgv_dsPhieuMuonTra.ClearSelection();
        }

        private void LoadComboBox()
        {
            cb_MaDocGia.DataSource = new DocGiaBUS().LayDSDocGia();
            cb_MaDocGia.DisplayMember = "MaDocGia";
            cb_MaDocGia.ValueMember = "MaDocGia";
            cb_MaDocGia.SelectedItem = null;

            cb_TenSach.DataSource = new SachBUS().LayDanhSachSachChoPhieu();
            cb_TenSach.DisplayMember = "TenSach";
            cb_TenSach.ValueMember = "MaSach";
            cb_TenSach.SelectedItem = null;
        }
        List<PhieuMuonTraDTO> dsPhieuMuonTra = new List<PhieuMuonTraDTO>();
        PhieuMuonTraBUS phieuMuonTraBUS = new PhieuMuonTraBUS();
        private void LayDSPhieuMuonTra()
        {
            dsPhieuMuonTra = phieuMuonTraBUS.LayDSPhieuMuonTra();
            dgv_dsPhieuMuonTra.DataSource = dsPhieuMuonTra;
        }

        private void btn_Muon_Click(object sender, EventArgs e)
        {
            isThem = true;
            isGiaHan = false;
            txt_MaPhieu.Enabled = true;
            cb_MaDocGia.Enabled = true;
            cb_TenSach.Enabled = true;
            dtp_NgayMuon.Enabled = true;
            dtp_NgayTra.Enabled = true;
            numUD_SoLuong.Enabled = true;
            txt_MaPhieu.Text = "";
            cb_MaDocGia.SelectedItem = null;
            cb_TenSach.SelectedItem = null;
            dtp_NgayMuon.Value = DateTime.Now;
            dtp_NgayTra.Value = DateTime.Now.AddDays(3);
            numUD_SoLuong.Value = 1;
        }

        private void btn_GiaHan_Click(object sender, EventArgs e)
        {
            if (dgv_dsPhieuMuonTra.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu để gia hạn!");
                return;
            }

            isThem = false;
            isGiaHan = true;
            txt_MaPhieu.Enabled = false;
            cb_MaDocGia.Enabled = false;
            cb_TenSach.Enabled = false;
            dtp_NgayMuon.Enabled = true;
            dtp_NgayTra.Enabled = true;
            numUD_SoLuong.Enabled = false;

            txt_MaPhieu.Text = dgv_dsPhieuMuonTra.CurrentRow.Cells["MaPhieu"].Value?.ToString() ?? "";
            string maDocGia = dgv_dsPhieuMuonTra.CurrentRow.Cells["MaDocGia"].Value?.ToString();
            string maSach = dgv_dsPhieuMuonTra.CurrentRow.Cells["MaSach"].Value?.ToString();
            if (!string.IsNullOrEmpty(maDocGia)) cb_MaDocGia.SelectedValue = maDocGia;
            if (!string.IsNullOrEmpty(maSach)) cb_TenSach.SelectedValue = maSach;
            dtp_NgayMuon.Value = DateTime.Parse(dgv_dsPhieuMuonTra.CurrentRow.Cells["NgayMuon"].Value?.ToString());
            dtp_NgayTra.Value = DateTime.Parse(dgv_dsPhieuMuonTra.CurrentRow.Cells["NgayTra"].Value?.ToString());
            numUD_SoLuong.Value = int.Parse(dgv_dsPhieuMuonTra.CurrentRow.Cells["SoLuong"].Value?.ToString() ?? "1");
        }

        private void btn_GhiLai_Click(object sender, EventArgs e)
        {
            if (isThem)
            {
                if (string.IsNullOrWhiteSpace(txt_MaPhieu.Text))
                {
                    MessageBox.Show("Vui lòng nhập Mã phiếu!");
                    return;
                }
                if (bus.KiemTraMaPhieuTonTai(txt_MaPhieu.Text))
                {
                    MessageBox.Show("Mã phiếu đã tồn tại!");
                    return;
                }
                if (cb_MaDocGia.SelectedValue == null || cb_TenSach.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn Độc giả và Sách!");
                    return;
                }
                if (numUD_SoLuong.Value <= 0)
                {
                    MessageBox.Show("Số lượng phải lớn hơn 0!");
                    return;
                }
            }
            else if (!isGiaHan && dgv_dsPhieuMuonTra.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu để cập nhật!");
                return;
            }

            PhieuMuonTraDTO phieu = new PhieuMuonTraDTO
            {
                MaPhieu = txt_MaPhieu.Text.Trim(),
                MaDocGia = cb_MaDocGia.SelectedValue?.ToString(),
                MaSach = cb_TenSach.SelectedValue?.ToString(),
                SoLuong = (int)numUD_SoLuong.Value,
                NgayMuon = dtp_NgayMuon.Value,
                NgayTra = dtp_NgayTra.Value,
                TrangThai = dtp_NgayTra.Value.Date < DateTime.Now.Date ? "Quá Hạn" : "Đang Mượn",
                TinhTrang = "1"
            };

            try
            {
                bool kq = isThem ? bus.Them(phieu) : bus.CapNhat(phieu);
                if (kq)
                {
                    MessageBox.Show(isThem ? "Thêm phiếu thành công!" : "Cập nhật phiếu thành công!");
                    LoadDS();
                    txt_MaPhieu.Enabled = false;
                    cb_MaDocGia.Enabled = false;
                    cb_TenSach.Enabled = false;
                    dtp_NgayMuon.Enabled = false;
                    dtp_NgayTra.Enabled = false;
                    numUD_SoLuong.Enabled = false;
                    OnDataChanged?.Invoke();
                }
                else
                {
                    MessageBox.Show("Thao tác thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        private void btn_Tra_Click(object sender, EventArgs e)
        {
            if (dgv_dsPhieuMuonTra.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu để trả!");
                return;
            }

            string maPhieu = dgv_dsPhieuMuonTra.CurrentRow.Cells["MaPhieu"].Value.ToString();
            DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn trả sách này?", "Xác nhận trả sách", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    if (bus.Xoa(maPhieu))
                    {
                        MessageBox.Show("Trả sách thành công!");
                        LoadDS();
                        OnDataChanged?.Invoke();
                    }
                    else
                    {
                        MessageBox.Show("Trả sách thất bại!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}");
                }
            }
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Tim.Text))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                return;
            }

            string kieuTim = rad_MaDocGia.Checked ? "MaDocGia" : "MaSach";
            try
            {
                var ds = bus.TimKiemPhieu(kieuTim, txt_Tim.Text.Trim());
                dgv_dsPhieuMuonTra.DataSource = ds;
                if (ds.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy phiếu nào!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }
    }
}
