using BusinessLogic;
using DataAccess;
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
    public partial class frmDangNhap : Form
    {
        private TaiKhoanBL taiKhoanBL = new TaiKhoanBL();
        public frmDangNhap()
        {
           
            InitializeComponent();
            // Code placeholder của bạn
            txt_UserName.Text = "Tài khoản";
            txt_UserName.ForeColor = Color.Gray;
            txt_Password.Text = "Mật khẩu";
            txt_Password.ForeColor = Color.Gray;
            txt_Password.PasswordChar = '\0';
        }

        private void txt_UserName_Enter(object sender, EventArgs e)
        {
            if (txt_UserName.Text == "Tài khoản")
            {
                txt_UserName.Text = string.Empty;
                txt_UserName.ForeColor = Color.Black;
            }
        }

        private void txt_UserName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_UserName.Text.Trim()))
            {
                txt_UserName.Text = "Tài khoản";
                txt_UserName.ForeColor = Color.Gray;
            }
        }

        private void txt_Password_Enter(object sender, EventArgs e)
        {
            if (txt_Password.Text == "Mật khẩu")
            {
                txt_Password.Text = string.Empty;
                txt_Password.ForeColor = Color.Black;
                if (Ck_ShowPassword.Checked == false)
                {
                    txt_Password.PasswordChar = '*';
                }
            }
        }

        private void txt_Password_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_Password.Text.Trim()))
            {
                txt_Password.Text = "Mật khẩu";
                txt_Password.ForeColor = Color.Gray;
                txt_Password.PasswordChar = '\0';
            }
        }
      
        private void Ck_ShowPassword_Click(object sender, EventArgs e)
        {
            if (Ck_ShowPassword.Checked == true)
            {
                txt_Password.PasswordChar = '\0';
            }
            else
            {
                txt_Password.PasswordChar = '*';
            }
            if (txt_Password.Text == "Mật khẩu")
            {
                txt_Password.PasswordChar = '\0';
            }
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            // === LỖI CỦA BẠN LÀ DO THIẾU 2 DÒNG NÀY ===
            string userName = txt_UserName.Text.Trim();
            string passWord = txt_Password.Text.Trim();
            // ==========================================

            // 1. Kiểm tra placeholder
            if (userName == "Tài khoản" || string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("Vui lòng nhập Tên tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_UserName.Focus();
                return;
            }

            if (passWord == "Mật khẩu" || string.IsNullOrEmpty(passWord))
            {
                MessageBox.Show("Vui lòng nhập Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Password.Focus();
                return;
            }

            // 2. Gọi BLL trong try...catch
            try
            {
                // 3. Gọi BLL, hàm Login sẽ trả về DTO (nếu thành công) hoặc null (nếu thất bại)
                // (Hai biến 'userName' và 'passWord' ở trên sẽ được dùng ở đây)
                TaiKhoanDTO taiKhoan = taiKhoanBL.Login(userName, passWord);

                // 4. Kiểm tra kết quả
                if (taiKhoan != null) // Nếu KHÔNG null -> Đăng nhập thành công!
                {
                    // 5. Lưu thông tin (Trung, Thuận, Quang) vào phiên đăng nhập
                    PhienDangNhap.DangNhap(taiKhoan);

                    // 6. Ẩn Form Đăng nhập
                    this.Hide();

                    // 7. Mở Form Quản Lý
                    frmQuanLy f = new frmQuanLy();
                    f.ShowDialog();

                    // 8. (Sau khi Form Quản lý đóng) Hiện lại Form Đăng nhập
                    this.Show();
                }
                else // Nếu taiKhoan là null -> Sai thông tin
                {
                    MessageBox.Show("Sai tên tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // 9. Bắt các lỗi nghiêm trọng (ví dụ: sai chuỗi kết nối CSDL)
                MessageBox.Show("Đã xảy ra lỗi kết nối: " + ex.Message, "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmDangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có thực sự muốn thoát chương trình?", "Thông báo", MessageBoxButtons.OKCancel)
               != System.Windows.Forms.DialogResult.OK)
            {
                e.Cancel = true;
            }
        }

        private void frmDangNhap_Paint(object sender, PaintEventArgs e)
        {
            panel.BackColor = Color.FromArgb(100, 255, 255, 255); // đen trong suốt
        }

      
    }
}

