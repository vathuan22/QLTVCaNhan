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
    public partial class frmMuonTra : Form
    {
        private readonly Sach _sach;
        private DocGiaBL docGiaBL = new DocGiaBL();
        private List<DocGia> _listDocGia = new List<DocGia>();
        Sach currentSach = new Sach();
        private readonly MuonTra _activeLoan;
        private bool isFormDirty = false;
        private SachBL sachBL = new SachBL();
        private MuonTraBL muonTraBL = new MuonTraBL();
        public frmMuonTra(Sach sach, MuonTra activeLoan)
        {
            InitializeComponent();

            if (sach == null)
            {
                MessageBox.Show("Lỗi tải thông tin sách.", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }
            LoadComboBoxData();
            _sach = sach;
            _activeLoan = activeLoan; // Lưu lại giao dịch

            InitializeRuntimeValues();
        }

        private void InitializeRuntimeValues()
        {
            // (Đặt một giá trị lớn hợp lý)
            numQuantity.Maximum = 100000;
            txtBookTitle.Text = $"{_sach.TenSach}";

            // Đặt Tình trạng mặc định nếu bị null
            if (string.IsNullOrWhiteSpace(_sach.TinhTrang))
            {
                _sach.TinhTrang = "Có sẵn";
            }

            // === PHÂN LOẠI DỰA TRÊN TÌNH TRẠNG SÁCH ===
            // Chấp nhận tất cả các biến thể từ ngữ
            if (_sach.TinhTrang == "Đang cho mượn" || _sach.TinhTrang == "Đang mượn" ||
                _sach.TinhTrang == "Mượn" || _sach.TinhTrang == "Cho mượn")
            {
                // === CHẾ ĐỘ 3: TRẢ SÁCH / CẬP NHẬT ===
                this.Text = "Cập nhật / Trả Giao Dịch";

                // (Kiểm tra _activeLoan)
                if (_activeLoan == null)
                {
                    MessageBox.Show("Lỗi: Tình trạng sách là 'Mượn' nhưng không tìm thấy giao dịch active.", "Lỗi Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // --- SỬA LỖI CRASH: Dùng cờ thay vì Close() trực tiếp ---
                    // (Giả sử bạn đã khai báo biến '_initializationFailed' ở đầu class)
                    // _initializationFailed = true; 

                    // Nếu chưa khai báo cờ, giữ nguyên dòng dưới nhưng cẩn thận:
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    return;
                }

                // === SỬA LỖI QUAN TRỌNG: CHUẨN HÓA CHUỖI SO SÁNH ===
                string loaiGD = _activeLoan.LoaiGiaoDich != null ? _activeLoan.LoaiGiaoDich.Trim() : "";

                // Kiểm tra cả "Mượn" (từ frmThemSach) VÀ "Đang mượn" (dữ liệu cũ)
                if (loaiGD == "Mượn" || loaiGD == "Đang mượn")
                {
                    // --- UI: MÌNH ĐI MƯỢN SÁCH ---
                    lblAvailable.Text = $"Số lượng đang mượn: {_sach.SoLuong}";
                    lblAvailable.Visible = true;

                    if (cmbMode.Items.Count > 1) cmbMode.SelectedIndex = 1; // Chọn "Mượn"
                }
                else // Trường hợp còn lại: "Cho mượn"
                {
                    // --- UI: MÌNH CHO NGƯỜI KHÁC MƯỢN ---
                    lblAvailable.Text = $"Số lượng còn lại: {_sach.SoLuong}";
                    lblAvailable.Visible = true;

                    if (cmbMode.Items.Count > 0) cmbMode.SelectedIndex = 0; // Chọn "Cho mượn"
                }

                // 2. Điền thông tin
                cmbDocGia.SelectedValue = _activeLoan.MaDocGia;
                txtContact.Text = _activeLoan.LienLac;
                dtpDate.Value = _activeLoan.NgayMuon;
                dtpDue.Value = _activeLoan.NgayTra;

                numQuantity.Minimum = 1;
                numQuantity.Maximum = _activeLoan.SoLuongGD;
                numQuantity.Value = _activeLoan.SoLuongGD;

                // 3. Cấu hình nút
                btnTra.Enabled = true;
                btnSave.Enabled = false;
                isFormDirty = false;

                // 4. Cấu hình control
                cmbMode.Enabled = false;
                dtpDate.Enabled = false;
                numQuantity.Enabled = true;

                // MỞ KHÓA CHO YÊU CẦU SỬA
                cmbDocGia.Enabled = true;
                txtContact.Enabled = true;
                txtContact.ReadOnly = true;
                dtpDue.Enabled = true;

                // 5. Gắn sự kiện
                AttachDirtyHandlers();
            }
            else // (Tình Trạng là "Có sẵn")
            {
                // === CHẾ ĐỘ 1: CHO MƯỢN MỚI ===
                this.Text = "Tạo Giao Dịch (Cho mượn)";
                lblAvailable.Text = $"Số lượng còn lại: {_sach.SoLuong}";
                lblAvailable.Visible = true;

                btnTra.Enabled = false;
                btnSave.Enabled = true;

                if (cmbMode.Items.Count > 0) cmbMode.SelectedIndex = 0;
                cmbMode.Enabled = false;

                cmbDocGia.Enabled = true;
                cmbDocGia.SelectedIndex = -1;
                txtContact.Enabled = true;
                txtContact.ReadOnly = true;
                txtContact.Text = "";

                dtpDate.Enabled = true;
                dtpDue.Enabled = true;
                numQuantity.Enabled = true;

                dtpDate.Value = DateTime.Today;
                dtpDue.Value = DateTime.Today.AddDays(14);

                numQuantity.Minimum = 1;
                numQuantity.Maximum = Math.Max(1, _sach.SoLuong);
                numQuantity.Value = 1;
            }
        }
        // Hàm này chỉ theo dõi thay đổi thông tin, KHÔNG phải số lượng
        private void AttachDirtyHandlers()
        {
            cmbDocGia.SelectedIndexChanged += OnControlChanged;
            txtContact.TextChanged += OnControlChanged;
            dtpDue.ValueChanged += OnControlChanged;
        }
        private void OnControlChanged(object sender, EventArgs e)
        {
            // Chỉ kích hoạt nút "Lưu" một lần
            if (!isFormDirty)
            {
                isFormDirty = true;

                // Giả sử tên nút "Lưu" của bạn là btnLuu
                btnSave.Enabled = true;
            }
        }

        private void UpdateModeState()
        {
            bool isLend = cmbMode.SelectedIndex == 0; // 0 = "Cho mượn"

            // 1. Bật/tắt "Ngày hẹn trả" (Chỉ "Cho mượn" mới có)
            dtpDue.Enabled = isLend;

           

            // 2. Ẩn/hiện Label "Số lượng còn lại"
            lblAvailable.Visible = isLend;

            // 3. Cập nhật giới hạn số lượng (Maximum)
            if (isLend)
            {
                // "Cho mượn": Giới hạn bằng số lượng tồn kho
                numQuantity.Maximum = Math.Max(1, _sach.SoLuong);

                // Đảm bảo giá trị hiện tại không vượt quá max mới
                if (numQuantity.Value > numQuantity.Maximum)
                {
                    numQuantity.Value = numQuantity.Maximum;
                }
            }
            else // "Mượn" (từ người khác)
            {
                // "Mượn": Không giới hạn
                numQuantity.Maximum = 9999; 
            }
        }


        private void LoadComboBoxData()
        {
            try
            {
                _listDocGia = docGiaBL.GetAll();

                cmbDocGia.DataSource = _listDocGia;
                cmbDocGia.DisplayMember = "TenDocGia"; // Hiển thị Tên
                cmbDocGia.ValueMember = "MaDocGia";   // Lưu trữ Mã (ẩn)

                cmbDocGia.SelectedIndex = -1; // Để trống ban đầu
                cmbDocGia.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbDocGia.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách độc giả: " + ex.Message);
            }
        }

        private void cmbMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateModeState();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_activeLoan == null)
                {
                    // === LOGIC 1: LƯU MỚI (INSERT) ===
                    int qty = (int)numQuantity.Value;

                    // 1. Validation
                    if (cmbDocGia.SelectedIndex == -1)
                    {
                        MessageBox.Show("Vui lòng chọn một độc giả.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (_sach.SoLuong < qty)
                    {
                        MessageBox.Show($"Không đủ sách. Số lượng còn lại: {_sach.SoLuong}", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 2. Tạo đối tượng Giao Dịch
                    MuonTra newLoan = new MuonTra
                    {
                        MaSach = _sach.MaSach,
                        MaDocGia = cmbDocGia.SelectedValue.ToString().Trim(), // Dùng Trim()
                        LienLac = txtContact.Text,
                        NgayMuon = dtpDate.Value,
                        NgayTra = dtpDue.Value,
                        LoaiGiaoDich = "Cho mượn",
                        SoLuongGD = qty
                    };

                    // 3. Cập nhật Sách (trong bộ nhớ)
                    _sach.SoLuong = Math.Max(0, _sach.SoLuong - qty);
                    _sach.TinhTrang = "Đang cho mượn";

                    // 4. Lưu vào Database (VÀ KIỂM TRA KẾT QUẢ)
                    int resultGiaoDich = muonTraBL.Insert(newLoan);
                    if (resultGiaoDich == 0)
                    {
                        MessageBox.Show("LỖI: Không thể lưu Giao Dịch.\n(ExecuteNonQuery trả về 0).\nVui lòng kiểm tra SP GiaoDich_InsertUpdateDelete (SET NOCOUNT OFF).", "Lỗi Lưu (1/2)", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        _sach.SoLuong += qty; // Rollback
                        _sach.TinhTrang = "Có sẵn";
                        return;
                    }

                    int resultSach = sachBL.Update(_sach);
                    if (resultSach == 0)
                    {
                        MessageBox.Show("LỖI: Đã lưu Giao Dịch, nhưng KHÔNG thể cập nhật Sách.\n(ExecuteNonQuery trả về 0).\nVui lòng kiểm tra SP Sach_InsertUpdateDelete (SET NOCOUNT OFF).", "Lỗi Lưu (2/2)", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // (Bạn cần logic để xóa Giao Dịch vừa tạo ở đây)
                        return;
                    }

                    MessageBox.Show("Đã tạo giao dịch mượn mới thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // === LOGIC 2: LƯU CẬP NHẬT (UPDATE) ===
                    _activeLoan.MaDocGia = cmbDocGia.SelectedValue.ToString().Trim();
                    _activeLoan.TenDocGia = cmbDocGia.Text;
                    _activeLoan.LienLac = txtContact.Text;
                    _activeLoan.NgayTra = dtpDue.Value;

                    int resultUpdate = muonTraBL.Update(_activeLoan);

                    if (resultUpdate > 0)
                    {
                        MessageBox.Show("Đã cập nhật chi tiết giao dịch.", "Thành công");
                        isFormDirty = false;
                        btnSave.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thất bại. (ExecuteNonQuery trả về 0).", "Lỗi Lưu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Hệ Thống khi lưu: " + ex.Message, "Lỗi Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbDocGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDocGia.Enabled && cmbDocGia.SelectedIndex >= 0)
            {
                // Lấy độc giả được chọn
                DocGia selectedDocGia = cmbDocGia.SelectedItem as DocGia;
                if (selectedDocGia != null)
                {
                    // Tự động điền thông tin liên lạc
                    txtContact.Text = selectedDocGia.LienLac;
                }
            }
        }

        private void btnTra_Click(object sender, EventArgs e)
        {
            if (_activeLoan == null) return;

            // 1. Lấy số lượng từ ô numQuantity
            int qtyReturned = (int)numQuantity.Value;
            int qtyOriginal = _activeLoan.SoLuongGD; // Số lượng mượn ban đầu
            int qtyRemaining = qtyOriginal - qtyReturned; // Số lượng còn lại

            // 2. Xác nhận
            string message = (qtyRemaining == 0)
                ? $"Xác nhận trả TOÀN BỘ {qtyReturned} cuốn sách này?"
                : $"Xác nhận trả {qtyReturned} / {qtyOriginal} cuốn (trả một phần)?";

            if (MessageBox.Show(message, "Xác nhận trả", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                // 3. Phân loại nghiệp vụ (Dựa trên Giao Dịch GỐC)
                bool bookIsDeleted = false; // Cờ để đánh dấu sách đã bị "xóa mềm"

                if (_activeLoan.LoaiGiaoDich == "Cho mượn")
                {
                    // === TRẢ CỦA "ĐANG CHO MƯỢN" (Sách mình sở hữu) ===
                    _sach.SoLuong += qtyReturned;

                    if (qtyRemaining == 0) // Trả hết
                    {
                        _activeLoan.NgayTraThucTe = DateTime.Today;
                        _sach.TinhTrang = "Có sẵn";
                    }
                    else // Trả 1 phần
                    {
                        _activeLoan.SoLuongGD = qtyRemaining;
                        _sach.TinhTrang = "Đang cho mượn";
                    }
                }
                else // (LoaiGiaoDich là "Mượn")
                {
                    // === TRẢ CỦA "ĐANG MƯỢN" (Sách mượn từ người khác) ===

                    if (qtyRemaining == 0) // Trả hết
                    {
                        // === LOGIC "XÓA MỀM" ===

                        // 1. Cập nhật giao dịch (đã trả)
                        _activeLoan.NgayTraThucTe = DateTime.Today;
                        _activeLoan.SoLuongGD = 0; // Giao dịch kết thúc
                        muonTraBL.Update(_activeLoan);

                        // 2. Gọi "Xóa Mềm" (Action = 2)
                        // SP sẽ set IsActive = 0 và TinhTrang = N'Đã trả'
                        sachBL.Delete(_sach);

                        bookIsDeleted = true; // Đánh dấu đã xóa
                    }
                    else // Trả 1 phần
                    {
                        // Vẫn cập nhật kho, nhưng không xóa
                        _sach.SoLuong -= qtyReturned;
                        _activeLoan.SoLuongGD = qtyRemaining;
                        _sach.TinhTrang = "Đang mượn";
                        if (_sach.SoLuong < 0) _sach.SoLuong = 0;
                    }
                }

                // 4. Lưu vào Database

                // SỬA LỖI: Chỉ Update Sách nếu nó KHÔNG bị xóa
                if (!bookIsDeleted)
                {
                    // Cập nhật Giao Dịch (cho cả TH "Cho mượn" và "Mượn" 1 phần)
                    muonTraBL.Update(_activeLoan);

                    // Cập nhật Sách (SoLuong & TinhTrang)
                    sachBL.Update(_sach);
                }

                // (Nếu bookIsDeleted = true, chúng ta đã Update GiaoDich và Delete Sách ở trên)

                MessageBox.Show("Đã ghi nhận trả sách.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi nhận trả sách: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Tìm kiếm

    }
}
