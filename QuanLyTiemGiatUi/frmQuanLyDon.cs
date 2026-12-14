using QuanLyTiemGiatUi.DAL;
using System.Data;
using System.Globalization;
using System.Text;

namespace QuanLyTiemGiatUi
{
    public partial class frmQuanLyDon : Form
    {
        // Thứ tự khớp với cột TrangThai trong bảng DonHang: 0, 1, 2, 3, 4, 5
        private static readonly string[] TenTrangThai =
            { "Đã nhận", "Đang giặt", "Đang sấy/ủi", "Đã xong", "Đã trả", "Hủy" };

        private readonly CultureInfo vn = new("vi-VN");
        private readonly ContextMenuStrip menuTrangThai = new();
        private int maDonCanChon = 0;   // giữ lại dòng đang chọn sau khi tải lại danh sách

        public frmQuanLyDon()
        {
            InitializeComponent();
        }

        private void frmQuanLyDon_Load(object sender, EventArgs e)
        {
            // Mục 0 = Tất cả, mục 1..6 = trạng thái 0..5, mục 7 = Quá hạn
            cboTrangThai.Items.Add("Tất cả");
            cboTrangThai.Items.AddRange(TenTrangThai);
            cboTrangThai.Items.Add("Quá hạn");
            cboTrangThai.SelectedIndex = 0;

            TaiDanhSach();
        }

