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

    public partial class frm_BaoCaoThongke : Form
    {
        private DocGiaBUS docGiaBUS = new DocGiaBUS();
        private ThuThuBUS thuThuBUS = new ThuThuBUS();
        public frm_BaoCaoThongke()
        {
            InitializeComponent();
        }

        private void btn_close3_Click(object sender, EventArgs e)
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
        private void btn_close2_Click(object sender, EventArgs e)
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
        private void btn_close1_Click(object sender, EventArgs e)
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

        private void frm_BaoCaoThongke_Load(object sender, EventArgs e)
        {
            dgv_dsTKSach.AutoGenerateColumns = false;
            LayDSSach();
            dgv_dsTKDocGia.AutoGenerateColumns = false;
            LayDSDocGia();
            dgv_dsTKThuThu.AutoGenerateColumns = false;
            LayDSThuThu();

            cb_ThongKe3.Items.AddRange(new string[] { "Tất cả độc giả", "Độc giả Nam", "Độc giả Nữ" });
            cb_ThongKe3.SelectedIndex = 0;

            cb_ThongKe2.Items.AddRange(new string[] { "Tất cả", "Quản Lý", "Thủ Thư", "Tạm Khóa", "Hoạt Động" });
            cb_ThongKe2.SelectedIndex = 0;

            dgv_dsTKSach.AutoGenerateColumns = false;
            dgv_dsTKDocGia.AutoGenerateColumns = false;
            dgv_dsTKThuThu.AutoGenerateColumns = false;
        }

        List<ThuThuDTO> dsTT = new List<ThuThuDTO>();
        ThuThuBUS ttBUS = new ThuThuBUS();
        private void LayDSThuThu()
        {
            dsTT = ttBUS.LayDSThuThu();
            dgv_dsTKThuThu.DataSource = dsTT;
        }
        List<DocGiaDTO> dsDG = new List<DocGiaDTO>();
        DocGiaBUS dgBUS = new DocGiaBUS();
        private void LayDSDocGia()
        {
            dsDG = dgBUS.LayDSDocGia();
            dgv_dsTKDocGia.DataSource = dsDG;
        }
        List<SachDTO> dsSach = new List<SachDTO>();
        SachBUS sachBUS = new SachBUS();

        private void LayDSSach()
        {
            dsSach = sachBUS.LayDSSach();
            dgv_dsTKSach.DataSource = dsSach;
        }



        private void btn_ThongKe3_Click(object sender, EventArgs e)
        {
            try
            {
                List<DocGiaDTO> dsDocGia = new List<DocGiaDTO>();
                string selectedItem = cb_ThongKe3.SelectedItem?.ToString();

                if (selectedItem == "Tất cả độc giả")
                {
                    dsDocGia = docGiaBUS.LayDSDocGia();
                }
                else
                {
                    string gioiTinh;
                    switch (selectedItem)
                    {
                        case "Độc giả Nam":
                            gioiTinh = "Nam";
                            break;
                        case "Độc giả Nữ":
                            gioiTinh = "Nữ";
                            break;
                        default:
                            throw new ArgumentException("Tiêu chí không hợp lệ");
                    }
                    dsDocGia = docGiaBUS.ThongKeDocGiaTheoGioiTinh(gioiTinh);
                }

                dgv_dsTKDocGia.DataSource = dsDocGia;
                if (dsDocGia.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        private void btn_ThongKe2_Click(object sender, EventArgs e)
        {
            try
            {
                List<ThuThuDTO> dsThuThu = new List<ThuThuDTO>();
                string selectedItem = cb_ThongKe2.SelectedItem?.ToString();

                if (selectedItem == "Tất cả")
                {
                    dsThuThu = thuThuBUS.LayDSThuThu();
                }
                else
                {
                    string tieuChi;
                    switch (selectedItem)
                    {
                        case "Quản Lý":
                        case "Thủ Thư":
                            tieuChi = "ChucVu";
                            break;
                        case "Tạm Khóa":
                        case "Hoạt Động":
                            tieuChi = "TrangThai";
                            break;
                        default:
                            throw new ArgumentException("Tiêu chí không hợp lệ");
                    }
                    string giaTri = selectedItem;
                    dsThuThu = thuThuBUS.ThongKeThuThu(tieuChi, giaTri);
                }

                dgv_dsTKThuThu.DataSource = dsThuThu;
                if (dsThuThu.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }
    }
}
