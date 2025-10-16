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
    public partial class frm_QLDocGia : Form
    {
        bool themMoi = false;
        DocGiaBUS dgBUS = new DocGiaBUS();
        public frm_QLDocGia()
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
        private void frm_QLDocGia_Load(object sender, EventArgs e)
        {
            dgv_dsDocGia.AutoGenerateColumns = false;
            HienThiDSDocGia();
            KhoaControl();
        }
        private void HienThiDSDocGia()
        {
            dgv_dsDocGia.DataSource = null;
            dgv_dsDocGia.DataSource = dgBUS.LayDSDocGia();
        }

        private void KhoaControl()
        {
            txt_MaDocGia.Enabled = false;
            txt_HoTen.Enabled = false;
            txt_SDT.Enabled = false;
            txt_DiaChi.Enabled = false;
            cb_GioiTinh.Enabled = false;
            dtp_NgaySinh.Enabled = false;

            btn_GhiLai.Enabled = false;
        }
        private void MoControl()
        {
            txt_MaDocGia.Enabled = true;
            txt_HoTen.Enabled = true;
            txt_SDT.Enabled = true;
            txt_DiaChi.Enabled = true;
            cb_GioiTinh.Enabled = true;
            dtp_NgaySinh.Enabled = true;

            btn_GhiLai.Enabled = true;
        }
        private void ClearInput()
        {
            txt_MaDocGia.Text = "";
            txt_HoTen.Text = "";
            cb_GioiTinh.SelectedIndex = -1;
            dtp_NgaySinh.Value = DateTime.Now;
            txt_SDT.Text = "";
            txt_DiaChi.Text = "";
        }
        private void btn_Them_Click(object sender, EventArgs e)
        {
            MoControl();
            themMoi = true;
            ClearInput();
            txt_MaDocGia.Focus();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (txt_MaDocGia.Text != "")
            {
                MoControl();
                txt_MaDocGia.Enabled = false; 
                themMoi = false;
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (txt_MaDocGia.Text != "")
            {
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa độc giả này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    if (dgBUS.Xoa(txt_MaDocGia.Text))
                    {
                        MessageBox.Show("Xóa thành công!");
                        HienThiDSDocGia();
                        ClearInput();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!");
                    }
                }
            }
        }

        private void btn_GhiLai_Click(object sender, EventArgs e)
        {
            DocGiaDTO dg = new DocGiaDTO
            {
                MaDocGia = txt_MaDocGia.Text,
                HoTen = txt_HoTen.Text,
                GioiTinh = cb_GioiTinh.Text,
                NgaySinh = dtp_NgaySinh.Value,
                SDT = txt_SDT.Text,
                DiaChi = txt_DiaChi.Text,
                TinhTrang = "1"
            };

            bool kq = false;

            if (themMoi)
                kq = dgBUS.Them(dg);
            else
                kq = dgBUS.CapNhat(dg);

            if (kq)
            {
                MessageBox.Show("Lưu thành công!");
                HienThiDSDocGia();
                ClearInput();
                KhoaControl();
            }
            else
            {
                MessageBox.Show("Lưu thất bại!");
            }
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_Tim.Text.Trim();
            if (!string.IsNullOrEmpty(tuKhoa))
                dgv_dsDocGia.DataSource = dgBUS.TimKiem(tuKhoa);
            else
                HienThiDSDocGia();
        }

        private void dgv_dsDocGia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_dsDocGia.Rows[e.RowIndex];
                txt_MaDocGia.Text = row.Cells["MaDocGia"].Value.ToString();
                txt_HoTen.Text = row.Cells["HoTen"].Value.ToString();
                cb_GioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();
                dtp_NgaySinh.Value = DateTime.Parse(row.Cells["NgaySinh"].Value.ToString());
                txt_SDT.Text = row.Cells["SDT"].Value.ToString();
                txt_DiaChi.Text = row.Cells["DiaChi"].Value.ToString();
            }
        }
    }
}
