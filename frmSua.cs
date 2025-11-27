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
    public partial class frmSua : Form
    {
        // Đối tượng Sách được truyền từ frmQuanLy
        private readonly Sach _sach;
        
        // Khai báo các BL
        private SachBL sachBL = new SachBL();
        private NhaXuatBanBL nhaXuatBanBL = new NhaXuatBanBL(); 
        private ChuDeBL chuDeBL = new ChuDeBL();             
        KeSachBL keSachBL = new KeSachBL();
        private TacGiaBL tacGiaBL = new TacGiaBL();
        public frmSua(Sach sach)
        {
            InitializeComponent();
            _sach = sach; // Nhận sách từ form cha
        }

        private void frmSua_Load(object sender, EventArgs e)
        {
            // Tải dữ liệu cho ComboBox
            LoadComboBoxes();

            // Điền thông tin của sách vào form
            PopulateData();
        }

        
        private void LoadComboBoxes()
        {
            try
            {
                // Tải Nhà Xuất Bản
                cmbNXB.DataSource = nhaXuatBanBL.GetAll();
                cmbNXB.DisplayMember = "TenNXB";
                cmbNXB.ValueMember = "MaNXB";

                // Tải Chủ Đề
                cmbChuDe.DataSource = chuDeBL.GetAll();
                cmbChuDe.DisplayMember = "TenChuDe";
                cmbChuDe.ValueMember = "MaChuDe";

                // Tải kệ sách
                cmbKeSach.DataSource = keSachBL.GetAll();
                cmbKeSach.DisplayMember = "TenKeSach";
                cmbKeSach.ValueMember = "MaKeSach";

                cmbTacGia.DataSource = tacGiaBL.GetAll();
                cmbTacGia.DisplayMember = "TenTacGia";
                cmbTacGia.ValueMember = "MaTacGia";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu NXB/Chủ đề: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void PopulateData()
        {
            txtMaSach.Text = _sach.MaSach;
            txtTenSach.Text = _sach.TenSach;

          
            if (_sach.MaNXB != null)
            {
                cmbNXB.SelectedValue = _sach.MaNXB;
            }
            if (_sach.MaChuDe != null)
            {
                cmbChuDe.SelectedValue = _sach.MaChuDe;
            }
            if (_sach.MaKeSach != null)
            {
                cmbKeSach.SelectedValue = _sach.MaKeSach;
            }
            

           
            if (_sach.NamXuatBan >= numNamXB.Minimum && _sach.NamXuatBan <= numNamXB.Maximum)
            {
                numNamXB.Value = _sach.NamXuatBan;
            }

            // Đảm bảo số lượng không nằm ngoài dải
            if (_sach.SoLuong >= numSoLuong.Minimum && _sach.SoLuong <= numSoLuong.Maximum)
            {
                numSoLuong.Value = _sach.SoLuong;
            }
            if (_sach.MaTacGia != null)
            {
                cmbTacGia.SelectedValue = _sach.MaTacGia;
            }
            txtMoTa.Text = _sach.MoTa;

            // Tình trạng là ReadOnly, chỉ hiển thị
            txtTinhTrang.Text = _sach.TinhTrang;
            if (_sach.TinhTrang == "Đang mượn")
            {
                label8.Text = "Đang mượn:";
                numSoLuong.Enabled = false;
            }
            else if (_sach.TinhTrang == "Đang cho mượn")
            {
                label8.Text = "Còn lại:";
                numSoLuong.Enabled = false;
            }
            else // "Có sẵn"
            {
                label8.Text = "Số lượng:";
                numSoLuong.Enabled = true; // Chỉ cho sửa khi "Có sẵn"
            }
        }


        private bool CollectData()
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtTenSach.Text))
            {
                MessageBox.Show("Tên sách không được để trống.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbNXB.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Nhà xuất bản.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbChuDe.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Chủ đề.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbTacGia.SelectedValue != null)
            {
                _sach.MaTacGia = cmbTacGia.SelectedValue.ToString();
            }
            else
            {
                
                MessageBox.Show("Vui lòng chọn Tác giả từ danh sách.", "Lỗi");
                return false;
            }
            if (cmbTacGia.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Tác giả.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Thu thập
            _sach.TenSach = txtTenSach.Text.Trim();
            _sach.MaNXB = cmbNXB.SelectedValue.ToString();
            _sach.MaChuDe = cmbChuDe.SelectedValue.ToString();
            _sach.NamXuatBan = (int)numNamXB.Value;
            _sach.MaKeSach = cmbKeSach.SelectedValue.ToString();
            _sach.SoLuong = (int)numSoLuong.Value;
            _sach.MoTa = txtMoTa.Text.Trim();
            if (numSoLuong.Enabled)
            {
                _sach.SoLuong = (int)numSoLuong.Value;
            }
            // Không thu thập Tình trạng, vì nó là ReadOnly

            return true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (CollectData())
            {
                try
                {
                    // Gọi BL (Action = 1)
                    sachBL.Update(_sach);

                    MessageBox.Show("Cập nhật thông tin sách thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}