namespace QuanLyTiemGiatUi
{
    partial class frmKhachHang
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
            label1 = new Label();
            txtTim = new TextBox();
            btnTim = new Button();
            dgvKhachHang = new DataGridView();
            groupBox1 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtGhiChu = new TextBox();
            txtDiaChi = new TextBox();
            txtSDT = new TextBox();
            txtTenKH = new TextBox();
            txtMaKH = new TextBox();
            groupBox2 = new GroupBox();
            dgvLichSu = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(34, 20);
            label1.TabIndex = 0;
            label1.Text = "Tìm";
            // 
            // txtTim
            // 
            txtTim.Location = new Point(52, 16);
            txtTim.Name = "txtTim";
            txtTim.Size = new Size(405, 27);
            txtTim.TabIndex = 1;
            txtTim.Text = "Tên hoặc SĐT";
            // 
            // btnTim
            // 
            btnTim.Location = new Point(474, 16);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(70, 27);
            btnTim.TabIndex = 2;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachHang.Location = new Point(12, 49);
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.RowHeadersWidth = 51;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(532, 488);
            dgvKhachHang.TabIndex = 3;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(txtTenKH);
            groupBox1.Controls.Add(txtMaKH);
            groupBox1.Location = new Point(558, 19);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(460, 308);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin khách";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 235);
            label6.Name = "label6";
            label6.Size = new Size(58, 20);
            label6.TabIndex = 12;
            label6.Text = "Ghi chú";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 186);
            label5.Name = "label5";
            label5.Size = new Size(55, 20);
            label5.TabIndex = 11;
            label5.Text = "Địa chỉ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 136);
            label4.Name = "label4";
            label4.Size = new Size(36, 20);
            label4.TabIndex = 10;
            label4.Text = "SĐT";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 83);
            label3.Name = "label3";
            label3.Size = new Size(56, 20);
            label3.TabIndex = 9;
            label3.Text = "Tên KH";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 37);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 6;
            label2.Text = "Mã KH";
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(263, 273);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(69, 29);
            btnLuu.TabIndex = 8;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(178, 273);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(69, 29);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(92, 273);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(69, 29);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(6, 273);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(69, 29);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(92, 228);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(347, 27);
            txtGhiChu.TabIndex = 4;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(92, 179);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(347, 27);
            txtDiaChi.TabIndex = 3;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(92, 129);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(347, 27);
            txtSDT.TabIndex = 2;
            // 
            // txtTenKH
            // 
            txtTenKH.Location = new Point(92, 76);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(347, 27);
            txtTenKH.TabIndex = 1;
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(92, 30);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(347, 27);
            txtMaKH.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvLichSu);
            groupBox2.Location = new Point(558, 341);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(459, 208);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Lịch sử đơn";
            // 
            // dgvLichSu
            // 
            dgvLichSu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSu.Location = new Point(8, 31);
            dgvLichSu.Name = "dgvLichSu";
            dgvLichSu.RowHeadersWidth = 51;
            dgvLichSu.Size = new Size(443, 165);
            dgvLichSu.TabIndex = 0;
            // 
            // frmKhachHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 552);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgvKhachHang);
            Controls.Add(btnTim);
            Controls.Add(txtTim);
            Controls.Add(label1);
            Name = "frmKhachHang";
            Text = "frmKhachHang";
            Load += frmKhachHang_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTim;
        private Button btnTim;
        private DataGridView dgvKhachHang;
        private GroupBox groupBox1;
        private TextBox txtGhiChu;
        private TextBox txtDiaChi;
        private TextBox txtSDT;
        private TextBox txtTenKH;
        private TextBox txtMaKH;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private GroupBox groupBox2;
        private DataGridView dgvLichSu;
    }
}