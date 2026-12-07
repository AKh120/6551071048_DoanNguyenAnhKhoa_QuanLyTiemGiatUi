namespace QuanLyTiemGiatUi
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // ===== MENU =====
        private void nhậnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Sau này mở frmNhanDo ở đây
        }

        private void quảnLýĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Sau này mở frmQuanLyDon ở đây
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Sau này mở frmKhachHang ở đây
        }

        private void bảngGiáToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Sau này mở frmBangGia ở đây
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ===== NÚT LỚN (dùng lại hàm của menu, không viết code hai lần) =====
        private void button1_Click(object sender, EventArgs e)
        {
            nhậnToolStripMenuItem_Click(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            quảnLýĐơnToolStripMenuItem_Click(sender, e);
        }
    }
}