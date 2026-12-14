using QuanLyTiemGiatUi.DAL;

namespace QuanLyTiemGiatUi
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // ===== LOAD FORM: kiểm tra kết nối rồi đếm số liệu 4 ô thống kê =====
        private void frmMain_Load(object sender, EventArgs e)
        {
            if (!DataProvider.KiemTraKetNoi(out string loi))
            {
                MessageBox.Show("Không kết nối được database:\n" + loi, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            TaiThongKe();
        }

        // label5 = Đơn hôm nay, label6 = Đang xử lý, label7 = Chờ trả khách, label8 = Quá hạn
        private void TaiThongKe()
        {
            // Đơn nhận trong hôm nay (không tính đơn đã hủy)
            label5.Text = DemDon(
                "CAST(NgayNhan AS DATE) = CAST(GETDATE() AS DATE) AND TrangThai <> 5");

            // Đang xử lý: Đã nhận, Đang giặt, Đang sấy/ủi
            label6.Text = DemDon("TrangThai IN (0, 1, 2)");

            // Đã xong, chờ khách đến lấy
            label7.Text = DemDon("TrangThai = 3");

            // Chưa trả mà đã quá ngày hẹn
            label8.Text = DemDon("TrangThai IN (0, 1, 2, 3) AND NgayHenTra < GETDATE()");
        }

        private string DemDon(string dieuKien)
        {
            object? kq = DataProvider.ExecuteScalar(
                "SELECT COUNT(*) FROM DonHang WHERE " + dieuKien);
            return Convert.ToInt32(kq).ToString();
        }

        // ===== MENU =====
        private void nhậnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new frmNhanDo();
            f.ShowDialog();
            TaiThongKe();   // đếm lại sau khi tạo đơn
        }

        private void quảnLýĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new frmQuanLyDon();
            f.ShowDialog();
            TaiThongKe();   // đếm lại sau khi đổi trạng thái / trả đồ
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new frmKhachHang();
            f.ShowDialog();
        }

        private void bảngGiáToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new frmBangGia();
            f.ShowDialog();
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