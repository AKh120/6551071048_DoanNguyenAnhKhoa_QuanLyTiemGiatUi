namespace QuanLyTiemGiatUi
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tsMain = new MenuStrip();
            nhậnToolStripMenuItem = new ToolStripMenuItem();
            quảnLýĐơnToolStripMenuItem = new ToolStripMenuItem();
            kháchHàngToolStripMenuItem = new ToolStripMenuItem();
            bảngGiáToolStripMenuItem = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            pnlHomNay = new Panel();
            label5 = new Label();
            label1 = new Label();
            pnlDangXuLy = new Panel();
            label6 = new Label();
            label2 = new Label();
            pnlChoTra = new Panel();
            label7 = new Label();
            label3 = new Label();
            pnlQuaHan = new Panel();
            label8 = new Label();
            label4 = new Label();
            lblTenTiem = new Label();
            button1 = new Button();
            button2 = new Button();
            tsMain.SuspendLayout();
            pnlHomNay.SuspendLayout();
            pnlDangXuLy.SuspendLayout();
            pnlChoTra.SuspendLayout();
            pnlQuaHan.SuspendLayout();
            SuspendLayout();
            // 
            // tsMain
            // 
            tsMain.ImageScalingSize = new Size(20, 20);
            tsMain.Items.AddRange(new ToolStripItem[] { nhậnToolStripMenuItem, quảnLýĐơnToolStripMenuItem, kháchHàngToolStripMenuItem, bảngGiáToolStripMenuItem, mnuThoat });
            tsMain.Location = new Point(0, 0);
            tsMain.Name = "tsMain";
            tsMain.Size = new Size(1078, 28);
            tsMain.TabIndex = 0;
            tsMain.Text = "menuStrip1";
            // 
            // nhậnToolStripMenuItem
            // 
            nhậnToolStripMenuItem.Name = "nhậnToolStripMenuItem";
            nhậnToolStripMenuItem.Size = new Size(80, 24);
            nhậnToolStripMenuItem.Text = "Nhận đồ";
            nhậnToolStripMenuItem.Click += nhậnToolStripMenuItem_Click;
            // 
            // quảnLýĐơnToolStripMenuItem
            // 
            quảnLýĐơnToolStripMenuItem.Name = "quảnLýĐơnToolStripMenuItem";
            quảnLýĐơnToolStripMenuItem.Size = new Size(103, 24);
            quảnLýĐơnToolStripMenuItem.Text = "Quản lý đơn";
            quảnLýĐơnToolStripMenuItem.Click += this.quảnLýĐơnToolStripMenuItem_Click;
            // 
            // kháchHàngToolStripMenuItem
            // 
            kháchHàngToolStripMenuItem.Name = "kháchHàngToolStripMenuItem";
            kháchHàngToolStripMenuItem.Size = new Size(100, 24);
            kháchHàngToolStripMenuItem.Text = "Khách hàng";
            kháchHàngToolStripMenuItem.Click += this.kháchHàngToolStripMenuItem_Click;
            // 
            // bảngGiáToolStripMenuItem
            // 
            bảngGiáToolStripMenuItem.Name = "bảngGiáToolStripMenuItem";
            bảngGiáToolStripMenuItem.Size = new Size(82, 24);
            bảngGiáToolStripMenuItem.Text = "Bảng giá";
            bảngGiáToolStripMenuItem.Click += this.bảngGiáToolStripMenuItem_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuThoat.ForeColor = Color.Brown;
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(64, 24);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // pnlHomNay
            // 
            pnlHomNay.BorderStyle = BorderStyle.FixedSingle;
            pnlHomNay.Controls.Add(label5);
            pnlHomNay.Controls.Add(label1);
            pnlHomNay.Location = new Point(12, 114);
            pnlHomNay.Name = "pnlHomNay";
            pnlHomNay.Size = new Size(228, 120);
            pnlHomNay.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(15, 34);
            label5.Name = "label5";
            label5.Size = new Size(48, 62);
            label5.TabIndex = 5;
            label5.Text = "?";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 14);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 0;
            label1.Text = "Đơn hôm nay";
            // 
            // pnlDangXuLy
            // 
            pnlDangXuLy.BorderStyle = BorderStyle.FixedSingle;
            pnlDangXuLy.Controls.Add(label6);
            pnlDangXuLy.Controls.Add(label2);
            pnlDangXuLy.Location = new Point(285, 114);
            pnlDangXuLy.Name = "pnlDangXuLy";
            pnlDangXuLy.Size = new Size(228, 120);
            pnlDangXuLy.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Green;
            label6.Location = new Point(13, 34);
            label6.Name = "label6";
            label6.Size = new Size(48, 62);
            label6.TabIndex = 6;
            label6.Text = "?";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(13, 14);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 1;
            label2.Text = "Đang xử lý";
            // 
            // pnlChoTra
            // 
            pnlChoTra.BorderStyle = BorderStyle.FixedSingle;
            pnlChoTra.Controls.Add(label7);
            pnlChoTra.Controls.Add(label3);
            pnlChoTra.Location = new Point(560, 114);
            pnlChoTra.Name = "pnlChoTra";
            pnlChoTra.Size = new Size(228, 120);
            pnlChoTra.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(15, 34);
            label7.Name = "label7";
            label7.Size = new Size(48, 62);
            label7.TabIndex = 7;
            label7.Text = "?";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(15, 14);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 2;
            label3.Text = "Chờ trả khách";
            // 
            // pnlQuaHan
            // 
            pnlQuaHan.BorderStyle = BorderStyle.FixedSingle;
            pnlQuaHan.Controls.Add(label8);
            pnlQuaHan.Controls.Add(label4);
            pnlQuaHan.Location = new Point(839, 114);
            pnlQuaHan.Name = "pnlQuaHan";
            pnlQuaHan.Size = new Size(228, 120);
            pnlQuaHan.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Red;
            label8.Location = new Point(18, 34);
            label8.Name = "label8";
            label8.Size = new Size(48, 62);
            label8.TabIndex = 6;
            label8.Text = "?";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(18, 14);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 3;
            label4.Text = "Quá hạn";
            // 
            // lblTenTiem
            // 
            lblTenTiem.AutoSize = true;
            lblTenTiem.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenTiem.Location = new Point(12, 41);
            lblTenTiem.Name = "lblTenTiem";
            lblTenTiem.Size = new Size(217, 46);
            lblTenTiem.TabIndex = 0;
            lblTenTiem.Text = "Tiệm Giặt Ủi";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.MenuHighlight;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ControlLight;
            button1.Location = new Point(12, 270);
            button1.Name = "button1";
            button1.Size = new Size(228, 43);
            button1.TabIndex = 3;
            button1.Text = "Nhận đồ mới";
            button1.UseVisualStyleBackColor = false;
            button1.Click += this.button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(285, 270);
            button2.Name = "button2";
            button2.Size = new Size(228, 43);
            button2.TabIndex = 4;
            button2.Text = "Quản lý đơn";
            button2.UseVisualStyleBackColor = true;
            button2.Click += this.button2_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 614);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(lblTenTiem);
            Controls.Add(pnlQuaHan);
            Controls.Add(pnlChoTra);
            Controls.Add(pnlDangXuLy);
            Controls.Add(pnlHomNay);
            Controls.Add(tsMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = tsMain;
            Name = "frmMain";
            Load += frmMain_Load;
            Text = "MainForm - Quản lý tiệm giặt ủi";
            tsMain.ResumeLayout(false);
            tsMain.PerformLayout();
            pnlHomNay.ResumeLayout(false);
            pnlHomNay.PerformLayout();
            pnlDangXuLy.ResumeLayout(false);
            pnlDangXuLy.PerformLayout();
            pnlChoTra.ResumeLayout(false);
            pnlChoTra.PerformLayout();
            pnlQuaHan.ResumeLayout(false);
            pnlQuaHan.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip tsMain;
        private ToolStripMenuItem nhậnToolStripMenuItem;
        private ToolStripMenuItem quảnLýĐơnToolStripMenuItem;
        private ToolStripMenuItem kháchHàngToolStripMenuItem;
        private ToolStripMenuItem bảngGiáToolStripMenuItem;
        private ToolStripMenuItem mnuThoat;
        private Panel pnlHomNay;
        private Panel pnlDangXuLy;
        private Panel pnlChoTra;
        private Panel pnlQuaHan;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblTenTiem;
        private Button button1;
        private Button button2;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}