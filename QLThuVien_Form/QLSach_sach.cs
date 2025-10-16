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

    public partial class frm_QLSach_sach : Form
    {
        public delegate void DataChangedEventHandler();
        public event DataChangedEventHandler OnDataChanged;

        SachBUS bus = new SachBUS();
        bool isThem = false;
        public frm_QLSach_sach()
        {
            InitializeComponent();
        }

        private void QLSach_sach_Load(object sender, EventArgs e)
        {
            dgv_dsSach.AutoGenerateColumns = false;
            LayDSSach();
            txt_MaSach.Enabled = false;
            LoadDS();
            LoadComboBox();
        }
        private void LoadDS()
        {
            dgv_dsSach.DataSource = bus.LayDSSach1();
            dgv_dsSach.ClearSelection();
        }
        private void LoadComboBox()
        {
            cb_TheLoai.DataSource = new TheLoaiBUS().LayDSTheloai();  
            cb_TheLoai.DisplayMember = "TenTheLoai";
            cb_TheLoai.ValueMember = "MaTheLoai";
            cb_TheLoai.SelectedItem = null;

            cb_TacGia.DataSource = new TacGiaBUS().LayDSTacGia1();  
            cb_TacGia.DisplayMember = "TenTacGia";
            cb_TacGia.ValueMember = "MaTacGia";
            cb_TacGia.SelectedItem = null;

            cb_NhaXB.DataSource = new NhaXuatBanBUS().LayDSNhaXuatBan1();
            cb_NhaXB.DisplayMember = "TenNhaXB";
            cb_NhaXB.ValueMember = "MaNhaXB";
            cb_NhaXB.SelectedItem = null;
        }
        List<SachDTO> dsSach = new List<SachDTO>();
        SachBUS sachBUS = new SachBUS();

        private void LayDSSach()
        {
            dsSach = sachBUS.LayDSSach();
            dgv_dsSach.DataSource = dsSach;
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
            txt_MaSach.Enabled = true;
            txt_TenSach.Enabled = true;
            cb_TheLoai.Enabled = true;
            cb_TacGia.Enabled = true;
            cb_NhaXB.Enabled = true;
            txt_MaSach.Text = txt_TenSach.Text = "";
            cb_TheLoai.SelectedItem = cb_TacGia.SelectedItem = cb_NhaXB.SelectedItem = null;
        }

        private void btn_GhiLai_Click(object sender, EventArgs e)
        {
            if (cb_TacGia.SelectedValue == null || cb_TheLoai.SelectedValue == null || cb_NhaXB.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Thể loại, Tác giả, và Nhà xuất bản.");
                return;
            }

            SachDTO sach = new SachDTO
            {
                MaSach = txt_MaSach.Text.Trim(),
                TenSach = txt_TenSach.Text.Trim(),
                MaTacGia = cb_TacGia.SelectedValue.ToString(),
                MaTheLoai = cb_TheLoai.SelectedValue.ToString(),
                MaNhaXB = cb_NhaXB.SelectedValue.ToString()
            };

            bool kq = isThem ? bus.Them(sach) : bus.CapNhat(sach);

            if (kq)
            {
                MessageBox.Show("Lưu thành công!");
                LoadDS();
                txt_MaSach.Enabled = txt_TenSach.Enabled = false;
                cb_TheLoai.Enabled = cb_TacGia.Enabled = cb_NhaXB.Enabled = false;
                OnDataChanged?.Invoke();
            }
            else
            {
                MessageBox.Show("Thao tác thất bại!");
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (dgv_dsSach.CurrentRow != null)
            {
                isThem = false;
                txt_MaSach.Enabled = false;
                txt_TenSach.Enabled = true;
                cb_TheLoai.Enabled = true;
                cb_TacGia.Enabled = true;
                cb_NhaXB.Enabled = true;

                txt_MaSach.Text = dgv_dsSach.CurrentRow.Cells["MaSach"].Value?.ToString() ?? "";
                txt_TenSach.Text = dgv_dsSach.CurrentRow.Cells["TenSach"].Value?.ToString() ?? "";

                string maTheLoai = dgv_dsSach.CurrentRow.Cells["MaTheLoai"].Value?.ToString();
                string maTacGia = dgv_dsSach.CurrentRow.Cells["MaTacGia"].Value?.ToString();
                string maNhaXB = dgv_dsSach.CurrentRow.Cells["MaNhaXB"].Value?.ToString();

                if (!string.IsNullOrEmpty(maTheLoai)) cb_TheLoai.SelectedValue = maTheLoai;
                if (!string.IsNullOrEmpty(maTacGia)) cb_TacGia.SelectedValue = maTacGia;
                if (!string.IsNullOrEmpty(maNhaXB)) cb_NhaXB.SelectedValue = maNhaXB;
            }
        }
        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgv_dsSach.CurrentRow != null)
            {
                string maSach = dgv_dsSach.CurrentRow.Cells["MaSach"].Value.ToString();
                DialogResult dr = MessageBox.Show("Bạn chắc chắn muốn xóa sách này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    if (bus.Xoa(maSach))
                    {
                        MessageBox.Show("Xóa thành công!");
                        LoadDS();
                        OnDataChanged?.Invoke();
                    }
                    else
                        MessageBox.Show("Xóa thất bại!");
                }
            }
        }
    }
}