        // ===== TẢI DANH SÁCH (có lọc) =====
        private void TaiDanhSach()
        {
            maDonCanChon = DonDangChon() is DataRowView cu ? Convert.ToInt32(cu["MaDon"]) : 0;

            var sql = new StringBuilder(
                @"SELECT d.MaDon, d.MaPhieu, k.TenKH, k.SDT, d.NgayNhan, d.NgayHenTra,
                         CASE d.LoaiGiat WHEN 1 THEN N'Nhanh' ELSE N'Thường' END AS Loai,
                         d.TongTien,
                         CASE WHEN d.TrangThai = 5 THEN 0 ELSE d.TongTien - d.TienCoc END AS ConLai,
                         d.TrangThai,
                         CASE WHEN d.TrangThai IN (0, 1, 2, 3) AND d.NgayHenTra < GETDATE()
                              THEN 1 ELSE 0 END AS QuaHan
                  FROM DonHang d
                  JOIN KhachHang k ON k.MaKH = d.MaKH
                  WHERE 1 = 1");
            var p = new Dictionary<string, object>();

            int muc = cboTrangThai.SelectedIndex;
            if (muc >= 1 && muc <= 6)
            {
                sql.Append(" AND d.TrangThai = @tt");
                p["@tt"] = muc - 1;
            }
            else if (muc == 7)
            {
                sql.Append(" AND d.TrangThai IN (0, 1, 2, 3) AND d.NgayHenTra < GETDATE()");
            }

            if (dtpTuNgay.Checked)
            {
                sql.Append(" AND d.NgayNhan >= @tu");
                p["@tu"] = dtpTuNgay.Value.Date;
            }

            string tuKhoa = txtTim.Text.Trim();
            if (tuKhoa != "")
            {
                sql.Append(" AND (k.SDT LIKE @k OR d.MaPhieu LIKE @k OR k.TenKH LIKE @k)");
                p["@k"] = "%" + tuKhoa + "%";
            }

            sql.Append(" ORDER BY d.MaDon DESC");

            DataTable dt = DataProvider.ExecuteQuery(sql.ToString(), p);

            // Cột chữ hiển thị trạng thái (kèm "Quá hạn" nếu cần)
            dt.Columns.Add("TrangThaiText", typeof(string));
            foreach (DataRow r in dt.Rows)
            {
                string chu = TenTrangThai[Convert.ToInt32(r["TrangThai"])];
                if (Convert.ToInt32(r["QuaHan"]) == 1) chu += " - Quá hạn";
                r["TrangThaiText"] = chu;
            }

            dgvDon.DataSource = dt;

            dgvDon.Columns["MaDon"]!.Visible = false;
            dgvDon.Columns["TrangThai"]!.Visible = false;
            dgvDon.Columns["QuaHan"]!.Visible = false;

            dgvDon.Columns["MaPhieu"]!.HeaderText = "Mã phiếu";
            dgvDon.Columns["TenKH"]!.HeaderText = "Khách hàng";
            dgvDon.Columns["SDT"]!.HeaderText = "SĐT";
            dgvDon.Columns["NgayNhan"]!.HeaderText = "Ngày nhận";
            dgvDon.Columns["NgayHenTra"]!.HeaderText = "Hẹn trả";
            dgvDon.Columns["Loai"]!.HeaderText = "Loại";
            dgvDon.Columns["TongTien"]!.HeaderText = "Tổng tiền";
            dgvDon.Columns["ConLai"]!.HeaderText = "Còn lại";
            dgvDon.Columns["TrangThaiText"]!.HeaderText = "Trạng thái";

            dgvDon.Columns["NgayNhan"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvDon.Columns["NgayHenTra"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            foreach (string cot in new[] { "TongTien", "ConLai" })
            {
                dgvDon.Columns[cot]!.DefaultCellStyle.Format = "N0";
                dgvDon.Columns[cot]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            int soQuaHan = dt.Select("QuaHan = 1").Length;
            lblTong.Text = $"Tổng: {dt.Rows.Count} đơn - {soQuaHan} đơn quá hạn";
        }

        // Tô màu sau khi lưới đã nạp xong dữ liệu (cũng chạy lại khi bấm sắp xếp cột)
        private void dgvDon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvDon.Rows)
            {
                if (row.DataBoundItem is not DataRowView drv) continue;

                int tt = Convert.ToInt32(drv["TrangThai"]);
                bool quaHan = Convert.ToInt32(drv["QuaHan"]) == 1;

                Color mau = tt switch
                {
                    0 => Color.FromArgb(227, 237, 250),   // Đã nhận
                    1 => Color.FromArgb(255, 244, 214),   // Đang giặt
                    2 => Color.FromArgb(253, 233, 214),   // Đang sấy/ủi
                    3 => Color.FromArgb(223, 243, 227),   // Đã xong
                    4 => Color.FromArgb(232, 232, 232),   // Đã trả
                    _ => Color.FromArgb(240, 240, 240)    // Hủy
                };

                if (quaHan)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(253, 236, 236);
                    mau = Color.FromArgb(246, 201, 201);
                }
                if (tt == 5) row.DefaultCellStyle.ForeColor = Color.Gray;

                row.Cells["TrangThaiText"].Style.BackColor = mau;
                row.Cells["TrangThaiText"].Style.ForeColor = tt == 5 ? Color.Gray : Color.Black;
            }

            // Chọn lại đúng đơn đang chọn trước khi tải lại
            if (maDonCanChon > 0)
            {
                foreach (DataGridViewRow row in dgvDon.Rows)
                {
                    if (row.DataBoundItem is DataRowView drv && Convert.ToInt32(drv["MaDon"]) == maDonCanChon)
                    {
                        dgvDon.CurrentCell = row.Cells["MaPhieu"];
                        break;
                    }
                }
                maDonCanChon = 0;
            }
        }

        private DataRowView? DonDangChon()
        {
            return dgvDon.CurrentRow?.DataBoundItem as DataRowView;
        }

        // ===== LỌC =====
        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void cboTrangThai_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // SelectionChangeCommitted chạy trước khi SelectedIndex cập nhật, nên đợi một nhịp
            BeginInvoke(new Action(TaiDanhSach));
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboTrangThai.SelectedIndex = 0;
            dtpTuNgay.Checked = false;
            txtTim.Clear();
            TaiDanhSach();
        }

        // ===== ĐỔI TRẠNG THÁI =====
        private void btnDoiTrangThai_Click(object sender, EventArgs e)
        {
            if (DonDangChon() is not DataRowView don)
            {
                MessageBox.Show("Vui lòng chọn một đơn trong danh sách.");
                return;
            }

            int maDon = Convert.ToInt32(don["MaDon"]);
            int tt = Convert.ToInt32(don["TrangThai"]);
            if (tt >= 4)
            {
                MessageBox.Show("Đơn đã trả hoặc đã hủy nên không đổi trạng thái được.");
                return;
            }

            // Hiện menu nhỏ ngay dưới nút: Đã nhận, Đang giặt, Đang sấy/ủi, Đã xong
            // ("Đã trả" làm bằng nút Trả đồ, "Hủy" làm bằng nút Hủy đơn)
            menuTrangThai.Items.Clear();
            for (int i = 0; i <= 3; i++)
            {
                int moi = i;
                var item = new ToolStripMenuItem(TenTrangThai[i]) { Checked = (i == tt) };
                item.Click += (s, ev) => DoiTrangThai(maDon, moi);
                menuTrangThai.Items.Add(item);
            }
            menuTrangThai.Show(btnDoiTrangThai, new Point(0, btnDoiTrangThai.Height));
        }

