namespace QLThuVien_Form
{
    partial class frm_QLSach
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
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgv_dsSach = new System.Windows.Forms.DataGridView();
            this.MaSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TacGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TheLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NhaXuatBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Sach = new System.Windows.Forms.Button();
            this.btn_TheLoai = new System.Windows.Forms.Button();
            this.btn_TacGia = new System.Windows.Forms.Button();
            this.btn_nxb = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_Tim = new System.Windows.Forms.Button();
            this.txt_tim = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.rad_MaNhaXB = new System.Windows.Forms.RadioButton();
            this.rad_MaTacGia = new System.Windows.Forms.RadioButton();
            this.rad_MaLoai = new System.Windows.Forms.RadioButton();
            this.rad_MaSach = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsSach)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(991, 52);
            this.label2.TabIndex = 8;
            this.label2.Text = "Quản Lý Sách";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.dgv_dsSach);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(45, 279);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(902, 323);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh Sách";
            // 
            // dgv_dsSach
            // 
            this.dgv_dsSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_dsSach.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.dgv_dsSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_dsSach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaSach,
            this.TenSach,
            this.TacGia,
            this.TheLoai,
            this.NhaXuatBan});
            this.dgv_dsSach.Location = new System.Drawing.Point(6, 25);
            this.dgv_dsSach.Name = "dgv_dsSach";
            this.dgv_dsSach.Size = new System.Drawing.Size(890, 289);
            this.dgv_dsSach.TabIndex = 4;
            // 
            // MaSach
            // 
            this.MaSach.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaSach.DataPropertyName = "MaSach";
            this.MaSach.HeaderText = "Mã Sách";
            this.MaSach.Name = "MaSach";
            // 
            // TenSach
            // 
            this.TenSach.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TenSach.DataPropertyName = "TenSach";
            this.TenSach.HeaderText = "Tên Sách";
            this.TenSach.Name = "TenSach";
            // 
            // TacGia
            // 
            this.TacGia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TacGia.DataPropertyName = "MaTacGia";
            this.TacGia.HeaderText = "Tác Giả ";
            this.TacGia.Name = "TacGia";
            // 
            // TheLoai
            // 
            this.TheLoai.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TheLoai.DataPropertyName = "MaTheLoai";
            this.TheLoai.HeaderText = "Thể Loại";
            this.TheLoai.Name = "TheLoai";
            // 
            // NhaXuatBan
            // 
            this.NhaXuatBan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NhaXuatBan.DataPropertyName = "MaNhaXB";
            this.NhaXuatBan.HeaderText = "Nhà Xuất Bản";
            this.NhaXuatBan.Name = "NhaXuatBan";
            // 
            // btn_Sach
            // 
            this.btn_Sach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_Sach.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Sach.Location = new System.Drawing.Point(51, 68);
            this.btn_Sach.Name = "btn_Sach";
            this.btn_Sach.Size = new System.Drawing.Size(159, 70);
            this.btn_Sach.TabIndex = 15;
            this.btn_Sach.Text = "Sách";
            this.btn_Sach.UseVisualStyleBackColor = false;
            this.btn_Sach.Click += new System.EventHandler(this.btn_Sach_Click);
            // 
            // btn_TheLoai
            // 
            this.btn_TheLoai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_TheLoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TheLoai.Location = new System.Drawing.Point(288, 68);
            this.btn_TheLoai.Name = "btn_TheLoai";
            this.btn_TheLoai.Size = new System.Drawing.Size(159, 70);
            this.btn_TheLoai.TabIndex = 16;
            this.btn_TheLoai.Text = "Thể Loại";
            this.btn_TheLoai.UseVisualStyleBackColor = false;
            this.btn_TheLoai.Click += new System.EventHandler(this.btn_TheLoai_Click);
            // 
            // btn_TacGia
            // 
            this.btn_TacGia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_TacGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TacGia.Location = new System.Drawing.Point(537, 68);
            this.btn_TacGia.Name = "btn_TacGia";
            this.btn_TacGia.Size = new System.Drawing.Size(159, 70);
            this.btn_TacGia.TabIndex = 17;
            this.btn_TacGia.Text = "Tác Giả";
            this.btn_TacGia.UseVisualStyleBackColor = false;
            this.btn_TacGia.Click += new System.EventHandler(this.btn_TacGia_Click);
            // 
            // btn_nxb
            // 
            this.btn_nxb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btn_nxb.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_nxb.Location = new System.Drawing.Point(782, 68);
            this.btn_nxb.Name = "btn_nxb";
            this.btn_nxb.Size = new System.Drawing.Size(159, 70);
            this.btn_nxb.TabIndex = 18;
            this.btn_nxb.Text = "NXB";
            this.btn_nxb.UseVisualStyleBackColor = false;
            this.btn_nxb.Click += new System.EventHandler(this.btn_nxb_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.btn_close);
            this.groupBox2.Controls.Add(this.btn_Tim);
            this.groupBox2.Controls.Add(this.txt_tim);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.rad_MaNhaXB);
            this.groupBox2.Controls.Add(this.rad_MaTacGia);
            this.groupBox2.Controls.Add(this.rad_MaLoai);
            this.groupBox2.Controls.Add(this.rad_MaSach);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(88, 164);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(816, 109);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tìm Kiếm";
            // 
            // btn_close
            // 
            this.btn_close.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_close.BackColor = System.Drawing.Color.LightGray;
            this.btn_close.Location = new System.Drawing.Point(646, 67);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(89, 28);
            this.btn_close.TabIndex = 7;
            this.btn_close.Text = "Thoát";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_Tim
            // 
            this.btn_Tim.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_Tim.BackColor = System.Drawing.Color.LightGray;
            this.btn_Tim.Location = new System.Drawing.Point(542, 67);
            this.btn_Tim.Name = "btn_Tim";
            this.btn_Tim.Size = new System.Drawing.Size(89, 28);
            this.btn_Tim.TabIndex = 6;
            this.btn_Tim.Text = "Tìm";
            this.btn_Tim.UseVisualStyleBackColor = false;
            this.btn_Tim.Click += new System.EventHandler(this.btn_Tim_Click);
            // 
            // txt_tim
            // 
            this.txt_tim.Location = new System.Drawing.Point(228, 68);
            this.txt_tim.Name = "txt_tim";
            this.txt_tim.Size = new System.Drawing.Size(292, 26);
            this.txt_tim.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(106, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Nhập nội dung:";
            // 
            // rad_MaNhaXB
            // 
            this.rad_MaNhaXB.AutoSize = true;
            this.rad_MaNhaXB.Location = new System.Drawing.Point(617, 25);
            this.rad_MaNhaXB.Name = "rad_MaNhaXB";
            this.rad_MaNhaXB.Size = new System.Drawing.Size(91, 24);
            this.rad_MaNhaXB.TabIndex = 3;
            this.rad_MaNhaXB.TabStop = true;
            this.rad_MaNhaXB.Text = "Tên NXB";
            this.rad_MaNhaXB.UseVisualStyleBackColor = true;
            // 
            // rad_MaTacGia
            // 
            this.rad_MaTacGia.AutoSize = true;
            this.rad_MaTacGia.Location = new System.Drawing.Point(426, 25);
            this.rad_MaTacGia.Name = "rad_MaTacGia";
            this.rad_MaTacGia.Size = new System.Drawing.Size(113, 24);
            this.rad_MaTacGia.TabIndex = 2;
            this.rad_MaTacGia.TabStop = true;
            this.rad_MaTacGia.Text = "Tên Tác Giả";
            this.rad_MaTacGia.UseVisualStyleBackColor = true;
            // 
            // rad_MaLoai
            // 
            this.rad_MaLoai.AutoSize = true;
            this.rad_MaLoai.Location = new System.Drawing.Point(243, 25);
            this.rad_MaLoai.Name = "rad_MaLoai";
            this.rad_MaLoai.Size = new System.Drawing.Size(88, 24);
            this.rad_MaLoai.TabIndex = 1;
            this.rad_MaLoai.TabStop = true;
            this.rad_MaLoai.Text = "Tên Loại";
            this.rad_MaLoai.UseVisualStyleBackColor = true;
            // 
            // rad_MaSach
            // 
            this.rad_MaSach.AutoSize = true;
            this.rad_MaSach.Location = new System.Drawing.Point(64, 25);
            this.rad_MaSach.Name = "rad_MaSach";
            this.rad_MaSach.Size = new System.Drawing.Size(90, 24);
            this.rad_MaSach.TabIndex = 0;
            this.rad_MaSach.TabStop = true;
            this.rad_MaSach.Text = "Mã Sách";
            this.rad_MaSach.UseVisualStyleBackColor = true;
            // 
            // frm_QLSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(990, 614);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btn_nxb);
            this.Controls.Add(this.btn_TacGia);
            this.Controls.Add(this.btn_TheLoai);
            this.Controls.Add(this.btn_Sach);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Name = "frm_QLSach";
            this.Text = "QLSach";
            this.Load += new System.EventHandler(this.frm_QLSach_Load_1);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dsSach)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgv_dsSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn TacGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn TheLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn NhaXuatBan;
        private System.Windows.Forms.Button btn_Sach;
        private System.Windows.Forms.Button btn_TheLoai;
        private System.Windows.Forms.Button btn_TacGia;
        private System.Windows.Forms.Button btn_nxb;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rad_MaSach;
        private System.Windows.Forms.RadioButton rad_MaNhaXB;
        private System.Windows.Forms.RadioButton rad_MaTacGia;
        private System.Windows.Forms.RadioButton rad_MaLoai;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_tim;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_Tim;
    }
}