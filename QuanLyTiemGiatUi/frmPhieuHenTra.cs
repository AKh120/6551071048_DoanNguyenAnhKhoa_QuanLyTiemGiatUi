using QuanLyTiemGiatUi.DAL;
using System.Data;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;

namespace QuanLyTiemGiatUi
{
    public partial class frmPhieuHenTra : Form
    {
        // Khổ giấy phiếu: rộng 80mm = 3,15 inch = 315 (đơn vị 1/100 inch), cao tự tính theo số dòng
        private const float RongGiay = 315f;
        private const float Le = 10f;

        private readonly int maDon;
        private readonly PrintDocument printDoc = new();
        private readonly CultureInfo vn = new("vi-VN");

        // Dữ liệu phiếu (nạp từ database)
        private string tenTiem = "Tiệm Giặt Ủi";
        private string diaChiTiem = "";
        private string sdtTiem = "";
        private string maPhieu = "";
        private string tenKH = "";
        private string sdtKH = "";
        private DateTime ngayNhan;
        private DateTime ngayHenTra;
        private bool giatNhanh;
        private decimal tam, phu, giam, tong, coc;
        private DataTable dtMon = new();

        // Constructor không tham số chỉ để trình thiết kế của Visual Studio mở được form
        public frmPhieuHenTra() : this(0)
        {
        }

