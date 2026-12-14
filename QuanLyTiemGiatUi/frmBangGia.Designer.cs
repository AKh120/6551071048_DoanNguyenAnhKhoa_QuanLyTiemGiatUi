namespace QuanLyTiemGiatUi
{
    partial class frmBangGia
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
            dgvDichVu = new DataGridView();
            txtTenDV = new TextBox();
            cboCachTinh = new ComboBox();
            txtDonGia = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label1 = new Label();
            txtPhuThu = new TextBox();
            btnLuuCauHinh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvDichVu
            // 
            dgvDichVu.AllowUserToAddRows = false;
            dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDichVu.Location = new Point(12, 12);
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.RowHeadersWidth = 62;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.Size = new Size(1056, 324);
            dgvDichVu.TabIndex = 0;
            // 
            // txtTenDV
            // 
            txtTenDV.Location = new Point(19, 30);
            txtTenDV.Name = "txtTenDV";
            txtTenDV.Size = new Size(293, 31);
            txtTenDV.TabIndex = 1;
            // 
            // cboCachTinh
            // 
            cboCachTinh.FormattingEnabled = true;
            cboCachTinh.Location = new Point(335, 28);
            cboCachTinh.Name = "cboCachTinh";
            cboCachTinh.Size = new Size(163, 33);
            cboCachTinh.TabIndex = 3;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(528, 28);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(131, 31);
            txtDonGia.TabIndex = 4;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(685, 24);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(95, 35);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(802, 24);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(95, 35);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(927, 24);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(95, 35);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtTenDV);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(cboCachTinh);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(txtDonGia);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Location = new Point(12, 352);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1056, 75);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dịch vụ";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnLuuCauHinh);
            groupBox2.Controls.Add(txtPhuThu);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(12, 449);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1056, 95);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Cấu hình";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 44);
            label1.Name = "label1";
            label1.Size = new Size(192, 25);
            label1.TabIndex = 0;
            label1.Text = "Phụ thu giặt nhanh (%)";
            // 
            // txtPhuThu
            // 
            txtPhuThu.Location = new Point(217, 44);
            txtPhuThu.Name = "txtPhuThu";
            txtPhuThu.Size = new Size(139, 31);
            txtPhuThu.TabIndex = 1;
            // 
            // btnLuuCauHinh
            // 
            btnLuuCauHinh.BackColor = SystemColors.HotTrack;
            btnLuuCauHinh.FlatStyle = FlatStyle.Flat;
            btnLuuCauHinh.ForeColor = SystemColors.Window;
            btnLuuCauHinh.Location = new Point(386, 37);
            btnLuuCauHinh.Name = "btnLuuCauHinh";
            btnLuuCauHinh.Size = new Size(133, 45);
            btnLuuCauHinh.TabIndex = 2;
            btnLuuCauHinh.Text = "Lưu cấu hình";
            btnLuuCauHinh.UseVisualStyleBackColor = false;
            btnLuuCauHinh.Click += btnLuuCauHinh_Click;
            // 
            // frmBangGia
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1083, 568);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgvDichVu);
            Name = "frmBangGia";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmBangGia";
            Load += frmBangGia_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDichVu;
        private TextBox txtTenDV;
        private ComboBox cboCachTinh;
        private TextBox txtDonGia;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnLuuCauHinh;
        private TextBox txtPhuThu;
        private Label label1;
    }
}