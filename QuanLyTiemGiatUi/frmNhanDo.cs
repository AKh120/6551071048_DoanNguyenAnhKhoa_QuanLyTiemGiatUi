using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace QuanLyTiemGiatUi
{
    public partial class frmNhanDo : Form
    {
        private DataTable dtChiTiet = new DataTable();
        private decimal giamGia = 0;

        // TODO: thay bằng dữ liệu thật từ DAL (bảng dịch vụ): tên dịch vụ -> đơn giá / kg hoặc / cái
        private readonly Dictionary<string, decimal> bangGia = new Dictionary<string, decimal>
        {
            { "Giặt thường", 25000 },
            { "Giặt hấp", 60000 },
            { "Ủi", 15000 },
            { "Giặt chăn mền", 80000 }
        };

        public frmNhanDo()
        {
            InitializeComponent();
        }

        private void frmNhanDo_Load(object sender, EventArgs e)
        {
            // Combobox dịch vụ
            cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDichVu.DataSource = new List<string>(bangGia.Keys);

            // Số lượng
            nudSoLuong.DecimalPlaces = 1;
            nudSoLuong.Increment = 0.5M;
            nudSoLuong.Minimum = 0;
            nudSoLuong.Maximum = 1000;

            // Bảng chi tiết
            dtChiTiet.Columns.Add("DichVu", typeof(string));
            dtChiTiet.Columns.Add("TenMon", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(decimal));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));
            dtChiTiet.Columns.Add("GhiChu", typeof(string));

            dgvChiTiet.DataSource = dtChiTiet;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.Columns["DichVu"]!.HeaderText = "Dịch vụ";
            dgvChiTiet.Columns["TenMon"]!.HeaderText = "Tên món";
            dgvChiTiet.Columns["SoLuong"]!.HeaderText = "SL/Kg";
            dgvChiTiet.Columns["DonGia"]!.HeaderText = "Đơn giá";
            dgvChiTiet.Columns["ThanhTien"]!.HeaderText = "Thành tiền";
            dgvChiTiet.Columns["GhiChu"]!.HeaderText = "Ghi chú";
            dgvChiTiet.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
            dgvChiTiet.Columns["ThanhTien"]!.DefaultCellStyle.Format = "N0";

            // Mặc định
            rdoThuong.Checked = true;
            CapNhatHenTra();
            TinhTien();
        }

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {
            // Đổi SĐT thì xóa thông tin khách cũ để tránh nhầm
            txtTenKH.Clear();
            txtDiaChi.Clear();
        }

        private void btnTimKhach_Click(object sender, EventArgs e)
        {
            string sdt = txtSDT.Text.Trim();
            if (sdt.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            // TODO: gọi DAL tìm khách theo SĐT, ví dụ:
            // var kh = KhachHangDAL.TimTheoSDT(sdt);
            // if (kh != null) { txtTenKH.Text = kh.TenKH; txtDiaChi.Text = kh.DiaChi; return; }

            MessageBox.Show("Không tìm thấy khách. Hãy nhập tên và địa chỉ để tạo khách mới.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtTenKH.Focus();
        }

        private void cboDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Gợi ý tên món theo dịch vụ nếu ô tên món đang trống
            if (cboDichVu.SelectedItem != null && string.IsNullOrWhiteSpace(txtTenMon.Text))
                txtTenMon.Text = cboDichVu.SelectedItem.ToString();
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (cboDichVu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Vui lòng nhập tên món.");
                txtTenMon.Focus();
                return;
            }
            if (nudSoLuong.Value <= 0)
            {
                MessageBox.Show("Số lượng / Kg phải lớn hơn 0.");
                nudSoLuong.Focus();
                return;
            }

            string dichVu = cboDichVu.SelectedItem?.ToString() ?? "";
            if (!bangGia.TryGetValue(dichVu, out decimal donGia))
            {
                MessageBox.Show("Không tìm thấy đơn giá của dịch vụ này.");
                return;
            }
            decimal sl = nudSoLuong.Value;

            dtChiTiet.Rows.Add(dichVu, txtTenMon.Text.Trim(), sl, donGia, sl * donGia,
                               txtGhiChuMon.Text.Trim());

            // Làm sạch để nhập món tiếp
            txtTenMon.Clear();
            txtGhiChuMon.Clear();
            nudSoLuong.Value = 0;
            txtTenMon.Focus();

            TinhTien();
        }

        private void rdoNhanh_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatHenTra();
            TinhTien();
        }

        private void txtTienCoc_TextChanged(object sender, EventArgs e)
        {
            TinhTien();
        }

        private void btnLuuIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSDT.Text) || string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                MessageBox.Show("Vui lòng nhập SĐT và tên khách hàng.");
                return;
            }
            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món đồ nào trong phiếu.");
                return;
            }
            if (LayTienCoc() > TinhTamTinh() + TinhPhuThu() - giamGia)
            {
                MessageBox.Show("Tiền cọc không được lớn hơn tổng tiền.");
                txtTienCoc.Focus();
                return;
            }

            // TODO: lưu phiếu + chi tiết vào CSDL qua DAL (nên dùng transaction)
            // TODO: in phiếu (PrintDocument / PrintPreviewDialog)

            MessageBox.Show("Đã lưu phiếu nhận đồ!", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoi();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn hủy phiếu đang nhập?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LamMoi();
            }
        }

        // ================= Hàm hỗ trợ =================

        private decimal TinhTamTinh()
        {
            decimal tong = 0;
            foreach (DataRow r in dtChiTiet.Rows)
                tong += (decimal)r["ThanhTien"];
            return tong;
        }

        private decimal TinhPhuThu()
        {
            // Giặt nhanh (gấp 2): phụ thu = 100% tạm tính -> tổng gấp đôi
            return rdoNhanh.Checked ? TinhTamTinh() : 0;
        }

        private decimal LayTienCoc()
        {
            string s = txtTienCoc.Text.Replace(".", "").Replace(",", "").Trim();
            return decimal.TryParse(s, out decimal v) && v > 0 ? v : 0;
        }

        private void TinhTien()
        {
            decimal tamTinh = TinhTamTinh();
            decimal phuThu = TinhPhuThu();
            decimal tong = tamTinh + phuThu - giamGia;
            decimal conLai = tong - LayTienCoc();

            var vn = new CultureInfo("vi-VN");
            label15.Text = tamTinh.ToString("N0", vn);   // Tạm tính
            label16.Text = phuThu.ToString("N0", vn);    // Phụ thu
            label17.Text = giamGia.ToString("N0", vn);   // Giảm giá
            label18.Text = tong.ToString("N0", vn);      // Tổng tiền
            label19.Text = conLai.ToString("N0", vn);    // Còn lại
        }

        private void CapNhatHenTra()
        {
            // Thường: 3 ngày, Nhanh: 1 ngày
            dtpHenTra.Value = DateTime.Now.AddDays(rdoNhanh.Checked ? 1 : 3);
        }

        private void LamMoi()
        {
            txtSDT.Clear();
            txtTenKH.Clear();
            txtDiaChi.Clear();
            txtTenMon.Clear();
            txtGhiChuMon.Clear();
            txtTienCoc.Clear();
            nudSoLuong.Value = 0;
            dtChiTiet.Rows.Clear();
            giamGia = 0;
            rdoThuong.Checked = true;
            CapNhatHenTra();
            TinhTien();
            txtSDT.Focus();
        }
    }
}