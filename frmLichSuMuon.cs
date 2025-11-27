using BusinessLogic;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QLTVCaNhan
{
    public partial class frmLichSuMuon : Form
    {
        private readonly string _maSach;
        private readonly string _tenSach;
        private MuonTraBL muonTraBL = new MuonTraBL();

        /// <summary>
        /// Constructor: Nhận Mã Sách và Tên Sách từ frmQuanLy
        /// </summary>
        public frmLichSuMuon(string maSach, string tenSach)
        {
            InitializeComponent();
            _maSach = maSach;
            _tenSach = tenSach;
        }

        /// <summary>
        /// Khi Form được tải lên
        /// </summary>
        private void frmLichSuMuon_Load(object sender, EventArgs e)
        {
            // Cập nhật Tiêu đề Form và Label
            this.Text = $"Lịch sử: {_tenSach}";
            this.lblTitle.Text = $"Lịch sử Giao dịch cho sách:\r\n{_tenSach}";

            // Tải dữ liệu vào Grid
            LoadHistory();
        }

        /// <summary>
        /// Tải dữ liệu từ BL/DA và hiển thị lên DataGridView
        /// </summary>
        private void LoadHistory()
        {
            try
            {
                // Tắt AutoGenerateColumns (đã set trong Designer nhưng để đây cho chắc)
                dgvLichSu.AutoGenerateColumns = false;

                // Gọi BL để lấy danh sách lịch sử
                //List<MuonTra> history = muonTraBL.GetLichSuByMaSach(_maSach);

                // Gán nguồn dữ liệu
                //dgvLichSu.DataSource = history;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử giao dịch: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xử lý nút Đóng
        /// </summary>
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}