using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLogic;
using DataAccess;
using Microsoft.Data.SqlClient;
namespace QLTVCaNhan
{
    public partial class frmQuanLy : Form
    {
       
        public frmQuanLy()
        {
            InitializeComponent();
            panelMenu.Width = MENU_COLLAPSED_WIDTH;
        }
        List<Sach> listSach = new List<Sach>();
        Sach sachCurrent = new Sach();
        private MuonTraBL muonTraBL = new MuonTraBL();
        private int _rightClickedRow = -1;
        private SachBL sachBL = new SachBL();
        const int MENU_EXPANDED_WIDTH = 200;

        private Form currentChildForm = null;
        const int MENU_COLLAPSED_WIDTH = 40;
        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmQuanLy_Load(object sender, EventArgs e)
        {
            RefreshData();
            LoadSearchComboBox();
            SetSachControlsVisibility(true);
        }
        private void LoadSach()
        {
            SachBL sachBL = new SachBL();
            listSach = sachBL.GetAll();
            BindSachToGrid(listSach);

        }
        private void BindSachToGrid(List<Sach> dataSource)
        {
            // Do not auto-create columns — use columns defined in Designer
            dgvBooks.AutoGenerateColumns = false;

            // Clear existing rows (keeps defined columns)
            dgvBooks.Rows.Clear();

            // Dùng dataSource (danh sách đầu vào) thay vì listSach
            if (dataSource == null) return;

            foreach (var s in dataSource) // Dùng dataSource
            {
                // Map properties to the columns order defined in Designer.
                dgvBooks.Rows.Add(new object[]
                {
           s.MaSach ?? string.Empty,
           s.TenSach ?? string.Empty,
           s.TenChuDe ?? string.Empty,
           s.TenTacGia ?? string.Empty,
           s.TenNXB ?? string.Empty,
           s.NamXuatBan,
           s.TinhTrang ?? string.Empty,
           s.ViTri ?? string.Empty,
           s.MoTa ?? string.Empty
                });
            }
        }
        private string selectedMaSach = string.Empty;
        private void dgvBooks_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            // 1. Kiểm tra phải chuột và có click vào dòng hợp lệ không
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                // === MẤU CHỐT: LƯU LẠI DÒNG VỪA CLICK ===
                _rightClickedRow = e.RowIndex;

                // 2. Chọn dòng đó (code này của bạn đã có)
                dgvBooks.ClearSelection();
                dgvBooks.Rows[e.RowIndex].Selected = true;