        private void DoiTrangThai(int maDon, int trangThaiMoi)
        {
            DataProvider.ExecuteNonQuery(
                "UPDATE DonHang SET TrangThai = @tt WHERE MaDon = @m AND TrangThai < 4",
                new() { ["@tt"] = trangThaiMoi, ["@m"] = maDon });
            TaiDanhSach();
        }

        // ===== TRẢ ĐỒ & THANH TOÁN =====
        private void btnTraDo_Click(object sender, EventArgs e)
        {
            if (DonDangChon() is not DataRowView don)
            {
                MessageBox.Show("Vui lòng chọn một đơn trong danh sách.");
                return;
            }

            int maDon = Convert.ToInt32(don["MaDon"]);
            int tt = Convert.ToInt32(don["TrangThai"]);
            string maPhieu = don["MaPhieu"].ToString() ?? "";
            string tenKH = don["TenKH"].ToString() ?? "";
            decimal conLai = Convert.ToDecimal(don["ConLai"]);

            if (tt == 4)
            {
                MessageBox.Show("Đơn này đã trả rồi.");
                return;
            }
            if (tt == 5)
            {
                MessageBox.Show("Đơn này đã hủy.");
                return;
            }
            if (tt != 3)
            {
                MessageBox.Show($"Đơn chưa xong (đang ở trạng thái \"{TenTrangThai[tt]}\").\n" +
                    "Hãy đổi sang \"Đã xong\" trước khi trả đồ.", "Chưa thể trả đồ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string hoi = conLai > 0
                ? $"Thu {conLai.ToString("N0", vn)} của khách {tenKH} và trả đồ đơn {maPhieu}?"
                : $"Đơn {maPhieu} đã thanh toán đủ. Xác nhận trả đồ cho khách {tenKH}?";

            if (MessageBox.Show(hoi, "Trả đồ & thanh toán",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            // Thu đủ tiền: đặt tiền cọc = tổng tiền để "Còn lại" về 0
            DataProvider.ExecuteNonQuery(
                @"UPDATE DonHang
                  SET TrangThai = 4, NgayTraThucTe = GETDATE(), TienCoc = TongTien
                  WHERE MaDon = @m AND TrangThai = 3",
                new() { ["@m"] = maDon });

            TaiDanhSach();
        }

        // ===== IN LẠI PHIẾU / XEM PHIẾU =====
        private void btnInLai_Click(object sender, EventArgs e)
        {
            if (DonDangChon() is not DataRowView don)
            {
                MessageBox.Show("Vui lòng chọn một đơn trong danh sách.");
                return;
            }
            MoPhieu(Convert.ToInt32(don["MaDon"]));
        }

        // Bấm đúp một dòng để xem phiếu (gồm cả chi tiết các món)
        private void dgvDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (DonDangChon() is DataRowView don)
                MoPhieu(Convert.ToInt32(don["MaDon"]));
        }

        private void MoPhieu(int maDon)
        {
            using var f = new frmPhieuHenTra(maDon);
            f.ShowDialog(this);
        }

        // ===== HỦY ĐƠN =====
        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            if (DonDangChon() is not DataRowView don)
            {
                MessageBox.Show("Vui lòng chọn một đơn trong danh sách.");
                return;
            }

            int maDon = Convert.ToInt32(don["MaDon"]);
            int tt = Convert.ToInt32(don["TrangThai"]);
            string maPhieu = don["MaPhieu"].ToString() ?? "";

            if (tt == 4)
            {
                MessageBox.Show("Đơn đã trả cho khách nên không thể hủy.");
                return;
            }
            if (tt == 5)
            {
                MessageBox.Show("Đơn này đã hủy rồi.");
                return;
            }

            decimal coc = Convert.ToDecimal(don["TongTien"]) - Convert.ToDecimal(don["ConLai"]);
            string hoi = $"Hủy đơn {maPhieu}?";
            if (coc > 0)
                hoi += $"\nNhớ hoàn lại tiền cọc {coc.ToString("N0", vn)} cho khách.";

            if (MessageBox.Show(hoi, "Hủy đơn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            DataProvider.ExecuteNonQuery(
                "UPDATE DonHang SET TrangThai = 5 WHERE MaDon = @m AND TrangThai < 4",
                new() { ["@m"] = maDon });

            TaiDanhSach();
        }
    }
}