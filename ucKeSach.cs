using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLTVCaNhan
{
    public partial class ucKeSach : UserControl
    {
        public ucKeSach()
        {
            InitializeComponent();

            // Gán sự kiện click cho TẤT CẢ control con
            // để đảm bảo click vào đâu cũng nhận
            this.Click += new System.EventHandler(this.Control_Click);
            this.lblTenKe.Click += new System.EventHandler(this.Control_Click); // Giả sử tên là lblTenKe
            this.lblSoLuong.Click += new System.EventHandler(this.Control_Click); // Giả sử tên là lblSoLuong
            this.pictureBox1.Click += new System.EventHandler(this.Control_Click); // Giả sử tên là picHinhAnh
        }

        // --- 1. Properties ---
        public string MaKeSach { get; private set; }
        public string TenKeSach { get; private set; }
        public int TongSoLuong { get; private set; }

        // --- 2. Public Event (Quan trọng nhất) ---
        // frmQuanLy sẽ "lắng nghe" sự kiện này
        public event EventHandler KeSachClicked;

        // --- 3. Hàm SetData ---
        public void SetData(string maKe, string tenKe, int soLuong)
        {
            this.MaKeSach = maKe;
            this.TenKeSach = tenKe;
            this.TongSoLuong = soLuong;

            // Cập nhật giao diện
            // (Thay tên Label của bạn cho phù hợp)
            lblTenKe.Text = this.TenKeSach;
            lblSoLuong.Text = $"Số lượng: {this.TongSoLuong}";
        }

        // --- 4. Hàm Click nội bộ ---
        // Khi bất kỳ control nào (Label, PictureBox, Nền) được click...
        private void Control_Click(object sender, EventArgs e)
        {
            // ... nó sẽ kích hoạt sự kiện KeSachClicked
            // và gửi "this" (chính UserControl này) ra ngoài
            KeSachClicked?.Invoke(this, e);
        }

    }
}
