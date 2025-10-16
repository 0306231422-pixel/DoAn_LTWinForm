    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    using System.Data.SqlClient;
using QLThuVien_BUS;
using QLThuVien_DTO;


namespace QLThuVien_Form
{
    public partial class frm_DangNhap : Form
    {
        public ThuThuDTO ThuThuDangNhap { get; private set; }
        public frm_DangNhap()
        {
            InitializeComponent();
        }
        private void frm_DangNhap_Load(object sender, EventArgs e)
        {

        }
        private void ThucHienDangNhap()
        {
            if (string.IsNullOrWhiteSpace(txt_User.Text) || txt_User.Text == "Username")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_User.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_Pass.Text) || txt_Pass.Text == "Password")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Pass.Focus();
                return;
            }

            string ma = txt_User.Text.Trim();
            string mk = txt_Pass.Text.Trim();

            ThuThuBUS bus = new ThuThuBUS();
            ThuThuDTO thuThu = bus.DangNhapThuThu(ma, mk);

            if (thuThu != null)
            {
                MessageBox.Show($"Đăng nhập thành công!\nXin chào {thuThu.HoTen} - {thuThu.ChucVu}",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ThuThuDangNhap = thuThu;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Tài khoản không hợp lệ hoặc đã bị khóa!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            ThucHienDangNhap();
        }
        private void txt_User_MouseClick(object sender, MouseEventArgs e)
        {
            if (txt_User.Text == "Username")
            {
                txt_User.Text = "";
                txt_User.ForeColor = Color.Black;
            }
        }
        private void txt_User_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_User.Text))
            {
                txt_User.Text = "Username";
                txt_User.ForeColor = Color.Gray;
            }
        }
        private void txt_User_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txt_Pass.Focus();
            }
        }
        private void txt_Pass_MouseClick(object sender, MouseEventArgs e)
        {
            if (txt_Pass.Text == "Password")
            {
                txt_Pass.Text = "";
                txt_Pass.ForeColor = Color.Black;
            }
        }
        private void txt_Pass_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Pass.Text))
            {
                txt_Pass.UseSystemPasswordChar = false;
                txt_Pass.Text = "Password";
                txt_Pass.ForeColor = Color.Gray;
            }
        }
        private void txt_Pass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ThucHienDangNhap();
            }
        }

    }
}