                // 3. Hiển thị Context Menu (code này của bạn đã có)
                menuMuonTra.Show(Cursor.Position);
            }
        }
        private void RefreshData()
        {

            LoadSach();
            LoadKeSachControls();
        }

        private void quảnLýMượntrảToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_rightClickedRow < 0 || _rightClickedRow >= dgvBooks.Rows.Count)
            {
                MessageBox.Show("Vui lòng nhấp chuột phải vào một cuốn sách...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Sach sach = null;
            var sachBL = new SachBL();
            string maSach = dgvBooks.Rows[_rightClickedRow].Cells["colMaSach"].Value?.ToString(); // Giả sử tên cột là 'colMaSach'

            if (string.IsNullOrWhiteSpace(maSach))
            {
                // Fallback: dùng object trong listSach
                if (_rightClickedRow >= 0 && _rightClickedRow < listSach.Count)
                {
                    sach = listSach[_rightClickedRow];
                }
            }
            else
            {
                try
                {
                    // Thử load chi tiết bằng BL
                    sach = sachBL.GetByMaSach(maSach);
                }
                catch { sach = null; }
            }

            // Fallback cuối cùng nếu GetByMaSach thất bại
            if (sach == null && _rightClickedRow >= 0 && _rightClickedRow < listSach.Count)
            {
                sach = listSach[_rightClickedRow];
            }


            if (sach == null)
            {
                MessageBox.Show("Không thể lấy thông tin sách để quản lý mượn trả.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _rightClickedRow = -1;
                return;
            }

            
            MuonTra activeLoan = null;
            try
            {
                // Dùng BL để lấy giao dịch mượn MỚI NHẤT mà CHƯA TRẢ
                activeLoan = muonTraBL.GetLatestActiveMuonTra(sach.MaSach);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra lịch sử mượn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Vẫn tiếp tục để cho phép mượn mới
            }

            // === TRUYỀN CẢ 2 ĐỐI TƯỢNG SANG FORM MƯỢN TRẢ ===
            using (var f = new frmMuonTra(sach, activeLoan)) // <-- Truyền thêm activeLoan
            {
                var dr = f.ShowDialog(this);
                if (dr == DialogResult.OK)
                {
                    try
                    {
                        // Cập nhật lại số lượng sách sau khi Mượn/Trả
                        // (Vì frmMuonTra đã sửa _sach.SoLuong trong bộ nhớ)
                        sachBL.Update(sach);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi cập nhật dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Reload view để cập nhật số lượng trên grid
                    
                    RefreshData();
                }
            }
            _rightClickedRow = -1;
        }

        private void sửaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_rightClickedRow < 0 || _rightClickedRow >= dgvBooks.Rows.Count)
            {
                MessageBox.Show("Vui lòng nhấp chuột phải vào một cuốn sách...", "Thông báo");
                return;
            }

            Sach sach = null;
            try
            {
                // Lấy MaSach từ DataGridView
                string maSach = dgvBooks.Rows[_rightClickedRow].Cells["colMaSach"].Value?.ToString();
                if (string.IsNullOrWhiteSpace(maSach))
                {
                    // Fallback (Nếu MaSach trống)
                    sach = listSach[_rightClickedRow];
                }
                else
                {
                    // Lấy chi tiết sách (đã bao gồm MaNXB, MaChuDe)
                    sach = sachBL.GetByMaSach(maSach);
                }

                if (sach == null)
                {
                    MessageBox.Show("Không thể tải thông tin sách.", "Lỗi");
                    return;
                }

                // Mở frmSua và truyền sách vào
                using (var f = new frmSua(sach))
                {
                    var dr = f.ShowDialog(this);
                    if (dr == DialogResult.OK)
                    {

                        RefreshData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form Sửa: " + ex.Message, "Lỗi");
            }

            _rightClickedRow = -1;
        }

        private void btnChuDe_Click(object sender, EventArgs e)
        {

        }
        #region Giao diện menu động
        private void timerCollapse_Tick(object sender, EventArgs e)
        {
            if (panelMenu.Width > MENU_COLLAPSED_WIDTH)
            {
                panelMenu.Width -= 25; // Bước nhảy nhanh
            }
            else
            {
                // Khi xong...
                panelMenu.Width = MENU_COLLAPSED_WIDTH;
                timerCollapse.Stop();

                // "Tan băng" panel chính.
                panelMain.ResumeLayout(false);
            }
        }

        private void timerExpand_Tick(object sender, EventArgs e)
        {
            if (panelMenu.Width < MENU_EXPANDED_WIDTH)
            {
                panelMenu.Width += 25; // Bước nhảy nhanh
            }
            else
            {
                // Khi xong...
                panelMenu.Width = MENU_EXPANDED_WIDTH;
                timerExpand.Stop();

                // Hiện chữ
                btnChuDe.Text = "  Chủ đề";
                btnTacGia.Text = "  Tác giả";
                btnNhaXuatBan.Text = "  Nhà xuất bản";
                btnDocGia.Text = "  Độc giả";
                btnSach.Text = "  Sách";
                btnKeSach.Text = "  Kệ sách";
                // ... (các button khác) ...

                // "Tan băng" panel chính. Nó sẽ vẽ lại 1 lần duy nhất.
                panelMain.ResumeLayout(false);
            }
        }
        private void SetButtonAlignment(HorizontalAlignment alignment)
        {
            // Lặp qua tất cả control là Button trong panelMenu
            foreach (Button btn in panelMenu.Controls.OfType<Button>())
            {
                if (alignment == HorizontalAlignment.Left)
                {
                    // Căn icon và chữ sang trái
                    btn.ImageAlign = ContentAlignment.MiddleLeft;
                    btn.TextAlign = ContentAlignment.MiddleLeft; // Căn chữ cũng sang trái
                                                                 // Đệm bên trái để chữ cách icon
                    btn.Padding = new Padding(10, 0, 0, 0);
                }
                else // Center
                {
                    // Căn icon ra giữa
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.TextAlign = ContentAlignment.MiddleCenter; // Căn chữ ra giữa
                    btn.Padding = new Padding(0); // Reset đệm
                }
            }
        }

        private void panelMenu_MouseEnter(object sender, EventArgs e)
        {
            timerCollapse.Stop();

            // Tạm "đóng băng" panel chính TRƯỚC KHI animation
            // Đây là bước quan trọng nhất
            panelMain.SuspendLayout();

            // Căn lề 1 lần
            SetButtonAlignment(HorizontalAlignment.Left);

            timerExpand.Start();
        }

        private void panelMenu_MouseLeave(object sender, EventArgs e)
        {
            timerExpand.Stop();

            // Tạm "đóng băng" panel chính TRƯỚC KHI animation
            panelMain.SuspendLayout();

            // Ẩn chữ và căn giữa 1 lần
            SetButtonAlignment(HorizontalAlignment.Center);
            btnChuDe.Text = "";
            btnTacGia.Text = "";
            btnDocGia.Text = "";
            btnNhaXuatBan.Text = "";
            btnSach.Text = "";
            btnKeSach.Text = "";
            // ... (các button khác) ...

            timerCollapse.Start();
        }
        private void OpenChildForm(Form childForm)
        {
            panelMain.SuspendLayout();
            // 1. Đóng form con cũ (nếu có)
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }

            //ẨN CÁC CONTROL CỦA "SÁCH" ĐI ===
            SetSachControlsVisibility(false);

            // 2. Mở form con mới
            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.FormClosed += new FormClosedEventHandler(ChildForm_FormClosed);
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            panelMain.ResumeLayout(true);
        }

        private void btnSach_Click(object sender, EventArgs e)
        {
            
        }
        #endregion
        private void xóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dòng hợp lệ
            if (_rightClickedRow < 0 || _rightClickedRow >= dgvBooks.Rows.Count)
            {
                MessageBox.Show("Vui lòng nhấp chuột phải vào một cuốn sách để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Sach sachCanXoa = null;
            try
            {
                // 2. Lấy thông tin sách
                sachCanXoa = listSach[_rightClickedRow];
                if (sachCanXoa == null)
                {
                    MessageBox.Show("Không thể tìm thấy thông tin sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                
                
                MuonTra activeLoan = muonTraBL.GetLatestActiveMuonTra(sachCanXoa.MaSach);

                if (activeLoan != null)
                {
                    // Nếu tìm thấy một giao dịch đang mượn (chưa trả)
                    MessageBox.Show(
                        $"Không thể xóa sách '{sachCanXoa.TenSach}'.\n\n" +
                        $"Sách này đang được độc giả mượn (từ ngày: {activeLoan.NgayMuon.ToShortDateString()}).\n" +
                        $"Vui lòng quản lý trả sách trước khi xóa.",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    _rightClickedRow = -1; // Reset
                    return; // Dừng lại, không cho xóa
                }
              

                // 4. HỎI XÁC NHẬN (Chỉ hỏi khi sách KHÔNG đang được mượn)
                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa sách:\n\n{sachCanXoa.TenSach}?",
                    "Xác nhận xóa sách",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                // 5. THỰC HIỆN XÓA NẾU ĐỒNG Ý
                if (confirm == DialogResult.Yes)
                {
                    int result = sachBL.Delete(sachCanXoa);

                    if (result > 0)
                    {
                        MessageBox.Show("Đã xóa sách thành công.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshData();
                    }
                    else
                    {
                        MessageBox.Show("Xóa sách thất bại. Không có dòng nào trong CSDL bị ảnh hưởng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                // Bắt các lỗi chung
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 6. Dọn dẹp
                _rightClickedRow = -1;
            }
        }

        private void btnSach_Click_1(object sender, EventArgs e)
        {
            if (currentChildForm != null)
            {
                // 1. Chỉ cần đóng Form con
                currentChildForm.Close();
                currentChildForm = null;

                
            }
        }
        #region Xử lý kệ sách
        private void ucKeSach_Clicked(object sender, EventArgs e)
        {
            // 1. Lấy control đã được click
            ucKeSach clickedControl = sender as ucKeSach;
            if (clickedControl == null) return;

            // 2. Lấy MaKeSach từ property của nó
            string maKeSach = clickedControl.MaKeSach;

            if (maKeSach == "ALL")
            {
                // 3. Nếu là "Tất cả", bind danh sách gốc
                BindSachToGrid(listSach);
            }
            else
            {
                // 4. Nếu là kệ cụ thể, lọc listSach
                // (Giả sử bạn đã tạo bảng KeSach và cập nhật model Sach)
                List<Sach> filteredList = listSach
                    .Where(s => s.MaKeSach == maKeSach)
                    .ToList();

                // 5. Bind danh sách đã lọc
                BindSachToGrid(filteredList);
            }
        }
        private void LoadKeSachControls()
        {
            flpViTri.Controls.Clear();
            if (listSach == null) return; // Cần listSach để tính toán

            // 1. TÍNH TOÁN: Lấy tổng số lượng (SUM) cho mỗi kệ
            var soLuongTheoKe = listSach
                // *** SỬA LỖI: LỌC BỎ SÁCH BỊ NULL MaKeSach TRƯỚC KHI GROUP ***
                .Where(s => s.MaKeSach != null)
                .GroupBy(s => s.MaKeSach) // Nhóm theo Mã Kệ Sách
                .ToDictionary(
                    g => g.Key,                    // Key là MaKeSach
                    g => g.Sum(s => s.SoLuong)     // Value là TỔNG SoLuong của nhóm đó
                );

            // 2. Lấy danh sách tên Kệ (từ KeSachBL)
            KeSachBL keSachBL = new KeSachBL();
            List<KeSach> tatCaKeSach = keSachBL.GetAll();

            // 3. TẠO NÚT "TẤT CẢ"
            ucKeSach ucAll = new ucKeSach();
            int tongTatCaSach = soLuongTheoKe.Values.Sum(); // Tính tổng của tất cả
            ucAll.SetData("ALL", "Tất cả sách", tongTatCaSach);

            // *** Đăng ký "lắng nghe" sự kiện Click ***
            ucAll.KeSachClicked += new EventHandler(ucKeSach_Clicked);
            flpViTri.Controls.Add(ucAll);

            // 4. TẠO CÁC NÚT KỆ SÁCH
            foreach (var ke in tatCaKeSach)
            {
                ucKeSach uc = new ucKeSach();

                // Lấy số lượng từ Dictionary, nếu không có thì là 0
                int soLuong = 0;
                // (Dòng này bây giờ đã an toàn vì ke.MaKeSach (từ bảng KeSach)
                // không thể là null vì nó là Khóa chính)
                soLuongTheoKe.TryGetValue(ke.MaKeSach, out soLuong);

                // Bơm dữ liệu vào UserControl
                uc.SetData(ke.MaKeSach, ke.TenKeSach, soLuong);

                // *** Đăng ký "lắng nghe" sự kiện Click ***
                uc.KeSachClicked += new EventHandler(ucKeSach_Clicked);
                flpViTri.Controls.Add(uc);
            }
        }
        #endregion
        #region Tìm kiếm sách
        private void LoadSearchComboBox()
        {
            cmbSearchType.Items.Clear();

            
            cmbSearchType.Items.Add("Tất cả");

            // Thêm các mục CẦN NHẬP LIỆU
            cmbSearchType.Items.Add("Tên sách");
            cmbSearchType.Items.Add("Chủ đề");
            cmbSearchType.Items.Add("Tác giả");
            cmbSearchType.Items.Add("Nhà xuất bản");
            cmbSearchType.Items.Add("Năm xuất bản");

            // Thêm các mục CHỈ CẦN CHỌN
            cmbSearchType.Items.Add("Có sẵn");
            cmbSearchType.Items.Add("Đang cho mượn");
            cmbSearchType.Items.Add("Đang mượn");

            
            cmbSearchType.SelectedItem = "Tất cả";
            txtSearchTerm.Enabled = true; 
        }
        private void ApplyFilter()
        {
            // Cần listSach (đã tải trong RefreshData) để lọc
            if (listSach == null) return;

            string searchType = cmbSearchType.SelectedItem?.ToString() ?? "Tên sách";

            // *** SỬA LỖI Ở ĐÂY ***
            // Chuyển từ khóa sang chữ HOA 1 lần duy nhất để tối ưu
            string searchTerm = txtSearchTerm.Text.Trim().ToUpperInvariant();

            // Bắt đầu với toàn bộ danh sách
            IEnumerable<Sach> query = listSach;

            // 1. Lọc dựa trên loại tìm kiếm
            switch (searchType)
            {
                case "Tất cả":
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query = query.Where(s =>
                            (s.TenSach != null && s.TenSach.ToUpperInvariant().Contains(searchTerm)) ||
                            (s.TenChuDe != null && s.TenChuDe.ToUpperInvariant().Contains(searchTerm)) ||
                            (s.TenTacGia != null && s.TenTacGia.ToUpperInvariant().Contains(searchTerm)) ||
                            (s.TenNXB != null && s.TenNXB.ToUpperInvariant().Contains(searchTerm)) ||
                            (s.NamXuatBan.ToString().Contains(searchTerm))
                        );
                    }
                    // Nếu searchTerm rỗng, 'query' vẫn là 'listSach' (hiển thị tất cả)
                    break;
                case "Tên sách":
                    if (!string.IsNullOrEmpty(searchTerm))
                        // Chuyển cột TenSach sang chữ HOA rồi so sánh
                        query = query.Where(s => s.TenSach != null && s.TenSach.ToUpperInvariant().Contains(searchTerm));
                    break;
                case "Chủ đề":
                    if (!string.IsNullOrEmpty(searchTerm))
                        query = query.Where(s => s.TenChuDe != null && s.TenChuDe.ToUpperInvariant().Contains(searchTerm));
                    break;
                case "Tác giả":
                    if (!string.IsNullOrEmpty(searchTerm))
                        query = query.Where(s => s.TenTacGia != null && s.TenTacGia.ToUpperInvariant().Contains(searchTerm));
                    break;
                case "Nhà xuất bản":
                    if (!string.IsNullOrEmpty(searchTerm))
                        query = query.Where(s => s.TenNXB != null && s.TenNXB.ToUpperInvariant().Contains(searchTerm));
                    break;
                case "Năm xuất bản":
                    if (!string.IsNullOrEmpty(searchTerm))
                        // searchTerm đã là chữ hoa, nhưng NamXuatBan là số, 
                        // nên chúng ta dùng .ToString() và không cần .ToUpper()
                        query = query.Where(s => s.NamXuatBan.ToString().Contains(searchTerm));
                    break;

                // === CÁC TRƯỜNG HỢP CHỈ CẦN CHỌN ===
                // (Những dòng này không bị lỗi, giữ nguyên)
                case "Có sẵn":
                    query = query.Where(s => s.TinhTrang == "Có sẵn");
                    break;
                case "Đang cho mượn":
                    query = query.Where(s => s.TinhTrang == "Đang cho mượn");
                    break;
                case "Đang mượn":
                    query = query.Where(s => s.TinhTrang == "Đang mượn");
                    break;
            }

            // 2. Cập nhật GridView với kết quả đã lọc
            BindSachToGrid(query.ToList());
        }

        private void cmbSearchType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = cmbSearchType.SelectedItem?.ToString();

            // Kiểm tra xem có phải loại "chỉ cần chọn" không
            bool isSpecialType = (selectedType == "Có sẵn" ||
                                  selectedType == "Đang cho mượn" ||
                                  selectedType == "Đang mượn");

            if (isSpecialType)
            {
                txtSearchTerm.Text = ""; // Xóa text
                txtSearchTerm.Enabled = false; // Khóa text box
                ApplyFilter(); // Lọc ngay lập tức
            }
            else
            {
                txtSearchTerm.Enabled = true; // Mở khóa text box

                // Nếu TextBox đang có sẵn chữ, lọc luôn
                if (!string.IsNullOrEmpty(txtSearchTerm.Text))
                {
                    ApplyFilter();
                }
            }
        }
        
        private void txtSearchTerm_TextChanged(object sender, EventArgs e)
        {
            
            if (txtSearchTerm.Enabled)
            {
                ApplyFilter();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbSearchType.SelectedItem = "Tất cả";

            
            txtSearchTerm.Text = "";
            RefreshData();
        }
        #endregion
        /// <param name="visible"></param>
        private void SetSachControlsVisibility(bool visible)
        {
            // (Thêm tên các control của bạn vào đây)

            dgvBooks.Visible = visible;
            flpViTri.Visible = visible; // GroupBox chứa các kệ sách

           
            pnSearch.Visible = visible; // GroupBox chứa ComboBox/TextBox tìm kiếm
            btnAdd.Visible = visible; // Nút "Nhập sách"
            btnStats.Visible = visible; // Nút "Thống kê"
        }
        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            
            RefreshData();

            ShowSachControls();
        }
        private void ShowSachControls()
        {
            panelMain.SuspendLayout();
            SetSachControlsVisibility(true);
            panelMain.ResumeLayout(true);
        }
        private void btnTacGia_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLTacGia());
        }

        private void btnChuDe_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLChuDe());
        }

        private void btnDocGia_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLDocGia());
        }

        private void btnNhaXuatBan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLNXB());
        }

        private void btnKeSach_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLKS());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ThongKe tk = new ThongKe();
            tk.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            using (frmThemSach f = new frmThemSach())
            {
                
                var result = f.ShowDialog();

               
                if (result == DialogResult.OK)
                {
                    
                    RefreshData();
                }
            }
        }
    }
}
