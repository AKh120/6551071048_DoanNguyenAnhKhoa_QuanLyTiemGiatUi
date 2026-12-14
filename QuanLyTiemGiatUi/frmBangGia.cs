using QuanLyTiemGiatUi.DAL;

namespace QuanLyTiemGiatUi
{
    public partial class frmBangGia : Form
    {
        private int maDVDangChon = 0;

        public frmBangGia()
        {
            InitializeComponent();
        }

        private void frmBangGia_Load(object sender, EventArgs e)
        {
            cboCachTinh.Items.AddRange(new object[] { "KG", "MON" });
            cboCachTinh.SelectedIndex = 0;
            TaiDanhSach();
            TaiCauHinh();
        }

        private void TaiDanhSach()
        {
            dgvDichVu.DataSource = DataProvider.ExecuteQuery(
                "SELECT MaDV, TenDV, CachTinh, DonGia FROM DichVu WHERE DangDung = 1 ORDER BY MaDV");
            dgvDichVu.Columns["MaDV"]!.HeaderText = "Mã";
            dgvDichVu.Columns["TenDV"]!.HeaderText = "Tên dịch vụ";
            dgvDichVu.Columns["CachTinh"]!.HeaderText = "Cách tính";
            dgvDichVu.Columns["DonGia"]!.HeaderText = "Đơn giá";
            dgvDichVu.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
            LamMoiForm();
        }

        private void TaiCauHinh()
        {
            object? v = DataProvider.ExecuteScalar(
                "SELECT GiaTri FROM CauHinh WHERE Khoa = 'PhuThuGiatNhanh'");
            txtPhuThu.Text = v?.ToString() ?? "30";
        }

        private void LamMoiForm()
        {
            maDVDangChon = 0;
            txtTenDV.Clear();
            txtDonGia.Clear();
            cboCachTinh.SelectedIndex = 0;
            txtTenDV.Focus();
        }

        // Đọc và kiểm tra dữ liệu nhập
        private bool DocDuLieu(out string ten, out string cach, out decimal gia)
        {
            ten = txtTenDV.Text.Trim();
            cach = cboCachTinh.Text;
            gia = 0;

            if (ten == "")
            {
                MessageBox.Show("Vui lòng nhập tên dịch vụ.");
                txtTenDV.Focus();
                return false;
            }
            string giaText = txtDonGia.Text.Replace(",", "").Replace(".", "").Trim();
            if (!decimal.TryParse(giaText, out gia) || gia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ.");
                txtDonGia.Focus();
                return false;
            }
            return true;
        }

        // Bấm vào dòng nào thì đổ dữ liệu dòng đó lên các ô nhập
        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDichVu.Rows[e.RowIndex];
            maDVDangChon = Convert.ToInt32(row.Cells["MaDV"].Value);
            txtTenDV.Text = row.Cells["TenDV"].Value?.ToString();
            cboCachTinh.Text = row.Cells["CachTinh"].Value?.ToString();
            txtDonGia.Text = Convert.ToDecimal(row.Cells["DonGia"].Value).ToString("0");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!DocDuLieu(out string ten, out string cach, out decimal gia)) return;

            DataProvider.ExecuteNonQuery(
                "INSERT INTO DichVu (TenDV, CachTinh, DonGia) VALUES (@ten, @cach, @gia)",
                new() { ["@ten"] = ten, ["@cach"] = cach, ["@gia"] = gia });

            TaiDanhSach();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maDVDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ trong danh sách.");
                return;
            }
            if (!DocDuLieu(out string ten, out string cach, out decimal gia)) return;

            DataProvider.ExecuteNonQuery(
                "UPDATE DichVu SET TenDV = @ten, CachTinh = @cach, DonGia = @gia WHERE MaDV = @ma",
                new() { ["@ten"] = ten, ["@cach"] = cach, ["@gia"] = gia, ["@ma"] = maDVDangChon });

            TaiDanhSach();
        }

        // "Xóa" thật ra là ẩn dịch vụ (DangDung = 0) để không làm hỏng các đơn cũ
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maDVDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ trong danh sách.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa dịch vụ này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            DataProvider.ExecuteNonQuery(
                "UPDATE DichVu SET DangDung = 0 WHERE MaDV = @ma",
                new() { ["@ma"] = maDVDangChon });

            TaiDanhSach();
        }

        private void btnLuuCauHinh_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPhuThu.Text.Trim(), out int pt) || pt < 0 || pt > 100)
            {
                MessageBox.Show("Phụ thu phải là số từ 0 đến 100.");
                return;
            }
            DataProvider.ExecuteNonQuery(
                "UPDATE CauHinh SET GiaTri = @gt WHERE Khoa = 'PhuThuGiatNhanh'",
                new() { ["@gt"] = pt.ToString() });

            MessageBox.Show("Đã lưu cấu hình.");
        }
    }
}