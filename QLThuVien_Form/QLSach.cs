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
    public partial class frm_QLSach : Form
    {
        public frm_QLSach()
        {
            InitializeComponent();
        }
      
        private void frm_QLSach_Load_1(object sender, EventArgs e)
        {
            dgv_dsSach.AutoGenerateColumns = false;
            LayDSSach();
        }
        List<SachDTO> dsSach = new List<SachDTO>();
        SachBUS sachBUS = new SachBUS();

        private void LayDSSach()
        {
            dsSach = sachBUS.LayDSSach1();
            dgv_dsSach.DataSource = dsSach;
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
        private void btn_Sach_Click(object sender, EventArgs e)
        {
            frm_QLSach_sach frmSach = new frm_QLSach_sach();   
            frmSach.OnDataChanged += () =>
            {
                LayDSSach(); 
            };
            frmSach.ShowDialog();
        }
        private void btn_TheLoai_Click(object sender, EventArgs e)
        {
            frm_QLSach_theloai frmTheLoai = new frm_QLSach_theloai();
            frmTheLoai.ShowDialog();
        }
        private void btn_TacGia_Click(object sender, EventArgs e)
        {
            frm_QLSach_tacgia frmTacGia = new frm_QLSach_tacgia();
            frmTacGia.ShowDialog();
        }

        private void btn_nxb_Click(object sender, EventArgs e)
        {
            frm_QLSach_nxb frmNXB = new frm_QLSach_nxb();
            frmNXB.ShowDialog();
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            string kieuTim = "";
            if (rad_MaSach.Checked)
                kieuTim = "MaSach";
            else if (rad_MaTacGia.Checked)
                kieuTim = "MaTacGia";
            else if (rad_MaLoai.Checked)
                kieuTim = "MaTheLoai";
            else if (rad_MaNhaXB.Checked)
                kieuTim = "MaNhaXB";

            string tuKhoa = txt_tim.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo");
                return;
            }

            SachBUS sachBUS = new SachBUS();
            dgv_dsSach.DataSource = sachBUS.TimKiemSach(kieuTim, tuKhoa);
        }
    }
}
