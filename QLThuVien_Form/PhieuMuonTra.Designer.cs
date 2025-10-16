namespace QLThuVien_Form
{
    partial class frm_QLPhieu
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
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txt_MaPhieu = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.dtp_NgayMuon = new System.Windows.Forms.DateTimePicker();
            this.dtp_NgayTra = new System.Windows.Forms.DateTimePicker();
            this.numUD_SoLuong = new System.Windows.Forms.NumericUpDown();
            this.cb_TenSach = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_MaDocGia = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgv_dsPhieuMuonTra = new System.Windows.Forms.DataGridView();
            this.MaPhieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaDocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Muon = new System.Windows.Forms.Button();
            this.btn_Tra = new System.Windows.Forms.Button();
            this.btn_GiaHan = new System.Windows.Forms.Button();
            this.btn_GhiLai = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txt_Tim = new System.Windows.Forms.TextBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.rad_MaSach = new System.Windows.Forms.RadioButton();
            this.rad_MaDocGia = new System.Windows.Forms.RadioButton();
            this.btn_Tim = new System.Windows.Forms.Button();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUD_SoLuong)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsPhieuMuonTra)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.SuspendLayout();
            // 
            // label12
            // 
            this.label12.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label12.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Red;
            this.label12.Location = new System.Drawing.Point(-2, 1);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(991, 52);
            this.label12.TabIndex = 9;
            this.label12.Text = "Phiếu Mượn/Trả";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.txt_MaPhieu);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.dtp_NgayMuon);
            this.groupBox3.Controls.Add(this.dtp_NgayTra);
            this.groupBox3.Controls.Add(this.numUD_SoLuong);
            this.groupBox3.Controls.Add(this.cb_TenSach);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.cb_MaDocGia);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(71, 74);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(578, 244);
            this.groupBox3.TabIndex = 22;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Thực Hiện Cho Mượn";
            // 
            // txt_MaPhieu
            // 
            this.txt_MaPhieu.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_MaPhieu.BackColor = System.Drawing.Color.White;
            this.txt_MaPhieu.Enabled = false;
            this.txt_MaPhieu.Location = new System.Drawing.Point(220, 33);
            this.txt_MaPhieu.Name = "txt_MaPhieu";
            this.txt_MaPhieu.Size = new System.Drawing.Size(219, 26);
            this.txt_MaPhieu.TabIndex = 20;
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(142, 39);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(78, 16);
            this.label11.TabIndex = 19;
            this.label11.Text = "Mã Phiếu:    ";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtp_NgayMuon
            // 
            this.dtp_NgayMuon.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dtp_NgayMuon.CalendarFont = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_NgayMuon.Enabled = false;
            this.dtp_NgayMuon.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_NgayMuon.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_NgayMuon.Location = new System.Drawing.Point(220, 139);
            this.dtp_NgayMuon.Name = "dtp_NgayMuon";
            this.dtp_NgayMuon.Size = new System.Drawing.Size(219, 26);
            this.dtp_NgayMuon.TabIndex = 27;
            // 
            // dtp_NgayTra
            // 
            this.dtp_NgayTra.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dtp_NgayTra.CalendarFont = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_NgayTra.Enabled = false;
            this.dtp_NgayTra.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_NgayTra.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_NgayTra.Location = new System.Drawing.Point(220, 173);
            this.dtp_NgayTra.Name = "dtp_NgayTra";
            this.dtp_NgayTra.Size = new System.Drawing.Size(219, 26);
            this.dtp_NgayTra.TabIndex = 26;
            // 
            // numUD_SoLuong
            // 
            this.numUD_SoLuong.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.numUD_SoLuong.BackColor = System.Drawing.Color.White;
            this.numUD_SoLuong.Enabled = false;
            this.numUD_SoLuong.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numUD_SoLuong.Location = new System.Drawing.Point(220, 205);
            this.numUD_SoLuong.Name = "numUD_SoLuong";
            this.numUD_SoLuong.Size = new System.Drawing.Size(219, 26);
            this.numUD_SoLuong.TabIndex = 25;
            this.numUD_SoLuong.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cb_TenSach
            // 
            this.cb_TenSach.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cb_TenSach.Enabled = false;
            this.cb_TenSach.FormattingEnabled = true;
            this.cb_TenSach.Location = new System.Drawing.Point(220, 104);
            this.cb_TenSach.Name = "cb_TenSach";
            this.cb_TenSach.Size = new System.Drawing.Size(219, 28);
            this.cb_TenSach.TabIndex = 22;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(141, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 16);
            this.label2.TabIndex = 21;
            this.label2.Text = "Tên Sách:     ";
            // 
            // cb_MaDocGia
            // 
            this.cb_MaDocGia.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cb_MaDocGia.Enabled = false;
            this.cb_MaDocGia.FormattingEnabled = true;
            this.cb_MaDocGia.Location = new System.Drawing.Point(220, 69);
            this.cb_MaDocGia.Name = "cb_MaDocGia";
            this.cb_MaDocGia.Size = new System.Drawing.Size(219, 28);
            this.cb_MaDocGia.TabIndex = 20;
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(141, 208);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(84, 16);
            this.label10.TabIndex = 19;
            this.label10.Text = "Số lượng:       ";
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(141, 176);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 16);
            this.label9.TabIndex = 17;
            this.label9.Text = "Ngày Trả:     ";
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(141, 144);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 16);
            this.label8.TabIndex = 16;
            this.label8.Text = "Ngày Mượn: ";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(141, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "Mã Độc Giả:";
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.dgv_dsPhieuMuonTra);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(12, 373);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(965, 235);
            this.groupBox2.TabIndex = 23;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh Sách Phiếu";
            // 
            // dgv_dsPhieuMuonTra
            // 
            this.dgv_dsPhieuMuonTra.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_dsPhieuMuonTra.BackgroundColor = System.Drawing.Color.White;
            this.dgv_dsPhieuMuonTra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_dsPhieuMuonTra.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaPhieu,
            this.MaDocGia,
            this.MaSach,
            this.SoLuong,
            this.NgayMuon,
            this.NgayTra,
            this.TrangThai});
            this.dgv_dsPhieuMuonTra.Location = new System.Drawing.Point(9, 25);
            this.dgv_dsPhieuMuonTra.Name = "dgv_dsPhieuMuonTra";
            this.dgv_dsPhieuMuonTra.Size = new System.Drawing.Size(950, 204);
            this.dgv_dsPhieuMuonTra.TabIndex = 0;
            // 
            // MaPhieu
            // 
            this.MaPhieu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaPhieu.DataPropertyName = "MaPhieu";
            this.MaPhieu.HeaderText = "Mã Phiếu";
            this.MaPhieu.Name = "MaPhieu";
            // 
            // MaDocGia
            // 
            this.MaDocGia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaDocGia.DataPropertyName = "MaDocGia";
            this.MaDocGia.HeaderText = "Mã Độc Giả";
            this.MaDocGia.Name = "MaDocGia";
            // 
            // MaSach
            // 
            this.MaSach.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaSach.DataPropertyName = "MaSach";
            this.MaSach.HeaderText = "Mã Sách";
            this.MaSach.Name = "MaSach";
            // 
            // SoLuong
            // 
            this.SoLuong.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.SoLuong.DataPropertyName = "SoLuong";
            this.SoLuong.HeaderText = "Số Lượng";
            this.SoLuong.Name = "SoLuong";
            // 
            // NgayMuon
            // 
            this.NgayMuon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NgayMuon.DataPropertyName = "NgayMuon";
            this.NgayMuon.HeaderText = "Ngày Mượn";
            this.NgayMuon.Name = "NgayMuon";
            // 
            // NgayTra
            // 
            this.NgayTra.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NgayTra.DataPropertyName = "NgayTra";
            this.NgayTra.HeaderText = "Ngày Trả";
            this.NgayTra.Name = "NgayTra";
            // 
            // TrangThai
            // 
            this.TrangThai.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TrangThai.DataPropertyName = "TrangThai";
            this.TrangThai.HeaderText = "Trạng Thái";
            this.TrangThai.Name = "TrangThai";
            // 
            // btn_Muon
            // 
            this.btn_Muon.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_Muon.BackColor = System.Drawing.Color.Moccasin;
            this.btn_Muon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_Muon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Muon.Location = new System.Drawing.Point(197, 328);
            this.btn_Muon.Name = "btn_Muon";
            this.btn_Muon.Size = new System.Drawing.Size(87, 39);
            this.btn_Muon.TabIndex = 35;
            this.btn_Muon.Text = "Mượn";
            this.btn_Muon.UseVisualStyleBackColor = false;
            this.btn_Muon.Click += new System.EventHandler(this.btn_Muon_Click);
            // 
            // btn_Tra
            // 
            this.btn_Tra.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_Tra.BackColor = System.Drawing.Color.Moccasin;
            this.btn_Tra.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_Tra.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Tra.Location = new System.Drawing.Point(327, 328);
            this.btn_Tra.Name = "btn_Tra";
            this.btn_Tra.Size = new System.Drawing.Size(87, 39);
            this.btn_Tra.TabIndex = 39;
            this.btn_Tra.Text = "Trả Sách";
            this.btn_Tra.UseVisualStyleBackColor = false;
            this.btn_Tra.Click += new System.EventHandler(this.btn_Tra_Click);
            // 
            // btn_GiaHan
            // 
            this.btn_GiaHan.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_GiaHan.BackColor = System.Drawing.Color.Moccasin;
            this.btn_GiaHan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_GiaHan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_GiaHan.Location = new System.Drawing.Point(460, 328);
            this.btn_GiaHan.Name = "btn_GiaHan";
            this.btn_GiaHan.Size = new System.Drawing.Size(87, 39);
            this.btn_GiaHan.TabIndex = 40;
            this.btn_GiaHan.Text = "Gia Hạn";
            this.btn_GiaHan.UseVisualStyleBackColor = false;
            this.btn_GiaHan.Click += new System.EventHandler(this.btn_GiaHan_Click);
            // 
            // btn_GhiLai
            // 
            this.btn_GhiLai.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_GhiLai.BackColor = System.Drawing.Color.Moccasin;
            this.btn_GhiLai.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_GhiLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_GhiLai.Location = new System.Drawing.Point(584, 328);
            this.btn_GhiLai.Name = "btn_GhiLai";
            this.btn_GhiLai.Size = new System.Drawing.Size(87, 39);
            this.btn_GhiLai.TabIndex = 41;
            this.btn_GhiLai.Text = "Ghi Lại";
            this.btn_GhiLai.UseVisualStyleBackColor = false;
            this.btn_GhiLai.Click += new System.EventHandler(this.btn_GhiLai_Click);
            // 
            // btn_close
            // 
            this.btn_close.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_close.BackColor = System.Drawing.Color.Moccasin;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_close.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.Location = new System.Drawing.Point(714, 328);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(87, 39);
            this.btn_close.TabIndex = 42;
            this.btn_close.Text = "Thoát";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.Controls.Add(this.groupBox7);
            this.groupBox5.Controls.Add(this.groupBox6);
            this.groupBox5.Controls.Add(this.btn_Tim);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(655, 74);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(238, 244);
            this.groupBox5.TabIndex = 43;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Tìm Kiếm";
            // 
            // groupBox7
            // 
            this.groupBox7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox7.Controls.Add(this.txt_Tim);
            this.groupBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox7.Location = new System.Drawing.Point(16, 93);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(207, 55);
            this.groupBox7.TabIndex = 46;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Nhập nội dung cần tìm";
            // 
            // txt_Tim
            // 
            this.txt_Tim.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txt_Tim.BackColor = System.Drawing.Color.White;
            this.txt_Tim.Location = new System.Drawing.Point(6, 21);
            this.txt_Tim.Name = "txt_Tim";
            this.txt_Tim.Size = new System.Drawing.Size(195, 22);
            this.txt_Tim.TabIndex = 25;
            // 
            // groupBox6
            // 
            this.groupBox6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox6.Controls.Add(this.rad_MaSach);
            this.groupBox6.Controls.Add(this.rad_MaDocGia);
            this.groupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox6.Location = new System.Drawing.Point(16, 24);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(207, 55);
            this.groupBox6.TabIndex = 45;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Tìm theo";
            // 
            // rad_MaSach
            // 
            this.rad_MaSach.AutoSize = true;
            this.rad_MaSach.BackColor = System.Drawing.Color.Transparent;
            this.rad_MaSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rad_MaSach.Location = new System.Drawing.Point(123, 25);
            this.rad_MaSach.Name = "rad_MaSach";
            this.rad_MaSach.Size = new System.Drawing.Size(78, 20);
            this.rad_MaSach.TabIndex = 35;
            this.rad_MaSach.TabStop = true;
            this.rad_MaSach.Text = "Mã Sách";
            this.rad_MaSach.UseVisualStyleBackColor = false;
            // 
            // rad_MaDocGia
            // 
            this.rad_MaDocGia.AutoSize = true;
            this.rad_MaDocGia.BackColor = System.Drawing.Color.Transparent;
            this.rad_MaDocGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rad_MaDocGia.Location = new System.Drawing.Point(6, 25);
            this.rad_MaDocGia.Name = "rad_MaDocGia";
            this.rad_MaDocGia.Size = new System.Drawing.Size(95, 20);
            this.rad_MaDocGia.TabIndex = 36;
            this.rad_MaDocGia.TabStop = true;
            this.rad_MaDocGia.Text = "Mã Độc Giả";
            this.rad_MaDocGia.UseVisualStyleBackColor = false;
            // 
            // btn_Tim
            // 
            this.btn_Tim.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_Tim.BackColor = System.Drawing.Color.Moccasin;
            this.btn_Tim.BackgroundImage = global::QLThuVien_Form.Properties.Resources.search;
            this.btn_Tim.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_Tim.Location = new System.Drawing.Point(37, 174);
            this.btn_Tim.Name = "btn_Tim";
            this.btn_Tim.Size = new System.Drawing.Size(168, 44);
            this.btn_Tim.TabIndex = 24;
            this.btn_Tim.UseVisualStyleBackColor = false;
            this.btn_Tim.Click += new System.EventHandler(this.btn_Tim_Click);
            // 
            // frm_QLPhieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(989, 611);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.btn_close);
            this.Controls.Add(this.btn_GhiLai);
            this.Controls.Add(this.btn_GiaHan);
            this.Controls.Add(this.btn_Tra);
            this.Controls.Add(this.btn_Muon);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label12);
            this.Name = "frm_QLPhieu";
            this.Text = "PhieuMuon";
            this.Load += new System.EventHandler(this.frm_QLPhieu_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUD_SoLuong)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsPhieuMuonTra)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgv_dsPhieuMuonTra;
        private System.Windows.Forms.ComboBox cb_TenSach;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_MaDocGia;
        private System.Windows.Forms.DateTimePicker dtp_NgayMuon;
        private System.Windows.Forms.DateTimePicker dtp_NgayTra;
        private System.Windows.Forms.NumericUpDown numUD_SoLuong;
        private System.Windows.Forms.Button btn_Muon;
        private System.Windows.Forms.Button btn_Tra;
        private System.Windows.Forms.Button btn_GiaHan;
        private System.Windows.Forms.Button btn_GhiLai;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btn_Tim;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.RadioButton rad_MaSach;
        private System.Windows.Forms.RadioButton rad_MaDocGia;
        private System.Windows.Forms.TextBox txt_Tim;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaPhieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaDocGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrangThai;
        private System.Windows.Forms.TextBox txt_MaPhieu;
        private System.Windows.Forms.Label label11;
    }
}