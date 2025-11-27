using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Data.SqlClient;
using DataAccess;

namespace QLTVCaNhan
{
    public partial class ThongKe : Form
    {

        public ThongKe()
        {
            InitializeComponent();
        }

        private void ThongKe_Load(object sender, EventArgs e)
        {
            LoadTK();
            LoadDocGiaChuaTra();
            LoadChartData();
            LoadChartDocGia();
        }
        private void LoadChartData()
        {
            if (string.IsNullOrEmpty(txtSoLuongSach.Text) || string.IsNullOrEmpty(txtSoLuongChoMuon.Text) || string.IsNullOrEmpty(txtSoLuongCon.Text))
            {
                return;
            }
            if (!int.TryParse(txtSoLuongSach.Text, out int totalBooks) || totalBooks == 0) return;
            if (!int.TryParse(txtSoLuongCon.Text, out int availableBooks)) availableBooks = 0;
            if (!int.TryParse(txtSoLuongChoMuon.Text, out int borrowedBooks)) borrowedBooks = 0;

            chartThongKeSach.Series.Clear();
            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "BookStats",
                IsVisibleInLegend = true,
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
            };

            if (chartThongKeSach.Titles.Count > 0)
            {
                chartThongKeSach.Titles[0].Text = $"Biểu đồ Tình hình Sách (Tổng: {totalBooks})";
                chartThongKeSach.Titles[0].Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            }
            double percentAvailable = (double)availableBooks / totalBooks;
            double percentBorrowed = (double)borrowedBooks / totalBooks;
            series.Points.Add(new DataPoint(0, availableBooks)
            {
                LegendText = "Sách còn",
                Label = percentAvailable.ToString("P0"),
                Color = Color.SeaGreen
            });
            series.Points.Add(new DataPoint(0, borrowedBooks)
            {
                LegendText = "Sách đang mượn",
                Label = percentBorrowed.ToString("P0"),
                Color = Color.Tomato
            });

            series.IsValueShownAsLabel = true;
            chartThongKeSach.Series.Add(series);
        }

        private void LoadDocGiaChuaTra()
        {
            using (SqlConnection conn = new SqlConnection(Ultilitie.ConnectionString))
            {
                conn.Open();
                string query = @"SELECT dg.MaDocGia AS [Mã độc giả], dg.TenDocGia AS [Tên độc giả],s.TenSach AS [Tên sách], gd.SoLuongGD AS [Số lượng mượn],
					DATEDIFF(DAY, gd.NgayTra, GETDATE()) AS [Số ngày trễ]
					FROM GiaoDich gd
					INNER JOIN DocGia dg ON gd.MaDocGia = dg.MaDocGia
					INNER JOIN Sach s ON gd.MaSach = s.MaSach
					WHERE s.TinhTrang = N'Đang cho mượn' AND gd.NgayTra < GETDATE()
				";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDocGiaChuaTra.AutoGenerateColumns = false;

                dgvDocGiaChuaTra.Columns["Column1"].DataPropertyName = "Mã độc giả";
                dgvDocGiaChuaTra.Columns["Column2"].DataPropertyName = "Tên độc giả";
                dgvDocGiaChuaTra.Columns["Column3"].DataPropertyName = "Tên sách";
                dgvDocGiaChuaTra.Columns["Column4"].DataPropertyName = "Số lượng mượn";
                dgvDocGiaChuaTra.Columns["Column5"].DataPropertyName = "Số ngày trễ";
                dgvDocGiaChuaTra.DataSource = dt;
                dgvDocGiaChuaTra.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
        }
        private void LoadTK()
        {
            using (SqlConnection conn = new SqlConnection(Ultilitie.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ChuDe", conn))
                {
                    txtSoLuongChuDe.Text = cmd.ExecuteScalar().ToString();
                }
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM NhaXuatBan", conn))
                {
                    txtSoLuongNXB.Text = cmd.ExecuteScalar().ToString();
                }
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Sach", conn))
                {
                    txtSoLuongSach.Text = cmd.ExecuteScalar().ToString();
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Sach WHERE TinhTrang = N'Đang mượn'", conn))
                {
                    txtSoLuongMuon.Text = cmd.ExecuteScalar().ToString();
                }
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Sach WHERE TinhTrang = N'Đang cho mượn'", conn))
                {
                    txtSoLuongChoMuon.Text = cmd.ExecuteScalar().ToString();
                }

                if (int.TryParse(txtSoLuongSach.Text, out int tongSach) &&
                    int.TryParse(txtSoLuongChoMuon.Text, out int sachDangMuon))
                {
                    txtSoLuongCon.Text = (tongSach - sachDangMuon).ToString();
                }
                else
                {
                    txtSoLuongCon.Text = "0";
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM DocGia", conn))
                {
                    txtSoLuongDocGia.Text = cmd.ExecuteScalar().ToString();
                }

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(DISTINCT gd.MaDocGia) " +
                    "FROM GiaoDich gd " +
                    "JOIN Sach s ON gd.MaSach = s.MaSach " +
                    "WHERE s.TinhTrang = N'Đang cho mượn' AND gd.NgayTra < GETDATE()", conn))
                {
                    txtSoLuongDocGiaChuaTra.Text = cmd.ExecuteScalar().ToString();
                }
            }
        }
        private void LoadChartDocGia()
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(txtSoLuongDocGia.Text) || string.IsNullOrEmpty(txtSoLuongDocGiaChuaTra.Text))
            {
                return;
            }

            // Lấy dữ liệu
            if (!int.TryParse(txtSoLuongDocGia.Text, out int totalReaders)) totalReaders = 0;
            if (!int.TryParse(txtSoLuongDocGiaChuaTra.Text, out int overdueReaders)) overdueReaders = 0;

            // 2. Xóa và khởi tạo Series
            chartDocGia.Series.Clear();

            // Khởi tạo Series cho Tổng số độc giả
            System.Windows.Forms.DataVisualization.Charting.Series totalSeries = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Tổng số độc giả",
                IsVisibleInLegend = true,
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column,
                Color = Color.MidnightBlue
            };

            // Khởi tạo Series cho Độc giả chưa trả (quá hạn)
            System.Windows.Forms.DataVisualization.Charting.Series overdueSeries = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Độc giả chưa trả (Quá hạn)",
                IsVisibleInLegend = true,
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column,
                Color = Color.DarkRed
            };

            // 3. Thêm điểm dữ liệu

            // Thêm điểm cho Tổng số độc giả
            totalSeries.Points.AddY(totalReaders);
            totalSeries.Points[0].AxisLabel = "Tổng Độc giả";
            totalSeries.Points[0].Label = totalReaders.ToString();

            // Thêm điểm cho Độc giả quá hạn
            overdueSeries.Points.AddY(overdueReaders);
            overdueSeries.Points[0].AxisLabel = "Quá hạn";
            overdueSeries.Points[0].Label = overdueReaders.ToString();
            chartDocGia.Titles.Clear();
            Title titleDocGia = new Title("Thống kê Độc giả");
            titleDocGia.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            chartDocGia.Titles.Add(titleDocGia);

            // Thêm Series vào Chart
            chartDocGia.Series.Add(totalSeries);
            chartDocGia.Series.Add(overdueSeries);
            if (chartDocGia.ChartAreas.Count > 0)
            {
                chartDocGia.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                chartDocGia.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
            }
        }
    }
}
