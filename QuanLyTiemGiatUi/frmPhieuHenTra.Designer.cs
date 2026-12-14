namespace QuanLyTiemGiatUi
{
    partial class frmPhieuHenTra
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
            ppcPhieu = new PrintPreviewControl();
            pnlNut = new Panel();
            btnDong = new Button();
            btnIn = new Button();
            pnlNut.SuspendLayout();
            SuspendLayout();
            // 
            // ppcPhieu
            // 
            ppcPhieu.AutoZoom = false;
            ppcPhieu.BackColor = Color.FromArgb(127, 135, 145);
            ppcPhieu.Dock = DockStyle.Fill;
            ppcPhieu.Location = new Point(0, 0);
            ppcPhieu.Name = "ppcPhieu";
            ppcPhieu.Size = new Size(460, 548);
            ppcPhieu.TabIndex = 0;
            ppcPhieu.Zoom = 1.2D;
            // 
            // pnlNut
            // 
            pnlNut.Controls.Add(btnDong);
            pnlNut.Controls.Add(btnIn);
            pnlNut.Dock = DockStyle.Bottom;
            pnlNut.Location = new Point(0, 548);
            pnlNut.Name = "pnlNut";
            pnlNut.Size = new Size(460, 52);
            pnlNut.TabIndex = 1;
            // 
            // btnDong
            // 
            btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDong.Location = new Point(363, 10);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(85, 32);
            btnDong.TabIndex = 1;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // btnIn
            // 
            btnIn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnIn.BackColor = Color.FromArgb(11, 92, 173);
            btnIn.FlatAppearance.BorderColor = Color.FromArgb(8, 74, 140);
            btnIn.FlatStyle = FlatStyle.Flat;
            btnIn.ForeColor = Color.White;
            btnIn.Location = new Point(270, 10);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(85, 32);
            btnIn.TabIndex = 0;
            btnIn.Text = "In";
            btnIn.UseVisualStyleBackColor = false;
            btnIn.Click += btnIn_Click;
            // 
            // frmPhieuHenTra
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnDong;
            ClientSize = new Size(460, 600);
            Controls.Add(ppcPhieu);
            Controls.Add(pnlNut);
            Name = "frmPhieuHenTra";
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmPhieuHenTra - Xem trước phiếu";
            Load += frmPhieuHenTra_Load;
            pnlNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PrintPreviewControl ppcPhieu;
        private Panel pnlNut;
        private Button btnDong;
        private Button btnIn;
    }
}