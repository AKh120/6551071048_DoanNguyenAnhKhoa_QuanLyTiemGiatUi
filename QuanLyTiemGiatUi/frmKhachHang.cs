using QuanLyTiemGiatUi.DAL;
using System.Text.RegularExpressions;

namespace QuanLyTiemGiatUi
{
    public partial class frmKhachHang : Form
    {
        private int maKHDangChon = 0;

        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            TaiDanhSach("");
        }

        // ===== TẢI DỮ LIỆU =====
        private void TaiDanhSach(string tuKhoa)
        {
            dgvKhachHang.DataSource = DataProvider.ExecuteQuery(
                @"SELECT MaKH, TenKH, SDT, DiaChi, GhiChu
                  FROM KhachHang
                  WHERE TenKH LIKE @k OR SDT LIKE @k
                  ORDER BY TenKH",
                new() { ["@k"] = "%" + tuKhoa + "%" });

            dgvKhachHang.Columns["MaKH"]!.HeaderText = "Mã";
            dgvKhachHang.Columns["TenKH"]!.HeaderText = "Tên khách";
            dgvKhachHang.Columns["SDT"]!.HeaderText = "SĐT";
            dgvKhachHang.Columns["DiaChi"]!.HeaderText = "Địa chỉ";
            dgvKhachHang.Columns["GhiChu"]!.HeaderText = "Ghi chú";
            dgvKhachHang.Columns["MaKH"]!.FillWeight = 30;

            LamMoiForm();
        }

        private void TaiLichSu(int maKH)
        {
            dgvLichSu.DataSource = DataProvider.ExecuteQuery(
                @"SELECT MaPhieu, NgayNhan, TongTien,
                         CASE TrangThai
                             WHEN 0 THEN N'Đã nhận'
                             WHEN 1 THEN N'Đang giặt'
                             WHEN 2 THEN N'Đang sấy/ủi'
                             WHEN 3 THEN N'Đã xong'
                             WHEN 4 THEN N'Đã trả'
                             WHEN 5 THEN N'Hủy'
                         END AS TrangThai
                  FROM DonHang
                  WHERE MaKH = @ma
                  ORDER BY NgayNhan DESC",
                new() { ["@ma"] = maKH });

            dgvLichSu.Columns["MaPhieu"]!.HeaderText = "Mã phiếu";
            dgvLichSu.Columns["NgayNhan"]!.HeaderText = "Ngày nhận";
            dgvLichSu.Columns["NgayNhan"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvLichSu.Columns["TongTien"]!.HeaderText = "Tổng tiền";
            dgvLichSu.Columns["TongTien"]!.DefaultCellStyle.Format = "N0";
            dgvLichSu.Columns["TrangThai"]!.HeaderText = "Trạng thái";
        }

        // Xóa trống các ô, bỏ chọn dòng, chuẩn bị nhập khách mới
        private void LamMoiForm()
        {
            maKHDangChon = 0;
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtGhiChu.Clear();
            dgvKhachHang.ClearSelection();
            dgvLichSu.DataSource = null;
            txtTenKH.Focus();
        }

        // ===== KIỂM TRA DỮ LIỆU NHẬP =====
        private bool KiemTraDuLieu()
        {
            if (txtTenKH.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên khách.");
                txtTenKH.Focus();
                return false;
            }

            string sdt = txtSDT.Text.Trim();
            if (!Regex.IsMatch(sdt, @"^\d{9,11}$"))
            {
                MessageBox.Show("SĐT phải gồm 9 đến 11 chữ số.");
                txtSDT.Focus();
                return false;
            }

            // SĐT không được trùng với khách khác
            object? trung = DataProvider.ExecuteScalar(
                "SELECT COUNT(*) FROM KhachHang WHERE SDT = @sdt AND MaKH <> @ma",
                new() { ["@sdt"] = sdt, ["@ma"] = maKHDangChon });

            if (Convert.ToInt32(trung) > 0)
            {
                MessageBox.Show("SĐT này đã có khách khác sử dụng.");
                txtSDT.Focus();
                return false;
            }
            return true;
        }

        // ===== SỰ KIỆN =====
        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach(txtTim.Text.Trim());
        }

        // Bấm vào dòng nào thì đổ dữ liệu lên các ô và hiện lịch sử đơn
        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvKhachHang.Rows[e.RowIndex];

            maKHDangChon = Convert.ToInt32(row.Cells["MaKH"].Value);
            txtMaKH.Text = maKHDangChon.ToString();
            txtTenKH.Text = row.Cells["TenKH"].Value?.ToString();
            txtSDT.Text = row.Cells["SDT"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();

            TaiLichSu(maKHDangChon);
        }

        // Thêm: chỉ xóa trống các ô để nhập khách mới, chưa ghi vào database
        private void btnThem_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        // Sửa: bắt buộc đã chọn một khách, đưa con trỏ vào ô tên, sửa xong bấm Lưu
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maKHDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một khách trong danh sách.");
                return;
            }
            txtTenKH.Focus();
        }

        // Lưu: chưa chọn khách thì thêm mới, đang chọn khách thì cập nhật
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            var p = new Dictionary<string, object>
            {
                ["@ten"] = txtTenKH.Text.Trim(),
                ["@sdt"] = txtSDT.Text.Trim(),
                ["@dc"] = txtDiaChi.Text.Trim(),
                ["@gc"] = txtGhiChu.Text.Trim()
            };

            if (maKHDangChon == 0)
            {
                DataProvider.ExecuteNonQuery(
                    "INSERT INTO KhachHang (TenKH, SDT, DiaChi, GhiChu) VALUES (@ten, @sdt, @dc, @gc)", p);
            }
            else
            {
                p["@ma"] = maKHDangChon;
                DataProvider.ExecuteNonQuery(
                    "UPDATE KhachHang SET TenKH = @ten, SDT = @sdt, DiaChi = @dc, GhiChu = @gc WHERE MaKH = @ma", p);
            }

            TaiDanhSach(txtTim.Text.Trim());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maKHDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một khách trong danh sách.");
                return;
            }

            // Khách đã có đơn thì không xóa, để giữ lịch sử đơn
            object? soDon = DataProvider.ExecuteScalar(
                "SELECT COUNT(*) FROM DonHang WHERE MaKH = @ma",
                new() { ["@ma"] = maKHDangChon });

            if (Convert.ToInt32(soDon) > 0)
            {
                MessageBox.Show("Khách này đã có đơn hàng nên không thể xóa.");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa khách này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            DataProvider.ExecuteNonQuery(
                "DELETE FROM KhachHang WHERE MaKH = @ma",
                new() { ["@ma"] = maKHDangChon });

            TaiDanhSach(txtTim.Text.Trim());
        }
    }
}