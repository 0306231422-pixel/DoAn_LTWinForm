namespace QLThuVien_Form
{
    partial class frm_BaoCaoThongke
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_BaoCaoThongke));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.tabControl_ThongKe = new System.Windows.Forms.TabControl();
            this.tabPage_ThuThu = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_close2 = new System.Windows.Forms.Button();
            this.btn_ThongKe2 = new System.Windows.Forms.Button();
            this.cb_ThongKe2 = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dgv_dsTKThuThu = new System.Windows.Forms.DataGridView();
            this.MaThuThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen_TT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioiTinh_TT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgaySinh_TT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SDT_TT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email_TT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiaChi_TT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrangThai_TT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage_DocGia = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btn_close3 = new System.Windows.Forms.Button();
            this.btn_ThongKe3 = new System.Windows.Forms.Button();
            this.cb_ThongKe3 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.dgv_dsTKDocGia = new System.Windows.Forms.DataGridView();
            this.MaDocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen_DG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioiTinh_DG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgaySinh_DG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SDT_DG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiaChi_DG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_dsTKSach = new System.Windows.Forms.DataGridView();
            this.MaNhaXB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaTheLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaTacGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.cb_ThongKe1 = new System.Windows.Forms.ComboBox();
            this.btn_ThongKe1 = new System.Windows.Forms.Button();
            this.btn_close1 = new System.Windows.Forms.Button();
            this.tabControl_ThongKe.SuspendLayout();
            this.tabPage_ThuThu.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsTKThuThu)).BeginInit();
            this.tabPage_DocGia.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsTKDocGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsTKSach)).BeginInit();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "analytics.png");
            this.imageList1.Images.SetKeyName(1, "warehouse.png");
            this.imageList1.Images.SetKeyName(2, "ticker.png");
            this.imageList1.Images.SetKeyName(3, "attention.png");
            this.imageList1.Images.SetKeyName(4, "diagram.png");
            this.imageList1.Images.SetKeyName(5, "ticket.png");
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(1, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(991, 52);
            this.label2.TabIndex = 9;
            this.label2.Text = "Báo Cáo Thống Kê";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabControl_ThongKe
            // 
            this.tabControl_ThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl_ThongKe.Controls.Add(this.tabPage_ThuThu);
            this.tabControl_ThongKe.Controls.Add(this.tabPage_DocGia);
            this.tabControl_ThongKe.Location = new System.Drawing.Point(-4, 53);
            this.tabControl_ThongKe.Name = "tabControl_ThongKe";
            this.tabControl_ThongKe.SelectedIndex = 0;
            this.tabControl_ThongKe.Size = new System.Drawing.Size(1005, 565);
            this.tabControl_ThongKe.TabIndex = 10;
            // 
            // tabPage_ThuThu
            // 
            this.tabPage_ThuThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tabPage_ThuThu.Controls.Add(this.groupBox3);
            this.tabPage_ThuThu.Controls.Add(this.groupBox4);
            this.tabPage_ThuThu.Location = new System.Drawing.Point(4, 22);
            this.tabPage_ThuThu.Name = "tabPage_ThuThu";
            this.tabPage_ThuThu.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_ThuThu.Size = new System.Drawing.Size(997, 539);
            this.tabPage_ThuThu.TabIndex = 1;
            this.tabPage_ThuThu.Text = "Thủ Thư";
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.btn_close2);
            this.groupBox3.Controls.Add(this.btn_ThongKe2);
            this.groupBox3.Controls.Add(this.cb_ThongKe2);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(79, 14);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(843, 78);
            this.groupBox3.TabIndex = 32;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Tùy chọn thống kê";
            // 
            // btn_close2
            // 
            this.btn_close2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_close2.BackColor = System.Drawing.Color.LightGray;
            this.btn_close2.Location = new System.Drawing.Point(617, 30);
            this.btn_close2.Name = "btn_close2";
            this.btn_close2.Size = new System.Drawing.Size(89, 28);
            this.btn_close2.TabIndex = 4;
            this.btn_close2.Text = "Thoát";
            this.btn_close2.UseVisualStyleBackColor = false;
            this.btn_close2.Click += new System.EventHandler(this.btn_close2_Click);
            // 
            // btn_ThongKe2
            // 
            this.btn_ThongKe2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_ThongKe2.BackColor = System.Drawing.Color.LightGray;
            this.btn_ThongKe2.Location = new System.Drawing.Point(513, 30);
            this.btn_ThongKe2.Name = "btn_ThongKe2";
            this.btn_ThongKe2.Size = new System.Drawing.Size(89, 28);
            this.btn_ThongKe2.TabIndex = 3;
            this.btn_ThongKe2.Text = "Thống kê";
            this.btn_ThongKe2.UseVisualStyleBackColor = false;
            this.btn_ThongKe2.Click += new System.EventHandler(this.btn_ThongKe2_Click);
            // 
            // cb_ThongKe2
            // 
            this.cb_ThongKe2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cb_ThongKe2.FormattingEnabled = true;
            this.cb_ThongKe2.Location = new System.Drawing.Point(209, 30);
            this.cb_ThongKe2.Name = "cb_ThongKe2";
            this.cb_ThongKe2.Size = new System.Drawing.Size(240, 28);
            this.cb_ThongKe2.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(106, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Loại Thống Kê:";
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.dgv_dsTKThuThu);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(18, 98);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(961, 427);
            this.groupBox4.TabIndex = 31;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Danh sách thống kê";
            // 
            // dgv_dsTKThuThu
            // 
            this.dgv_dsTKThuThu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_dsTKThuThu.BackgroundColor = System.Drawing.Color.White;
            this.dgv_dsTKThuThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_dsTKThuThu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaThuThu,
            this.HoTen_TT,
            this.GioiTinh_TT,
            this.NgaySinh_TT,
            this.SDT_TT,
            this.Email_TT,
            this.DiaChi_TT,
            this.TrangThai_TT});
            this.dgv_dsTKThuThu.Location = new System.Drawing.Point(26, 25);
            this.dgv_dsTKThuThu.Name = "dgv_dsTKThuThu";
            this.dgv_dsTKThuThu.Size = new System.Drawing.Size(917, 396);
            this.dgv_dsTKThuThu.TabIndex = 22;
            // 
            // MaThuThu
            // 
            this.MaThuThu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaThuThu.DataPropertyName = "MaThuThu";
            this.MaThuThu.HeaderText = "Mã Thủ Thư";
            this.MaThuThu.Name = "MaThuThu";
            // 
            // HoTen_TT
            // 
            this.HoTen_TT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.HoTen_TT.DataPropertyName = "HoTen";
            this.HoTen_TT.HeaderText = "Họ Tên";
            this.HoTen_TT.Name = "HoTen_TT";
            // 
            // GioiTinh_TT
            // 
            this.GioiTinh_TT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.GioiTinh_TT.DataPropertyName = "GioiTinh";
            this.GioiTinh_TT.HeaderText = "Giới Tính";
            this.GioiTinh_TT.Name = "GioiTinh_TT";
            // 
            // NgaySinh_TT
            // 
            this.NgaySinh_TT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NgaySinh_TT.DataPropertyName = "NgaySinh";
            this.NgaySinh_TT.HeaderText = "Ngày Sinh";
            this.NgaySinh_TT.Name = "NgaySinh_TT";
            // 
            // SDT_TT
            // 
            this.SDT_TT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.SDT_TT.DataPropertyName = "SDT";
            this.SDT_TT.HeaderText = "SĐT";
            this.SDT_TT.Name = "SDT_TT";
            // 
            // Email_TT
            // 
            this.Email_TT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Email_TT.DataPropertyName = "Email";
            this.Email_TT.HeaderText = "Email";
            this.Email_TT.Name = "Email_TT";
            // 
            // DiaChi_TT
            // 
            this.DiaChi_TT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.DiaChi_TT.DataPropertyName = "DiaChi";
            this.DiaChi_TT.HeaderText = "Địa Chỉ";
            this.DiaChi_TT.Name = "DiaChi_TT";
            // 
            // TrangThai_TT
            // 
            this.TrangThai_TT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TrangThai_TT.DataPropertyName = "TrangThai";
            this.TrangThai_TT.HeaderText = "Trạng Thái";
            this.TrangThai_TT.Name = "TrangThai_TT";
            // 
            // tabPage_DocGia
            // 
            this.tabPage_DocGia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tabPage_DocGia.Controls.Add(this.groupBox5);
            this.tabPage_DocGia.Controls.Add(this.groupBox6);
            this.tabPage_DocGia.Location = new System.Drawing.Point(4, 22);
            this.tabPage_DocGia.Name = "tabPage_DocGia";
            this.tabPage_DocGia.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_DocGia.Size = new System.Drawing.Size(997, 539);
            this.tabPage_DocGia.TabIndex = 2;
            this.tabPage_DocGia.Text = "Độc Giả";
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.Controls.Add(this.btn_close3);
            this.groupBox5.Controls.Add(this.btn_ThongKe3);
            this.groupBox5.Controls.Add(this.cb_ThongKe3);
            this.groupBox5.Controls.Add(this.label4);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(79, 14);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(843, 78);
            this.groupBox5.TabIndex = 32;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Tùy chọn thống kê";
            // 
            // btn_close3
            // 
            this.btn_close3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_close3.BackColor = System.Drawing.Color.LightGray;
            this.btn_close3.Location = new System.Drawing.Point(617, 30);
            this.btn_close3.Name = "btn_close3";
            this.btn_close3.Size = new System.Drawing.Size(89, 28);
            this.btn_close3.TabIndex = 4;
            this.btn_close3.Text = "Thoát";
            this.btn_close3.UseVisualStyleBackColor = false;
            this.btn_close3.Click += new System.EventHandler(this.btn_close3_Click);
            // 
            // btn_ThongKe3
            // 
            this.btn_ThongKe3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_ThongKe3.BackColor = System.Drawing.Color.LightGray;
            this.btn_ThongKe3.Location = new System.Drawing.Point(513, 30);
            this.btn_ThongKe3.Name = "btn_ThongKe3";
            this.btn_ThongKe3.Size = new System.Drawing.Size(89, 28);
            this.btn_ThongKe3.TabIndex = 3;
            this.btn_ThongKe3.Text = "Thống kê";
            this.btn_ThongKe3.UseVisualStyleBackColor = false;
            this.btn_ThongKe3.Click += new System.EventHandler(this.btn_ThongKe3_Click);
            // 
            // cb_ThongKe3
            // 
            this.cb_ThongKe3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cb_ThongKe3.FormattingEnabled = true;
            this.cb_ThongKe3.Location = new System.Drawing.Point(209, 30);
            this.cb_ThongKe3.Name = "cb_ThongKe3";
            this.cb_ThongKe3.Size = new System.Drawing.Size(240, 28);
            this.cb_ThongKe3.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(106, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Loại Thống Kê:";
            // 
            // groupBox6
            // 
            this.groupBox6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox6.Controls.Add(this.dgv_dsTKDocGia);
            this.groupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox6.Location = new System.Drawing.Point(18, 98);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(961, 427);
            this.groupBox6.TabIndex = 31;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Danh sách thống kê";
            // 
            // dgv_dsTKDocGia
            // 
            this.dgv_dsTKDocGia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_dsTKDocGia.BackgroundColor = System.Drawing.Color.White;
            this.dgv_dsTKDocGia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_dsTKDocGia.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaDocGia,
            this.HoTen_DG,
            this.GioiTinh_DG,
            this.NgaySinh_DG,
            this.SDT_DG,
            this.DiaChi_DG});
            this.dgv_dsTKDocGia.Location = new System.Drawing.Point(26, 25);
            this.dgv_dsTKDocGia.Name = "dgv_dsTKDocGia";
            this.dgv_dsTKDocGia.Size = new System.Drawing.Size(917, 396);
            this.dgv_dsTKDocGia.TabIndex = 22;
            // 
            // MaDocGia
            // 
            this.MaDocGia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaDocGia.DataPropertyName = "MaDocGia";
            this.MaDocGia.HeaderText = "Mã Độc Giả";
            this.MaDocGia.Name = "MaDocGia";
            // 
            // HoTen_DG
            // 
            this.HoTen_DG.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.HoTen_DG.DataPropertyName = "HoTen";
            this.HoTen_DG.HeaderText = "Họ Tên";
            this.HoTen_DG.Name = "HoTen_DG";
            // 
            // GioiTinh_DG
            // 
            this.GioiTinh_DG.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.GioiTinh_DG.DataPropertyName = "GioiTinh";
            this.GioiTinh_DG.HeaderText = "Giới Tính";
            this.GioiTinh_DG.Name = "GioiTinh_DG";
            // 
            // NgaySinh_DG
            // 
            this.NgaySinh_DG.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NgaySinh_DG.DataPropertyName = "NgaySinh";
            this.NgaySinh_DG.HeaderText = "Ngày Sinh";
            this.NgaySinh_DG.Name = "NgaySinh_DG";
            // 
            // SDT_DG
            // 
            this.SDT_DG.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.SDT_DG.DataPropertyName = "SDT";
            this.SDT_DG.HeaderText = "SĐT";
            this.SDT_DG.Name = "SDT_DG";
            // 
            // DiaChi_DG
            // 
            this.DiaChi_DG.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.DiaChi_DG.DataPropertyName = "DiaChi";
            this.DiaChi_DG.HeaderText = "Địa Chỉ";
            this.DiaChi_DG.Name = "DiaChi_DG";
            // 
            // dgv_dsTKSach
            // 
            this.dgv_dsTKSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_dsTKSach.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_dsTKSach.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_dsTKSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_dsTKSach.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_dsTKSach.Location = new System.Drawing.Point(26, 25);
            this.dgv_dsTKSach.Name = "dgv_dsTKSach";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_dsTKSach.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_dsTKSach.Size = new System.Drawing.Size(917, 396);
            this.dgv_dsTKSach.TabIndex = 22;
            // 
            // MaNhaXB
            // 
            this.MaNhaXB.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaNhaXB.DataPropertyName = "MaNhaXB";
            this.MaNhaXB.HeaderText = "Nhà Xuất Bản";
            this.MaNhaXB.Name = "MaNhaXB";
            // 
            // MaTheLoai
            // 
            this.MaTheLoai.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaTheLoai.DataPropertyName = "MaTheLoai";
            this.MaTheLoai.HeaderText = "Thể Loại";
            this.MaTheLoai.Name = "MaTheLoai";
            // 
            // MaTacGia
            // 
            this.MaTacGia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaTacGia.DataPropertyName = "MaTacGia";
            this.MaTacGia.HeaderText = "Tác Giả";
            this.MaTacGia.Name = "MaTacGia";
            // 
            // TenSach
            // 
            this.TenSach.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TenSach.DataPropertyName = "TenSach";
            this.TenSach.HeaderText = "Tên Sách";
            this.TenSach.Name = "TenSach";
            // 
            // MaSach
            // 
            this.MaSach.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaSach.DataPropertyName = "MaSach";
            this.MaSach.HeaderText = "Mã Sách";
            this.MaSach.Name = "MaSach";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(106, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 16);
            this.label1.TabIndex = 1;
            // 
            // cb_ThongKe1
            // 
            this.cb_ThongKe1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cb_ThongKe1.FormattingEnabled = true;
            this.cb_ThongKe1.Location = new System.Drawing.Point(209, 30);
            this.cb_ThongKe1.Name = "cb_ThongKe1";
            this.cb_ThongKe1.Size = new System.Drawing.Size(240, 21);
            this.cb_ThongKe1.TabIndex = 2;
            // 
            // btn_ThongKe1
            // 
            this.btn_ThongKe1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_ThongKe1.BackColor = System.Drawing.Color.LightGray;
            this.btn_ThongKe1.Location = new System.Drawing.Point(513, 30);
            this.btn_ThongKe1.Name = "btn_ThongKe1";
            this.btn_ThongKe1.Size = new System.Drawing.Size(89, 28);
            this.btn_ThongKe1.TabIndex = 3;
            this.btn_ThongKe1.Text = "Thống kê";
            this.btn_ThongKe1.UseVisualStyleBackColor = false;
            // 
            // btn_close1
            // 
            this.btn_close1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_close1.BackColor = System.Drawing.Color.LightGray;
            this.btn_close1.Location = new System.Drawing.Point(617, 30);
            this.btn_close1.Name = "btn_close1";
            this.btn_close1.Size = new System.Drawing.Size(89, 28);
            this.btn_close1.TabIndex = 4;
            this.btn_close1.Text = "Thoát";
            this.btn_close1.UseVisualStyleBackColor = false;
            this.btn_close1.Click += new System.EventHandler(this.btn_close1_Click);
            // 
            // frm_BaoCaoThongke
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(994, 611);
            this.Controls.Add(this.tabControl_ThongKe);
            this.Controls.Add(this.label2);
            this.Name = "frm_BaoCaoThongke";
            this.Text = "BaoCao_Thongke";
            this.Load += new System.EventHandler(this.frm_BaoCaoThongke_Load);
            this.tabControl_ThongKe.ResumeLayout(false);
            this.tabPage_ThuThu.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsTKThuThu)).EndInit();
            this.tabPage_DocGia.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsTKDocGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsTKSach)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl tabControl_ThongKe;
        private System.Windows.Forms.TabPage tabPage_ThuThu;
        private System.Windows.Forms.TabPage tabPage_DocGia;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_close2;
        private System.Windows.Forms.Button btn_ThongKe2;
        private System.Windows.Forms.ComboBox cb_ThongKe2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView dgv_dsTKThuThu;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btn_close3;
        private System.Windows.Forms.Button btn_ThongKe3;
        private System.Windows.Forms.ComboBox cb_ThongKe3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.DataGridView dgv_dsTKDocGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaThuThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen_TT;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioiTinh_TT;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgaySinh_TT;
        private System.Windows.Forms.DataGridViewTextBoxColumn SDT_TT;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email_TT;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiaChi_TT;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrangThai_TT;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaDocGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen_DG;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioiTinh_DG;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgaySinh_DG;
        private System.Windows.Forms.DataGridViewTextBoxColumn SDT_DG;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiaChi_DG;
        private System.Windows.Forms.DataGridView dgv_dsTKSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaNhaXB;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaTheLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaTacGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSach;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cb_ThongKe1;
        private System.Windows.Forms.Button btn_ThongKe1;
        private System.Windows.Forms.Button btn_close1;
    }
}