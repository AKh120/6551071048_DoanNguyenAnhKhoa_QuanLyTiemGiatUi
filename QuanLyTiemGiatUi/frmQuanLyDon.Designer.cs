namespace QuanLyTiemGiatUi
{
    partial class frmQuanLyDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpLoc = new GroupBox();
            label1 = new Label();
            cboTrangThai = new ComboBox();
            label2 = new Label();
            dtpTuNgay = new DateTimePicker();
            label3 = new Label();
            txtTim = new TextBox();
            btnTim = new Button();
            btnLamMoi = new Button();
            dgvDon = new DataGridView();
            btnDoiTrangThai = new Button();
            btnTraDo = new Button();
            btnInLai = new Button();
            btnHuyDon = new Button();
            lblTong = new Label();
            grpLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDon).BeginInit();
            SuspendLayout();
            // 
            // grpLoc
            // 
            grpLoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpLoc.Controls.Add(label1);
            grpLoc.Controls.Add(cboTrangThai);
            grpLoc.Controls.Add(label2);
            grpLoc.Controls.Add(dtpTuNgay);
            grpLoc.Controls.Add(label3);
            grpLoc.Controls.Add(txtTim);
            grpLoc.Controls.Add(btnTim);
            grpLoc.Controls.Add(btnLamMoi);
            grpLoc.Location = new Point(12, 12);
            grpLoc.Name = "grpLoc";
            grpLoc.Size = new Size(976, 62);
            grpLoc.TabIndex = 0;
            grpLoc.TabStop = false;
            grpLoc.Text = "Bộ lọc";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 28);
            label1.Name = "label1";
            label1.Text = "Trạng thái";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(84, 24);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(150, 23);
            cboTrangThai.TabIndex = 0;
            cboTrangThai.SelectionChangeCommitted += cboTrangThai_SelectionChangeCommitted;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(254, 28);
            label2.Name = "label2";
            label2.Text = "Từ ngày";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Checked = false;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(314, 24);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.ShowCheckBox = true;
            dtpTuNgay.Size = new Size(140, 23);
            dtpTuNgay.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(474, 28);
            label3.Name = "label3";
            label3.Text = "SĐT / Mã phiếu";
            // 
            // txtTim
            // 
            txtTim.Location = new Point(580, 24);
            txtTim.Name = "txtTim";
            txtTim.Size = new Size(200, 23);
            txtTim.TabIndex = 2;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(792, 22);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(80, 28);
            btnTim.TabIndex = 3;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(880, 22);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(80, 28);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvDon
            // 
            dgvDon.AllowUserToAddRows = false;
            dgvDon.AllowUserToDeleteRows = false;
            dgvDon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDon.BackgroundColor = Color.White;
            dgvDon.Location = new Point(12, 82);
            dgvDon.MultiSelect = false;
            dgvDon.Name = "dgvDon";
            dgvDon.ReadOnly = true;
            dgvDon.RowHeadersVisible = false;
            dgvDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDon.Size = new Size(976, 386);
            dgvDon.TabIndex = 1;
            dgvDon.CellDoubleClick += dgvDon_CellDoubleClick;
            dgvDon.DataBindingComplete += dgvDon_DataBindingComplete;
            // 
            // btnDoiTrangThai
            // 
            btnDoiTrangThai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDoiTrangThai.BackColor = Color.FromArgb(11, 92, 173);
            btnDoiTrangThai.FlatAppearance.BorderColor = Color.FromArgb(8, 74, 140);
            btnDoiTrangThai.FlatStyle = FlatStyle.Flat;
            btnDoiTrangThai.ForeColor = Color.White;
            btnDoiTrangThai.Location = new Point(12, 480);
            btnDoiTrangThai.Name = "btnDoiTrangThai";
            btnDoiTrangThai.Size = new Size(150, 34);
            btnDoiTrangThai.TabIndex = 2;
            btnDoiTrangThai.Text = "Đổi trạng thái";
            btnDoiTrangThai.UseVisualStyleBackColor = false;
            btnDoiTrangThai.Click += btnDoiTrangThai_Click;
            // 
            // btnTraDo
            // 
            btnTraDo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTraDo.Location = new Point(170, 480);
            btnTraDo.Name = "btnTraDo";
            btnTraDo.Size = new Size(190, 34);
            btnTraDo.TabIndex = 3;
            btnTraDo.Text = "Trả đồ && thanh toán";
            btnTraDo.UseVisualStyleBackColor = true;
            btnTraDo.Click += btnTraDo_Click;
            // 
            // btnInLai
            // 
            btnInLai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnInLai.Location = new Point(368, 480);
            btnInLai.Name = "btnInLai";
            btnInLai.Size = new Size(120, 34);
            btnInLai.TabIndex = 4;
            btnInLai.Text = "In lại phiếu";
            btnInLai.UseVisualStyleBackColor = true;
            btnInLai.Click += btnInLai_Click;
            // 
            // btnHuyDon
            // 
            btnHuyDon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnHuyDon.Location = new Point(496, 480);
            btnHuyDon.Name = "btnHuyDon";
            btnHuyDon.Size = new Size(110, 34);
            btnHuyDon.TabIndex = 5;
            btnHuyDon.Text = "Hủy đơn";
            btnHuyDon.UseVisualStyleBackColor = true;
            btnHuyDon.Click += btnHuyDon_Click;
            // 
            // lblTong
            // 
            lblTong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTong.Location = new Point(628, 488);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(360, 20);
            lblTong.Text = "Tổng: 0 đơn";
            lblTong.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmQuanLyDon
            // 
            AcceptButton = btnTim;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 530);
            Controls.Add(grpLoc);
            Controls.Add(dgvDon);
            Controls.Add(btnDoiTrangThai);
            Controls.Add(btnTraDo);
            Controls.Add(btnInLai);
            Controls.Add(btnHuyDon);
            Controls.Add(lblTong);
            MinimumSize = new Size(1016, 569);
            Name = "frmQuanLyDon";
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmQuanLyDon - Quản lý đơn";
            Load += frmQuanLyDon_Load;
            grpLoc.ResumeLayout(false);
            grpLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpLoc;
        private Label label1;
        private ComboBox cboTrangThai;
        private Label label2;
        private DateTimePicker dtpTuNgay;
        private Label label3;
        private TextBox txtTim;
        private Button btnTim;
        private Button btnLamMoi;
        private DataGridView dgvDon;
        private Button btnDoiTrangThai;
        private Button btnTraDo;
        private Button btnInLai;
        private Button btnHuyDon;
        private Label lblTong;
    }
}