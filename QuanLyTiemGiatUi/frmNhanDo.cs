using Microsoft.Data.SqlClient;
using QuanLyTiemGiatUi.DAL;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace QuanLyTiemGiatUi
{
    public partial class frmNhanDo : Form
    {
        // Danh sách món của đơn đang tạo (chưa lưu xuống database)
        private readonly DataTable dtChiTiet = new();
        private readonly CultureInfo vn = new("vi-VN");

        // Lấy từ bảng CauHinh khi mở form (đổi ở form Bảng giá), đây chỉ là giá trị dự phòng
        private decimal phuThuPhanTram = 30;
        private int gioHenThuong = 48;
        private int gioHenNhanh = 12;

        public frmNhanDo()
        {
            InitializeComponent();
            TaoBangChiTiet();
        }

        // ===== KHỞI TẠO =====
        private void TaoBangChiTiet()
        {
            dtChiTiet.Columns.Add("MaDV", typeof(int));
            dtChiTiet.Columns.Add("DichVu", typeof(string));
            dtChiTiet.Columns.Add("TenMon", typeof(string));
            dtChiTiet.Columns.Add("CachTinh", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(decimal));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));
            dtChiTiet.Columns.Add("GhiChu", typeof(string));

            dgvChiTiet.DataSource = dtChiTiet;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvChiTiet.Columns["MaDV"]!.Visible = false;
            dgvChiTiet.Columns["DichVu"]!.HeaderText = "Dịch vụ";
            dgvChiTiet.Columns["TenMon"]!.HeaderText = "Tên món";
            dgvChiTiet.Columns["CachTinh"]!.HeaderText = "Tính";
            dgvChiTiet.Columns["SoLuong"]!.HeaderText = "SL/Kg";
            dgvChiTiet.Columns["DonGia"]!.HeaderText = "Đơn giá";
            dgvChiTiet.Columns["ThanhTien"]!.HeaderText = "Thành tiền";
            dgvChiTiet.Columns["GhiChu"]!.HeaderText = "Ghi chú";

            dgvChiTiet.Columns["SoLuong"]!.DefaultCellStyle.Format = "0.##";
            dgvChiTiet.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
            dgvChiTiet.Columns["ThanhTien"]!.DefaultCellStyle.Format = "N0";
            foreach (string cot in new[] { "SoLuong", "DonGia", "ThanhTien" })
                dgvChiTiet.Columns[cot]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void frmNhanDo_Load(object sender, EventArgs e)
        {
            nudSoLuong.Maximum = 1000;

            TaiCauHinh();
            TaiDichVu();
            CapNhatDonVi();
            rdoThuong.Checked = true;
            CapNhatHenTra();
            TinhTien();
        }

        // Phụ thu % và số giờ hẹn trả lấy từ bảng CauHinh (đổi ở form Bảng giá)
        private void TaiCauHinh()
        {
            DataTable dt = DataProvider.ExecuteQuery(
                @"SELECT Khoa, GiaTri FROM CauHinh
                  WHERE Khoa IN ('PhuThuGiatNhanh', 'GioHenTraThuong', 'GioHenTraNhanh')");

            foreach (DataRow r in dt.Rows)
            {
                string khoa = r["Khoa"].ToString()!;
                string giaTri = r["GiaTri"].ToString()!;

                if (khoa == "PhuThuGiatNhanh" && decimal.TryParse(giaTri, out decimal pt))
                    phuThuPhanTram = pt;
                else if (khoa == "GioHenTraThuong" && int.TryParse(giaTri, out int gt))
                    gioHenThuong = gt;
                else if (khoa == "GioHenTraNhanh" && int.TryParse(giaTri, out int gn))
                    gioHenNhanh = gn;
            }

            rdoNhanh.Text = $"Nhanh(+{phuThuPhanTram:0.##}%)";
            lblPhuThu.Text = $"Phụ thu ({phuThuPhanTram:0.##}%)";
        }

        // Dịch vụ lấy từ bảng DichVu (thay cho danh sách gõ cứng trong code)
        private void TaiDichVu()
        {
            cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDichVu.DataSource = DataProvider.ExecuteQuery(
                @"SELECT MaDV, TenDV, CachTinh, DonGia,
                         TenDV + CASE CachTinh WHEN 'KG' THEN N' (theo kg)'
                                               ELSE N' (theo món)' END AS HienThi
                  FROM DichVu WHERE DangDung = 1 ORDER BY MaDV");
            cboDichVu.DisplayMember = "HienThi";
            cboDichVu.ValueMember = "MaDV";
        }

        // ===== KHÁCH HÀNG =====
        private void btnTimKhach_Click(object sender, EventArgs e)
        {
            string sdt = txtSDT.Text.Trim();
            if (!Regex.IsMatch(sdt, @"^\d{9,11}$"))
            {
                MessageBox.Show("SĐT phải gồm 9 đến 11 chữ số.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT TenKH, DiaChi FROM KhachHang WHERE SDT = @sdt",
                new() { ["@sdt"] = sdt });

            if (dt.Rows.Count > 0)
            {
                txtTenKH.Text = dt.Rows[0]["TenKH"].ToString();
                txtDiaChi.Text = dt.Rows[0]["DiaChi"].ToString();
                txtTenKH.ReadOnly = true;     // khách cũ: không sửa ở đây
                txtDiaChi.ReadOnly = true;
                cboDichVu.Focus();
            }
            else
            {
                txtTenKH.Clear();
                txtDiaChi.Clear();
                txtTenKH.ReadOnly = false;
                txtDiaChi.ReadOnly = false;
                MessageBox.Show("Chưa có khách này. Hãy nhập tên và địa chỉ để tạo khách mới khi lưu đơn.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenKH.Focus();
            }
        }

        // Đổi SĐT sau khi đã tìm thấy khách thì xóa thông tin cũ, tránh nhầm khách
        private void txtSDT_TextChanged(object sender, EventArgs e)
        {
            if (txtTenKH.ReadOnly)
            {
                txtTenKH.Clear();
                txtDiaChi.Clear();
                txtTenKH.ReadOnly = false;
                txtDiaChi.ReadOnly = false;
            }
        }

        // ===== THÊM / XÓA MÓN =====
        private void cboDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatDonVi();

            // Gợi ý tên món theo dịch vụ nếu ô tên món đang trống
            if (cboDichVu.SelectedItem is DataRowView drv && string.IsNullOrWhiteSpace(txtTenMon.Text))
                txtTenMon.Text = drv["TenDV"].ToString();
        }

        // Dịch vụ theo kg: nhập số lẻ (0.5, 1.2...). Dịch vụ theo món: nhập số nguyên
        private void CapNhatDonVi()
        {
            if (cboDichVu.SelectedItem is not DataRowView drv) return;

            if (drv["CachTinh"].ToString() == "KG")
            {
                nudSoLuong.DecimalPlaces = 1;
                nudSoLuong.Increment = 0.5m;
                nudSoLuong.Minimum = 0.1m;
            }
            else
            {
                nudSoLuong.DecimalPlaces = 0;
                nudSoLuong.Increment = 1;
                nudSoLuong.Minimum = 1;
            }
            nudSoLuong.Value = 1;
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (cboDichVu.SelectedItem is not DataRowView drv)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ.");
                return;
            }

            decimal sl = nudSoLuong.Value;
            decimal gia = Convert.ToDecimal(drv["DonGia"]);
            string tenDV = drv["TenDV"].ToString()!;
            string tenMon = txtTenMon.Text.Trim();
            if (tenMon == "") tenMon = tenDV;

            dtChiTiet.Rows.Add(
                drv["MaDV"], tenDV, tenMon, drv["CachTinh"],
                sl, gia, Math.Round(sl * gia, 0), txtGhiChuMon.Text.Trim());

            // Làm trống ô nhập để nhập món tiếp theo
            txtTenMon.Clear();
            txtGhiChuMon.Clear();
            nudSoLuong.Value = 1;

            // Chọn dòng vừa thêm (lưới tự cuộn tới dòng đó)
            dgvChiTiet.CurrentCell = dgvChiTiet.Rows[dgvChiTiet.Rows.Count - 1].Cells["TenMon"];

            TinhTien();
            cboDichVu.Focus();
        }

        // Gõ xong Ghi chú, nhấn Enter là thêm món
        private void txtGhiChuMon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnThemMon_Click(sender, e);
            }
        }

        // Chọn một dòng trong lưới rồi nhấn phím Delete để xóa món nhập nhầm
        private void dgvChiTiet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete) return;
            e.Handled = true;

            if (dgvChiTiet.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                dtChiTiet.Rows.Remove(drv.Row);
                TinhTien();
            }
        }

        // ===== LOẠI GIẶT & TÍNH TIỀN =====
        private void rdoNhanh_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatHenTra();
            TinhTien();
        }

        private void CapNhatHenTra()
        {
            dtpHenTra.Value = DateTime.Now.AddHours(rdoNhanh.Checked ? gioHenNhanh : gioHenThuong);
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            TinhTien();
        }

        private void txtTienCoc_TextChanged(object sender, EventArgs e)
        {
            TinhTien();
        }

        // Đọc số tiền người dùng gõ (chấp nhận 50,000 hoặc 50.000 hoặc 50000)
        private static decimal DocTien(string text)
        {
            string s = text.Replace(",", "").Replace(".", "").Trim();
            return decimal.TryParse(s, out decimal v) ? Math.Max(0, v) : 0;
        }

        // Tính tiền, cập nhật các ô số và trả kết quả để dùng khi lưu
        //   TamTinh  = tổng thành tiền các món
        //   PhuThu   = giặt nhanh ? TamTinh x % phụ thu : 0
        //   TongTien = TamTinh + PhuThu - GiamGia
        //   ConLai   = TongTien - TienCoc
        private (decimal tam, decimal phu, decimal giam, decimal tong, decimal coc) TinhTien()
        {
            decimal tam = 0;
            foreach (DataRow r in dtChiTiet.Rows)
                tam += Convert.ToDecimal(r["ThanhTien"]);

            decimal phu = rdoNhanh.Checked ? Math.Round(tam * phuThuPhanTram / 100, 0) : 0;
            decimal giam = DocTien(txtGiamGia.Text);
            decimal tong = Math.Max(0, tam + phu - giam);
            decimal coc = DocTien(txtTienCoc.Text);

            label15.Text = tam.ToString("N0", vn);            // Tạm tính
            label16.Text = phu.ToString("N0", vn);            // Phụ thu
            label18.Text = tong.ToString("N0", vn);           // Tổng tiền
            label19.Text = (tong - coc).ToString("N0", vn);   // Còn lại

            return (tam, phu, giam, tong, coc);
        }

        // ===== LƯU ĐƠN =====
        private void btnLuuIn_Click(object sender, EventArgs e)
        {
            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món đồ nào trong phiếu.");
                return;
            }

            string sdt = txtSDT.Text.Trim();
            if (!Regex.IsMatch(sdt, @"^\d{9,11}$"))
            {
                MessageBox.Show("SĐT phải gồm 9 đến 11 chữ số.");
                txtSDT.Focus();
                return;
            }

            // Khách đã có trong database chưa? (tra theo SĐT)
            object? khDaCo = DataProvider.ExecuteScalar(
                "SELECT MaKH FROM KhachHang WHERE SDT = @sdt",
                new() { ["@sdt"] = sdt });

            string ten = txtTenKH.Text.Trim();
            if (khDaCo == null && ten == "")
            {
                MessageBox.Show("Khách mới: vui lòng nhập tên khách.");
                txtTenKH.Focus();
                return;
            }

            DateTime ngayNhan = DateTime.Now;
            if (dtpHenTra.Value <= ngayNhan)
            {
                MessageBox.Show("Ngày hẹn trả phải sau thời điểm hiện tại.");
                return;
            }

            var t = TinhTien();
            if (t.giam > t.tam + t.phu)
            {
                MessageBox.Show("Giảm giá không được lớn hơn tạm tính + phụ thu.");
                txtGiamGia.Focus();
                return;
            }
            if (t.coc > t.tong)
            {
                MessageBox.Show("Tiền cọc không được lớn hơn tổng tiền.");
                txtTienCoc.Focus();
                return;
            }

            try
            {
                int maDon = LuuDon(khDaCo, ten, sdt, txtDiaChi.Text.Trim(), ngayNhan, t);

                // Mở phiếu hẹn trả để xem trước và in (đơn đã được lưu xong)
                using (var f = new frmPhieuHenTra(maDon))
                    f.ShowDialog(this);

                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được đơn:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Lưu khách (nếu mới) + đơn + các món trong MỘT transaction:
        // có lỗi giữa chừng thì hủy hết, không để lại đơn dở dang.
        private int LuuDon(object? khDaCo, string ten, string sdt, string diaChi, DateTime ngayNhan,
            (decimal tam, decimal phu, decimal giam, decimal tong, decimal coc) t)
        {
            using var conn = DataProvider.TaoKetNoi();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                int maKH;
                if (khDaCo != null)
                {
                    maKH = Convert.ToInt32(khDaCo);
                }
                else
                {
                    using var cmdKH = new SqlCommand(
                        @"INSERT INTO KhachHang (TenKH, SDT, DiaChi) VALUES (@ten, @sdt, @dc);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran);
                    cmdKH.Parameters.AddWithValue("@ten", ten);
                    cmdKH.Parameters.AddWithValue("@sdt", sdt);
                    cmdKH.Parameters.AddWithValue("@dc", diaChi == "" ? DBNull.Value : (object)diaChi);
                    maKH = (int)cmdKH.ExecuteScalar()!;
                }

                int maDon;
                using (var cmdDon = new SqlCommand(
                    @"INSERT INTO DonHang (MaKH, NgayNhan, NgayHenTra, LoaiGiat,
                                           TamTinh, PhuThu, GiamGia, TongTien, TienCoc, TrangThai)
                      VALUES (@kh, @nhan, @hen, @loai, @tam, @phu, @giam, @tong, @coc, 0);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran))
                {
                    cmdDon.Parameters.AddWithValue("@kh", maKH);
                    cmdDon.Parameters.AddWithValue("@nhan", ngayNhan);
                    cmdDon.Parameters.AddWithValue("@hen", dtpHenTra.Value);
                    cmdDon.Parameters.AddWithValue("@loai", rdoNhanh.Checked ? 1 : 0);
                    cmdDon.Parameters.AddWithValue("@tam", t.tam);
                    cmdDon.Parameters.AddWithValue("@phu", t.phu);
                    cmdDon.Parameters.AddWithValue("@giam", t.giam);
                    cmdDon.Parameters.AddWithValue("@tong", t.tong);
                    cmdDon.Parameters.AddWithValue("@coc", t.coc);
                    maDon = (int)cmdDon.ExecuteScalar()!;
                }

                foreach (DataRow r in dtChiTiet.Rows)
                {
                    bool theoKg = r["CachTinh"].ToString() == "KG";
                    decimal sl = Convert.ToDecimal(r["SoLuong"]);
                    string ghiChu = r["GhiChu"].ToString() ?? "";

                    using var cmdCT = new SqlCommand(
                        @"INSERT INTO ChiTietDon (MaDon, MaDV, TenMon, SoLuong, SoKg, DonGia, ThanhTien, GhiChu)
                          VALUES (@don, @dv, @mon, @sl, @kg, @gia, @tt, @gc)", conn, tran);
                    cmdCT.Parameters.AddWithValue("@don", maDon);
                    cmdCT.Parameters.AddWithValue("@dv", Convert.ToInt32(r["MaDV"]));
                    cmdCT.Parameters.AddWithValue("@mon", r["TenMon"].ToString()!);
                    cmdCT.Parameters.AddWithValue("@sl", theoKg ? 0 : (int)sl);
                    cmdCT.Parameters.AddWithValue("@kg", theoKg ? sl : 0m);
                    cmdCT.Parameters.AddWithValue("@gia", Convert.ToDecimal(r["DonGia"]));
                    cmdCT.Parameters.AddWithValue("@tt", Convert.ToDecimal(r["ThanhTien"]));
                    cmdCT.Parameters.AddWithValue("@gc", ghiChu == "" ? DBNull.Value : (object)ghiChu);
                    cmdCT.ExecuteNonQuery();
                }

                tran.Commit();
                return maDon;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // ===== HỦY / LÀM MỚI =====
        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn hủy phiếu đang nhập?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LamMoi();
            }
        }

        private void LamMoi()
        {
            txtSDT.Clear();
            txtTenKH.Clear();
            txtDiaChi.Clear();
            txtTenMon.Clear();
            txtGhiChuMon.Clear();
            txtGiamGia.Text = "0";
            txtTienCoc.Text = "0";
            dtChiTiet.Rows.Clear();
            rdoThuong.Checked = true;
            CapNhatDonVi();
            CapNhatHenTra();
            TinhTien();
            txtSDT.Focus();
        }
    }
}