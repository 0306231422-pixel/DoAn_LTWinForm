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
    public partial class frm_QLSach_theloai : Form
    {
        bool isThem = false;
        TheLoaiBUS bus = new TheLoaiBUS();
        
        public frm_QLSach_theloai()
        {
            InitializeComponent();
        }
        void LoadDS()
        {
            dgv_dsTheLoai.DataSource = bus.LayDSTheloai();
            dgv_dsTheLoai.ClearSelection();
        }
        private void frm_QLSach_theloai_Load(object sender, EventArgs e)
        {
            dgv_dsTheLoai.AutoGenerateColumns = false;
            LayDSTheLoai();
            txt_MaTheLoai.Enabled = txt_TenTheLoai.Enabled = txt_GhiChu.Enabled = false;
            LoadDS();
        }
        List<TheLoaiDTO> dsTheLoai = new List<TheLoaiDTO>();
        TheLoaiBUS tlBUS = new TheLoaiBUS();
        private void LayDSTheLoai()
        {
            dsTheLoai = tlBUS.LayDSTheLoai();
            dgv_dsTheLoai.DataSource = dsTheLoai;
        }
        private void btn_close_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát chức năng không?", "Xác nhận thoát",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isThem = true;
            txt_MaTheLoai.Enabled = true;
            txt_TenTheLoai.Enabled = true;
            txt_GhiChu.Enabled = true;
            txt_MaTheLoai.Text = txt_TenTheLoai.Text = txt_GhiChu.Text = "";
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (dgv_dsTheLoai.CurrentRow != null)
            {
                isThem = false;
                txt_MaTheLoai.Enabled = false;
                txt_TenTheLoai.Enabled = true;
                txt_GhiChu.Enabled = true;

                txt_MaTheLoai.Text = dgv_dsTheLoai.CurrentRow.Cells["MaTheLoai"].Value.ToString();
                txt_TenTheLoai.Text = dgv_dsTheLoai.CurrentRow.Cells["TenTheLoai"].Value.ToString();
                txt_GhiChu.Text = dgv_dsTheLoai.CurrentRow.Cells["GhiChu"].Value.ToString();
            }
        }

        private void btn_GhiLai_Click(object sender, EventArgs e)
        {
            TheLoaiDTO tl = new TheLoaiDTO
            {
                MaTheLoai = txt_MaTheLoai.Text.Trim(),
                TenTheLoai = txt_TenTheLoai.Text.Trim(),
                GhiChu = txt_GhiChu.Text.Trim()
            };

            bool kq;
            if (isThem)
                kq = bus.ThemTheLoai(tl);
            else
                kq = bus.CapNhatTheLoai(tl);

            if (kq)
            {
                MessageBox.Show("Lưu thành công!");
                LoadDS();
                txt_MaTheLoai.Enabled = txt_TenTheLoai.Enabled = txt_GhiChu.Enabled = false;
            }
            else
                MessageBox.Show("Thao tác thất bại!");
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgv_dsTheLoai.CurrentRow != null)
            {
                string ma = dgv_dsTheLoai.CurrentRow.Cells["MaTheLoai"].Value.ToString();
                DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn xóa thể loại này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    if (bus.XoaTheLoai(ma))
                    {
                        MessageBox.Show("Xóa thành công!");
                        LoadDS();
                    }
                    else
                        MessageBox.Show("Xóa thất bại!");
                }
            }
        }
    }
}
