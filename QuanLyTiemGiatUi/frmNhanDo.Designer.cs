namespace QuanLyTiemGiatUi
{
    partial class frmNhanDo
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
            groupBox1 = new GroupBox();
            btnTimKhach = new Button();
            txtDiaChi = new TextBox();
            label3 = new Label();
            txtTenKH = new TextBox();
            txtSDT = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            nudSoLuong = new NumericUpDown();
            btnThemMon = new Button();
            txtGhiChuMon = new TextBox();
            txtTenMon = new TextBox();
            cboDichVu = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            groupBox3 = new GroupBox();
            dtpHenTra = new DateTimePicker();
            label8 = new Label();
            rdoNhanh = new RadioButton();
            rdoThuong = new RadioButton();
            groupBox4 = new GroupBox();
            label19 = new Label();
            txtTienCoc = new TextBox();
            label18 = new Label();
            txtGiamGia = new TextBox();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            lblGiamGia = new Label();
            lblPhuThu = new Label();
            lblTamTinh = new Label();
            dgvChiTiet = new DataGridView();
            btnLuuIn = new Button();
            btnHuy = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnTimKhach);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTenKH);
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(567, 109);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Khách hàng";
            // 
            // btnTimKhach
            // 
            btnTimKhach.Location = new Point(477, 28);
            btnTimKhach.Name = "btnTimKhach";
            btnTimKhach.Size = new Size(84, 29);
            btnTimKhach.TabIndex = 6;
            btnTimKhach.Text = "Tìm";
            btnTimKhach.UseVisualStyleBackColor = true;
            btnTimKhach.Click += btnTimKhach_Click;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(351, 72);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(210, 27);
            txtDiaChi.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(290, 75);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 4;
            label3.Text = "Địa chỉ";
            // 
            // txtTenKH
            // 
            txtTenKH.Location = new Point(77, 72);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(196, 27);
            txtTenKH.TabIndex = 3;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(77, 30);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(394, 27);
            txtSDT.TabIndex = 2;
            txtSDT.TextChanged += txtSDT_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 75);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên KH";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 33);
            label1.Name = "label1";
            label1.Size = new Size(36, 20);
            label1.TabIndex = 0;
            label1.Text = "SĐT";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(nudSoLuong);
            groupBox2.Controls.Add(btnThemMon);
            groupBox2.Controls.Add(txtGhiChuMon);
            groupBox2.Controls.Add(txtTenMon);
            groupBox2.Controls.Add(cboDichVu);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(12, 146);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(567, 109);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thêm món";
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(77, 74);
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(176, 27);
            nudSoLuong.TabIndex = 0;
            // 
            // btnThemMon
            // 
            btnThemMon.Location = new Point(486, 67);
            btnThemMon.Name = "btnThemMon";
            btnThemMon.Size = new Size(75, 29);
            btnThemMon.TabIndex = 15;
            btnThemMon.Text = "Thêm";
            btnThemMon.UseVisualStyleBackColor = true;
            btnThemMon.Click += btnThemMon_Click;
            // 
            // txtGhiChuMon
            // 
            txtGhiChuMon.Location = new Point(323, 69);
            txtGhiChuMon.Name = "txtGhiChuMon";
            txtGhiChuMon.Size = new Size(157, 27);
            txtGhiChuMon.TabIndex = 14;
            txtGhiChuMon.KeyDown += txtGhiChuMon_KeyDown;
            // 
            // txtTenMon
            // 
            txtTenMon.Location = new Point(362, 20);
            txtTenMon.Name = "txtTenMon";
            txtTenMon.Size = new Size(199, 27);
            txtTenMon.TabIndex = 13;
            // 
            // cboDichVu
            // 
            cboDichVu.FormattingEnabled = true;
            cboDichVu.Location = new Point(77, 23);
            cboDichVu.Name = "cboDichVu";
            cboDichVu.Size = new Size(196, 28);
            cboDichVu.TabIndex = 11;
            cboDichVu.SelectedIndexChanged += cboDichVu_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(259, 76);
            label7.Name = "label7";
            label7.Size = new Size(58, 20);
            label7.TabIndex = 10;
            label7.Text = "Ghi chú";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(290, 23);
            label6.Name = "label6";
            label6.Size = new Size(66, 20);
            label6.TabIndex = 9;
            label6.Text = "Tên món";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 76);
            label5.Name = "label5";
            label5.Size = new Size(56, 20);
            label5.TabIndex = 8;
            label5.Text = "SL / Kg";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 23);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 7;
            label4.Text = "Dịch vụ";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dtpHenTra);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(rdoNhanh);
            groupBox3.Controls.Add(rdoThuong);
            groupBox3.Location = new Point(599, 21);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(352, 118);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Loại giặt";
            // 
            // dtpHenTra
            // 
            dtpHenTra.CustomFormat = " dd/MM/yyyy HH:mm";
            dtpHenTra.Format = DateTimePickerFormat.Custom;
            dtpHenTra.Location = new Point(84, 75);
            dtpHenTra.Name = "dtpHenTra";
            dtpHenTra.Size = new Size(250, 27);
            dtpHenTra.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 80);
            label8.Name = "label8";
            label8.Size = new Size(58, 20);
            label8.TabIndex = 18;
            label8.Text = "Hẹn trả";
            // 
            // rdoNhanh
            // 
            rdoNhanh.AutoSize = true;
            rdoNhanh.Location = new Point(160, 35);
            rdoNhanh.Name = "rdoNhanh";
            rdoNhanh.Size = new Size(122, 24);
            rdoNhanh.TabIndex = 17;
            rdoNhanh.TabStop = true;
            rdoNhanh.Text = "Nhanh(Gấp 2)";
            rdoNhanh.UseVisualStyleBackColor = true;
            rdoNhanh.CheckedChanged += rdoNhanh_CheckedChanged;
            // 
            // rdoThuong
            // 
            rdoThuong.AutoSize = true;
            rdoThuong.Location = new Point(20, 35);
            rdoThuong.Name = "rdoThuong";
            rdoThuong.Size = new Size(81, 24);
            rdoThuong.TabIndex = 16;
            rdoThuong.TabStop = true;
            rdoThuong.Text = "Thường";
            rdoThuong.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label19);
            groupBox4.Controls.Add(txtTienCoc);
            groupBox4.Controls.Add(label18);
            groupBox4.Controls.Add(txtGiamGia);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(lblGiamGia);
            groupBox4.Controls.Add(lblPhuThu);
            groupBox4.Controls.Add(lblTamTinh);
            groupBox4.Location = new Point(599, 156);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(352, 238);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Thanh toán";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(276, 215);
            label19.Name = "label19";
            label19.Size = new Size(17, 20);
            label19.TabIndex = 30;
            label19.Text = "0";
            // 
            // txtTienCoc
            // 
            txtTienCoc.Location = new Point(103, 172);
            txtTienCoc.Name = "txtTienCoc";
            txtTienCoc.Size = new Size(231, 27);
            txtTienCoc.TabIndex = 29;
            txtTienCoc.Text = "0";
            txtTienCoc.TextAlign = HorizontalAlignment.Right;
            txtTienCoc.TextChanged += txtTienCoc_TextChanged;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label18.Location = new Point(232, 125);
            label18.Name = "label18";
            label18.Size = new Size(27, 31);
            label18.TabIndex = 28;
            label18.Text = "0";
            // 
            // txtGiamGia
            // 
            txtGiamGia.Location = new Point(103, 92);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.Size = new Size(231, 27);
            txtGiamGia.TabIndex = 27;
            txtGiamGia.Text = "0";
            txtGiamGia.TextAlign = HorizontalAlignment.Right;
            txtGiamGia.TextChanged += txtGiamGia_TextChanged;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(276, 57);
            label16.Name = "label16";
            label16.Size = new Size(17, 20);
            label16.TabIndex = 26;
            label16.Text = "0";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(276, 23);
            label15.Name = "label15";
            label15.Size = new Size(17, 20);
            label15.TabIndex = 20;
            label15.Text = "0";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(27, 215);
            label14.Name = "label14";
            label14.Size = new Size(55, 20);
            label14.TabIndex = 25;
            label14.Text = "Còn lại";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(23, 175);
            label13.Name = "label13";
            label13.Size = new Size(64, 20);
            label13.TabIndex = 24;
            label13.Text = "Tiền cọc";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label12.Location = new Point(20, 125);
            label12.Name = "label12";
            label12.Size = new Size(117, 31);
            label12.TabIndex = 23;
            label12.Text = "Tổng tiền";
            // 
            // lblGiamGia
            // 
            lblGiamGia.AutoSize = true;
            lblGiamGia.Location = new Point(20, 96);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Size = new Size(69, 20);
            lblGiamGia.TabIndex = 22;
            lblGiamGia.Text = "Giảm giá";
            // 
            // lblPhuThu
            // 
            lblPhuThu.AutoSize = true;
            lblPhuThu.Location = new Point(20, 57);
            lblPhuThu.Name = "lblPhuThu";
            lblPhuThu.Size = new Size(62, 20);
            lblPhuThu.TabIndex = 21;
            lblPhuThu.Text = "Phụ thu ";
            // 
            // lblTamTinh
            // 
            lblTamTinh.AutoSize = true;
            lblTamTinh.Location = new Point(20, 23);
            lblTamTinh.Name = "lblTamTinh";
            lblTamTinh.Size = new Size(67, 20);
            lblTamTinh.TabIndex = 20;
            lblTamTinh.Text = "Tạm tính";
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTiet.Location = new Point(12, 271);
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.KeyDown += dgvChiTiet_KeyDown;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.Size = new Size(567, 244);
            dgvChiTiet.TabIndex = 16;
            // 
            // btnLuuIn
            // 
            btnLuuIn.BackColor = Color.FromArgb(0, 192, 0);
            btnLuuIn.FlatStyle = FlatStyle.Flat;
            btnLuuIn.ForeColor = SystemColors.Window;
            btnLuuIn.Location = new Point(599, 417);
            btnLuuIn.Name = "btnLuuIn";
            btnLuuIn.Size = new Size(352, 46);
            btnLuuIn.TabIndex = 17;
            btnLuuIn.Text = "Lưu && In phiếu";
            btnLuuIn.UseVisualStyleBackColor = false;
            btnLuuIn.Click += btnLuuIn_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.Yellow;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Location = new Point(599, 469);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(352, 46);
            btnHuy.TabIndex = 18;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // frmNhanDo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 527);
            Controls.Add(btnHuy);
            Controls.Add(btnLuuIn);
            Controls.Add(dgvChiTiet);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmNhanDo";
            Text = "frmNhanDo";
            Load += frmNhanDo_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private TextBox txtTenKH;
        private TextBox txtSDT;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button btnTimKhach;
        private TextBox txtDiaChi;
        private ComboBox cboDichVu;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Button btnThemMon;
        private TextBox txtGhiChuMon;
        private TextBox txtTenMon;
        private DataGridView dgvChiTiet;
        private Button btnLuuIn;
        private Button btnHuy;
        private NumericUpDown nudSoLuong;
        private DateTimePicker dtpHenTra;
        private Label label8;
        private RadioButton rdoNhanh;
        private RadioButton rdoThuong;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label lblGiamGia;
        private Label lblPhuThu;
        private Label lblTamTinh;
        private Label label18;
        private TextBox txtGiamGia;
        private Label label16;
        private Label label15;
        private Label label19;
        private TextBox txtTienCoc;
    }
}