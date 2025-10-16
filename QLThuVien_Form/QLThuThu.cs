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
    public partial class frm_QLThuThu : Form
    {
        ThuThuBUS bus = new ThuThuBUS();
        bool isAdding = false;
        public frm_QLThuThu()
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
        private void frm_QLThuThu_Load(object sender, EventArgs e)
        {
            dgv_dsThuThu.AutoGenerateColumns = false;
            LayDSThuThu();
        }
        private void LoadDSThuThu()
        {
            dgv_dsThuThu.DataSource = bus.LayDSThuThu();
        }
        private void EnableInputs(bool enable)
        {
            txt_MaThuThu.Enabled = enable;
            txt_HoTen.Enabled = enable;
            txt_SDT.Enabled = enable;
            txt_Email.Enabled = enable;
            txt_DiaChi.Enabled = enable;
            txt_MatKhau.Enabled = enable;
            cb_GioiTinh.Enabled = enable;
            cb_ChucVu.Enabled = enable;
            cb_TrangThai.Enabled = enable;
            dtp_NgaySinh.Enabled = enable;
        }
        private void ClearInputs()
        {
            txt_MaThuThu.Clear();
            txt_HoTen.Clear();
            txt_SDT.Clear();
            txt_Email.Clear();
            txt_DiaChi.Clear();
            txt_MatKhau.Clear();
            cb_GioiTinh.SelectedIndex = -1;
            cb_ChucVu.SelectedIndex = -1;
            cb_TrangThai.SelectedIndex = -1;
            dtp_NgaySinh.Value = DateTime.Now;
        }
        List<ThuThuDTO> dsTT = new List<ThuThuDTO>();
        ThuThuBUS ttBUS = new ThuThuBUS();
        private void LayDSThuThu()
        {
            dsTT =  ttBUS.LayDSThuThu();
            dgv_dsThuThu.DataSource = dsTT;
        }
        private void dgv_dsThuThu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            if (index >= 0)
            {
                txt_MaThuThu.Text = dgv_dsThuThu.Rows[index].Cells["MaThuThu"].Value.ToString();
                txt_HoTen.Text = dgv_dsThuThu.Rows[index].Cells["HoTen"].Value.ToString();
                dtp_NgaySinh.Value = DateTime.Parse(dgv_dsThuThu.Rows[index].Cells["NgaySinh"].Value.ToString());
                cb_GioiTinh.Text = dgv_dsThuThu.Rows[index].Cells["GioiTinh"].Value.ToString();
                txt_SDT.Text = dgv_dsThuThu.Rows[index].Cells["SDT"].Value.ToString();
                txt_Email.Text = dgv_dsThuThu.Rows[index].Cells["Email"].Value.ToString();
                txt_DiaChi.Text = dgv_dsThuThu.Rows[index].Cells["DiaChi"].Value.ToString();
                cb_ChucVu.Text = dgv_dsThuThu.Rows[index].Cells["ChucVu"].Value.ToString();
                cb_TrangThai.Text = dgv_dsThuThu.Rows[index].Cells["TrangThai"].Value.ToString();
            }
        }
        private void btn_Them_Click(object sender, EventArgs e)
        {
            ClearInputs();
            EnableInputs(true);
            txt_MaThuThu.Enabled = true;
            isAdding = true;
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            EnableInputs(true);
            txt_MaThuThu.Enabled = false;
            isAdding = false;
        }

        private void btn_GhiLai_Click(object sender, EventArgs e)
        {
            ThuThuDTO tt = new ThuThuDTO
            {
                MaThuThu = txt_MaThuThu.Text,
                HoTen = txt_HoTen.Text,
                GioiTinh = cb_GioiTinh.Text,
                NgaySinh = dtp_NgaySinh.Value,
                SDT = txt_SDT.Text,
                Email = txt_Email.Text,
                DiaChi = txt_DiaChi.Text,
                MatKhau = txt_MatKhau.Text,
                ChucVu = cb_ChucVu.Text,
                TrangThai = cb_TrangThai.Text
            };

            if (isAdding)
            {
                bus.ThemThuThu(tt);
            }
            else
            {
                bus.CapNhatThuThu(tt);
            }

            LoadDSThuThu();
            EnableInputs(false);
            isAdding = false;
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bus.XoaThuThu(txt_MaThuThu.Text);
                LoadDSThuThu();
                ClearInputs();
            }
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            string ma = txt_Tim.Text.Trim();
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Hãy nhập nội dung cần tìm");
                return;
            }

            dgv_dsThuThu.DataSource = bus.TimKiemThuThu(ma);
        }
    }
}