        // Dùng: new frmPhieuHenTra(maDon).ShowDialog();
        public frmPhieuHenTra(int maDon)
        {
            InitializeComponent();
            this.maDon = maDon;
            printDoc.DocumentName = "Phieu nhan do";
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void frmPhieuHenTra_Load(object sender, EventArgs e)
        {
            if (!NapDuLieu())
            {
                MessageBox.Show("Không tìm thấy đơn hàng để in phiếu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            try
            {
                // Chiều cao giấy = chiều cao nội dung phiếu
                float cao = VePhieu(null);
                printDoc.DefaultPageSettings.PaperSize =
                    new PaperSize("Phieu80mm", (int)RongGiay, (int)Math.Ceiling(cao));
                printDoc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);

                ppcPhieu.UseAntiAlias = true;
                ppcPhieu.Document = printDoc;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không hiển thị được bản xem trước (máy cần có ít nhất một máy in, " +
                    "kể cả Microsoft Print to PDF):\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== NẠP DỮ LIỆU =====
        private bool NapDuLieu()
        {
            DataTable dtDon = DataProvider.ExecuteQuery(
                @"SELECT d.MaPhieu, d.NgayNhan, d.NgayHenTra, d.LoaiGiat,
                         d.TamTinh, d.PhuThu, d.GiamGia, d.TongTien, d.TienCoc,
                         k.TenKH, k.SDT
                  FROM DonHang d
                  JOIN KhachHang k ON k.MaKH = d.MaKH
                  WHERE d.MaDon = @m",
                new() { ["@m"] = maDon });

            if (dtDon.Rows.Count == 0) return false;

            DataRow r = dtDon.Rows[0];
            maPhieu = r["MaPhieu"].ToString() ?? "";
            tenKH = r["TenKH"].ToString() ?? "";
            sdtKH = r["SDT"].ToString() ?? "";
            ngayNhan = Convert.ToDateTime(r["NgayNhan"]);
            ngayHenTra = Convert.ToDateTime(r["NgayHenTra"]);
            giatNhanh = Convert.ToInt32(r["LoaiGiat"]) == 1;
            tam = Convert.ToDecimal(r["TamTinh"]);
            phu = Convert.ToDecimal(r["PhuThu"]);
            giam = Convert.ToDecimal(r["GiamGia"]);
            tong = Convert.ToDecimal(r["TongTien"]);
            coc = Convert.ToDecimal(r["TienCoc"]);

            dtMon = DataProvider.ExecuteQuery(
                @"SELECT TenMon, SoLuong, SoKg, ThanhTien, GhiChu
                  FROM ChiTietDon WHERE MaDon = @m ORDER BY MaCT",
                new() { ["@m"] = maDon });

            // Tên tiệm, địa chỉ, SĐT lấy từ bảng CauHinh
            DataTable dtCH = DataProvider.ExecuteQuery(
                "SELECT Khoa, GiaTri FROM CauHinh WHERE Khoa IN ('TenTiem', 'DiaChiTiem', 'SDTTiem')");
            foreach (DataRow c in dtCH.Rows)
            {
                string v = c["GiaTri"].ToString() ?? "";
                switch (c["Khoa"].ToString())
                {
                    case "TenTiem": tenTiem = v; break;
                    case "DiaChiTiem": diaChiTiem = v; break;
                    case "SDTTiem": sdtTiem = v; break;
                }
            }
            return true;
        }

        // ===== VẼ PHIẾU =====
        // Dùng chung cho xem trước và in. g = null thì chỉ tính chiều cao, không vẽ.
        // Đơn vị vẽ là 1/100 inch (mặc định của PrintDocument).
        private float VePhieu(Graphics? g)
        {
            float y = 10f;
            float rong = RongGiay - 2 * Le;

            using var fThuong = new Font("Segoe UI", 8.5f);
            using var fDam = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var fNho = new Font("Segoe UI", 7.5f);
            using var fTen = new Font("Segoe UI", 12f, FontStyle.Bold);
            using var fTieuDe = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var fMa = new Font("Segoe UI", 14f, FontStyle.Bold);
            using var pen = new Pen(Color.Black) { DashStyle = DashStyle.Dash };

            // Chiều cao một dòng (1/100 inch) tính từ cỡ chữ nên không cần đo chữ
            static float Cao(Font f) => f.SizeInPoints * 1.5f * 100f / 72f;

            void VeChu(string text, Font f, float x, float rongO, StringAlignment ngang)
            {
                if (g == null) return;
                using var sf = new StringFormat
                {
                    Alignment = ngang,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                };
                g.DrawString(text, f, Brushes.Black, new RectangleF(x, y, rongO, Cao(f)), sf);
            }

            void Dong(string text, Font f, StringAlignment ngang = StringAlignment.Near)
            {
                VeChu(text, f, Le, rong, ngang);
                y += Cao(f);
            }

            void Hai(string trai, string phai, Font f)
            {
                VeChu(trai, f, Le, rong * 0.5f, StringAlignment.Near);
                VeChu(phai, f, Le + rong * 0.5f, rong * 0.5f, StringAlignment.Far);
                y += Cao(f);
            }

            void Ke()
            {
                g?.DrawLine(pen, Le, y + 4, Le + rong, y + 4);
                y += 8;
            }

            float wTien = 70f, wSL = 55f;
            float wMon = rong - wTien - wSL;

            void Bang(string mon, string sl, string tien, Font f)
            {
                VeChu(mon, f, Le, wMon, StringAlignment.Near);
                VeChu(sl, f, Le + wMon, wSL, StringAlignment.Far);
                VeChu(tien, f, Le + wMon + wSL, wTien, StringAlignment.Far);
                y += Cao(f);
            }

            // --- Đầu phiếu ---
            Dong(tenTiem, fTen, StringAlignment.Center);
            if (diaChiTiem != "") Dong(diaChiTiem, fNho, StringAlignment.Center);
            if (sdtTiem != "") Dong("ĐT: " + sdtTiem, fNho, StringAlignment.Center);
            Ke();
            Dong("PHIẾU NHẬN ĐỒ", fTieuDe, StringAlignment.Center);
            Dong(maPhieu, fMa, StringAlignment.Center);
            Ke();

            // --- Thông tin khách và hẹn trả ---
            Dong("Khách: " + tenKH, fThuong);
            Dong("SĐT: " + sdtKH, fThuong);
            Dong("Nhận: " + ngayNhan.ToString("dd/MM/yyyy HH:mm"), fThuong);
            Dong("Hẹn trả: " + ngayHenTra.ToString("dd/MM/yyyy HH:mm"), fDam);
            Dong("Loại: " + (giatNhanh ? "Giặt nhanh" : "Giặt thường"), fThuong);
            Ke();

            // --- Danh sách món ---
            Bang("Món", "SL/Kg", "T.Tiền", fDam);
            foreach (DataRow r in dtMon.Rows)
            {
                decimal kg = Convert.ToDecimal(r["SoKg"]);
                int sl = Convert.ToInt32(r["SoLuong"]);
                string slText = kg > 0 ? kg.ToString("0.##", vn) + " kg" : sl.ToString();

                Bang(r["TenMon"].ToString() ?? "", slText,
                     Convert.ToDecimal(r["ThanhTien"]).ToString("N0", vn), fThuong);

                string gc = r["GhiChu"].ToString() ?? "";
                if (gc != "") Dong("   (" + gc + ")", fNho);
            }
            Ke();

            // --- Tiền ---
            Hai("Tạm tính", tam.ToString("N0", vn), fThuong);
            if (phu > 0) Hai("Phụ thu", phu.ToString("N0", vn), fThuong);
            if (giam > 0) Hai("Giảm giá", "-" + giam.ToString("N0", vn), fThuong);
            Hai("Tổng tiền", tong.ToString("N0", vn), fDam);
            Hai("Đã cọc", coc.ToString("N0", vn), fThuong);
            Hai("Còn lại", (tong - coc).ToString("N0", vn), fDam);
            Ke();

            // --- Cuối phiếu ---
            Dong("Vui lòng mang phiếu khi nhận đồ", fNho, StringAlignment.Center);
            Dong("Cảm ơn quý khách!", fNho, StringAlignment.Center);

            return y + 10f;
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            VePhieu(e.Graphics);
            e.HasMorePages = false;
        }

        // ===== NÚT =====
        private void btnIn_Click(object sender, EventArgs e)
        {
            using var dlg = new PrintDialog { Document = printDoc, UseEXDialog = true };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                printDoc.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không in được phiếu:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}