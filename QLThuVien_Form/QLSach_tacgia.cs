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
    public partial class frm_QLSach_tacgia : Form
    {
        bool isThem = false;
        TacGiaBUS bus = new TacGiaBUS();
        public frm_QLSach_tacgia()
        {
            InitializeComponent();
        }
        private void LoadDS()
        {
            dgv_dsTacGia.DataSource = bus.LayDSTacGia1(); 
            dgv_dsTacGia.ClearSelection();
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

        private void QLSach_tacgia_Load(object sender, EventArgs e)
        {
            dgv_dsTacGia.AutoGenerateColumns = false;
            LayDSTacGia();
            txt_MaTacGia.Enabled = txt_TenTacGia.Enabled = txt_GhiChu.Enabled = false;
            LoadDS();
        }
        List<TacGiaDTO> dsTacGia = new List<TacGiaDTO>();
        TacGiaBUS tgBUS = new TacGiaBUS();

        private void LayDSTacGia()
        {
            dsTacGia = tgBUS.LayDSTacGia();
            dgv_dsTacGia.DataSource = dsTacGia;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isThem = true;
            txt_MaTacGia.Enabled = txt_TenTacGia.Enabled = txt_GhiChu.Enabled = true;
            txt_MaTacGia.Text = txt_TenTacGia.Text = txt_GhiChu.Text = "";
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (dgv_dsTacGia.CurrentRow != null)
            {
                isThem = false;
                txt_MaTacGia.Enabled = false;
                txt_TenTacGia.Enabled = txt_GhiChu.Enabled = true;

                txt_MaTacGia.Text = dgv_dsTacGia.CurrentRow.Cells["MaTacGia"].Value.ToString();
                txt_TenTacGia.Text = dgv_dsTacGia.CurrentRow.Cells["TenTacGia"].Value.ToString();
                txt_GhiChu.Text = dgv_dsTacGia.CurrentRow.Cells["GhiChu"].Value.ToString();
            }
        }

        private void btn_GhiLai_Click(object sender, EventArgs e)
        {
            TacGiaDTO tg = new TacGiaDTO
            {
                MaTacGia = txt_MaTacGia.Text.Trim(),
                TenTacGia = txt_TenTacGia.Text.Trim(),
                GhiChu = txt_GhiChu.Text.Trim()
            };

            bool kq;
            if (isThem)
                kq = bus.ThemTacGia(tg);
            else
                kq = bus.CapNhatTacGia(tg);

            if (kq)
            {
                MessageBox.Show("Lưu thành công!");
                LoadDS();
                txt_MaTacGia.Enabled = txt_TenTacGia.Enabled = txt_GhiChu.Enabled = false;
            }
            else
            {
                MessageBox.Show("Thao tác thất bại!");
            }
        }
        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgv_dsTacGia.CurrentRow != null)
            {
                string ma = dgv_dsTacGia.CurrentRow.Cells["MaTacGia"].Value.ToString();
                DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn xóa tác giả này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    if (bus.XoaTacGia(ma))
                    {
                        MessageBox.Show("Xóa thành công!");
                        LoadDS();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!");
                    }
                }
            }
        }
    }
}
