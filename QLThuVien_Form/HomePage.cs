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
    public partial class frm_HomePage : Form
    {
        private Button currentButton = null;
        public frm_HomePage()
        {
            InitializeComponent();
        }
 
        public void HienThiThongTinDangNhap(ThuThuDTO thuThu)
        {
            txt_ID.Text = thuThu.MaThuThu;
            txt_username.Text = thuThu.HoTen;
            txt_ChucVu.Text = thuThu.ChucVu;
            if (thuThu.ChucVu == "Thủ Thư")
            {
                btn_QLThuThu.Visible = false;
                btn_BaoCaoThongKe.Visible = false;
            }
            else if (thuThu.ChucVu == "Quản Lý")
            {
                btn_QLThuThu.Visible = true;
                btn_BaoCaoThongKe.Visible = true;
            }
        }
        private void LoadFormToPanel(Form form)
        {
            panelMain.Controls.Clear();                      
            form.TopLevel = false;                           
            form.FormBorderStyle = FormBorderStyle.None;      
            form.Dock = DockStyle.Fill;                    
            panelMain.Controls.Add(form);                    
            form.Show();                                   
        }
        private void ActivateButton(Button btn)
        {
            if (currentButton != null)
            {
                currentButton.ForeColor = Color.Black;
                currentButton.FlatAppearance.BorderColor = Color.Gray;
                currentButton.FlatAppearance.BorderSize = 1;
            }
            currentButton = btn;
            currentButton.ForeColor = Color.DeepSkyBlue;
            currentButton.FlatAppearance.BorderColor = Color.DeepSkyBlue;
            currentButton.FlatAppearance.BorderSize = 2;
        }
        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }
        private void btn_QLSach_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            LoadFormToPanel(new frm_QLSach());
        }

        private void btn_QLPhieu_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            LoadFormToPanel(new frm_QLPhieu());
        }

        private void btn_QLDocGia_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            LoadFormToPanel(new frm_QLDocGia());
        }

        private void btn_QLThuThu_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            LoadFormToPanel(new frm_QLThuThu());
        }

        private void btn_BaoCaoThongKe_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            LoadFormToPanel(new frm_BaoCaoThongke());
        }
    }
}
