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
    public partial class frm_QLSach_nxb : Form
    {
        bool isThem = false;
        NhaXuatBanBUS bus = new NhaXuatBanBUS();
        public frm_QLSach_nxb()
        {
            InitializeComponent();
        }
        private void LoadDS()
        {
            dgv_dsNhaXuatBan.DataSource = bus.LayDSNhaXuatBan1();
            dgv_dsNhaXuatBan.ClearSelection();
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
        private void frm_QLSach_nxb_Load(object sender, EventArgs e)
        {
            dgv_dsNhaXuatBan.AutoGenerateColumns = false;
            LayDSNhaXuatBan();
            txt_MaNhaXB.Enabled = txt_TenNhaXB.Enabled = txt_GhiChu.Enabled = false;
            LoadDS();
        }
        private void LoadData()
        {
            dgv_dsNhaXuatBan.DataSource = nxbBUS.LayDSNhaXuatBan1();
        }
        List<NhaXuatBanDTO> dsNXB = new List<NhaXuatBanDTO>();
        NhaXuatBanBUS nxbBUS = new NhaXuatBanBUS();
        private void LayDSNhaXuatBan()
        {
            dsNXB = nxbBUS.LayDSNhaXuatBan();
            dgv_dsNhaXuatBan.DataSource = dsNXB;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isThem = true;
            txt_MaNhaXB.Enabled = txt_TenNhaXB.Enabled = txt_GhiChu.Enabled = true;
            txt_MaNhaXB.Text = txt_TenNhaXB.Text = txt_GhiChu.Text = "";
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (dgv_dsNhaXuatBan.CurrentRow != null)
            {
                isThem = false;
                txt_MaNhaXB.Enabled = false;
                txt_TenNhaXB.Enabled = txt_GhiChu.Enabled = true;

                txt_MaNhaXB.Text = dgv_dsNhaXuatBan.CurrentRow.Cells["MaNhaXB"].Value.ToString();
                txt_TenNhaXB.Text = dgv_dsNhaXuatBan.CurrentRow.Cells["TenNhaXB"].Value.ToString();
                txt_GhiChu.Text = dgv_dsNhaXuatBan.CurrentRow.Cells["GhiChu"].Value.ToString();
            }
        }

        private void btn_GhiLai_Click(object sender, EventArgs e)
        {
            NhaXuatBanDTO nxb = new NhaXuatBanDTO
            {
                MaNhaXB = txt_MaNhaXB.Text.Trim(),
                TenNhaXB = txt_TenNhaXB.Text.Trim(),
                GhiChu = txt_GhiChu.Text.Trim()
            };

            bool kq;
            if (isThem)
                kq = bus.Them(nxb);
            else
                kq = bus.CapNhat(nxb);

            if (kq)
            {
                MessageBox.Show("Lưu thành công!");
                LoadDS();
                txt_MaNhaXB.Enabled = txt_TenNhaXB.Enabled = txt_GhiChu.Enabled = false;
            }
            else
                MessageBox.Show("Thao tác thất bại!");
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgv_dsNhaXuatBan.CurrentRow != null)
            {
                string ma = dgv_dsNhaXuatBan.CurrentRow.Cells["MaNhaXB"].Value.ToString();
                DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn xóa NXB này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    if (bus.Xoa(ma))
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
