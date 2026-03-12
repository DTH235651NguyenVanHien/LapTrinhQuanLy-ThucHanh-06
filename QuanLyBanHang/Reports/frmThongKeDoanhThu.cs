using Microsoft.Reporting.WinForms;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QuanLyBanHang.Reports.QLBHDataSet;

namespace QuanLyBanHang.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        QLBHDataSet.DanhSachDoanhThuDataTable danhSachDoanhThuDatatable = new QLBHDataSet.DanhSachDoanhThuDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            var danhSachDoanhThu = context.HoaDon_ChiTiet.Select(r => new DanhSachDoanhThu
            {
                ID = r.ID,
                NhanVienID = r.HoaDon.NhanVienID,
                NhanVien = r.HoaDon.NhanVien.HoVaTen,
                KhachHangID = r.HoaDon.KhachHangID,
                KhachHang = r.HoaDon.KhachHang.HoVaTen,
                SanPhamID = r.SanPhamID,
                SanPham = r.SanPham.TenSanPham,
                SoLuong = r.SoLuongBan,
                DonGia = r.DonGiaBan,
            }).ToList();

            danhSachDoanhThuDatatable.Clear();
            foreach (var row in danhSachDoanhThu)
            {
                danhSachDoanhThuDatatable.AddDanhSachDoanhThuRow(row.ID, row.NhanVienID, row.NhanVien, row.KhachHangID, row.KhachHang, row.SanPhamID, row.SanPham, row.SoLuong, row.DonGia);
            }

            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachDoanhThu";
            reportDataSource.Value = danhSachDoanhThuDatatable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            reportViewer.RefreshReport();
        }
    }
}
