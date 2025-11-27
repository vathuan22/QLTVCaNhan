using DataAccess;
using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QLTVCaNhan
{
    public partial class frmThemSach : Form
    {
        // Khai báo các BL
        private SachBL sachBL = new SachBL();
        private NhaXuatBanBL nxbBL = new NhaXuatBanBL();
        private ChuDeBL chuDeBL = new ChuDeBL();
        private TacGiaBL tacGiaBL = new TacGiaBL();
        private KeSachBL keSachBL = new KeSachBL();
        private MuonTraBL muonTraBL = new MuonTraBL();
        // Biến lưu trữ DataSource
        private List<NhaXuatBan> listNXB;
        private List<ChuDe> listChuDe;
        private List<TacGia> listTacGia;

        public frmThemSach()
        {
            InitializeComponent();
        }

        private void frmThemSach_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            SetDefaults();
        }

        
        private void LoadComboBoxes()
        {
            try
            {
                // === CÁC COMBOBOX CHO PHÉP TỰ ĐỘNG THÊM (Editable) ===
                // 1. Nhà Xuất Bản
                listNXB = nxbBL.GetAll();
                cmbNhaXuatBan.DataSource = listNXB;
                cmbNhaXuatBan.DisplayMember = "TenNXB";
                cmbNhaXuatBan.ValueMember = "MaNXB";
                cmbNhaXuatBan.DropDownStyle = ComboBoxStyle.DropDown; // Cho phép gõ
                cmbNhaXuatBan.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbNhaXuatBan.AutoCompleteSource = AutoCompleteSource.ListItems;

                // 2. Chủ Đề
                listChuDe = chuDeBL.GetAll();
                cmbChuDe.DataSource = listChuDe;
                cmbChuDe.DisplayMember = "TenChuDe";
                cmbChuDe.ValueMember = "MaChuDe";
                cmbChuDe.DropDownStyle = ComboBoxStyle.DropDown; // Cho phép gõ
                cmbChuDe.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbChuDe.AutoCompleteSource = AutoCompleteSource.ListItems;

                // 3. Tác Giả
                listTacGia = tacGiaBL.GetAll();
                cmbTacGia.DataSource = listTacGia;
                cmbTacGia.DisplayMember = "TenTacGia";
                cmbTacGia.ValueMember = "MaTacGia";
                cmbTacGia.DropDownStyle = ComboBoxStyle.DropDown; // Cho phép gõ
                cmbTacGia.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbTacGia.AutoCompleteSource = AutoCompleteSource.ListItems;


                // === CÁC COMBOBOX CỐ ĐỊNH (Fixed List) ===
                // 4. Vị Trí (Kệ Sách) - Không cho phép thêm
                cmbViTri.DataSource = keSachBL.GetAll();
                cmbViTri.DisplayMember = "TenKeSach";
                cmbViTri.ValueMember = "MaKeSach";
                cmbViTri.DropDownStyle = ComboBoxStyle.DropDownList; // Chỉ cho chọn

                // 5. Tình Trạng - Không cho phép thêm
                cmbTinhTrang.Items.Clear();
                cmbTinhTrang.Items.Add("Có sẵn");
                cmbTinhTrang.Items.Add("Đang mượn");
                
                cmbTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList; // Chỉ cho chọn
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void SetDefaults()
        {
            // Xóa text (vì DataSource tự chọn item 0)
            cmbNhaXuatBan.Text = "";
            cmbChuDe.Text = "";
            cmbTacGia.Text = "";

            // Đặt giá trị mặc định
            cmbViTri.SelectedIndex = 0;
            cmbTinhTrang.SelectedItem = "Có sẵn";
            numNamXuatBan.Maximum = DateTime.Now.Year;
            numNamXuatBan.Value = DateTime.Now.Year;
            numSoLuong.Minimum = 1;
            numSoLuong.Value = 1;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // ============================================================
                // BƯỚC 1: KIỂM TRA DỮ LIỆU ĐẦU VÀO (VALIDATION)
                // ============================================================
                if (string.IsNullOrWhiteSpace(txtTenSach.Text))
                {
                    MessageBox.Show("Vui lòng nhập Tên sách.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenSach.Focus();
                    return;
                }

                if (cmbViTri.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn Vị trí (Kệ sách).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ============================================================
                // BƯỚC 2: XỬ LÝ CÁC COMBOBOX (TÌM HOẶC THÊM MỚI)
                // ============================================================
                // Nếu người dùng gõ tên mới, hàm này sẽ hỏi và tự thêm vào CSDL
                string maNXB = GetOrCreateMaNXB(cmbNhaXuatBan.Text.Trim());
                if (maNXB == null) return; // Người dùng bấm Cancel khi được hỏi thêm mới

                string maChuDe = GetOrCreateMaChuDe(cmbChuDe.Text.Trim());
                if (maChuDe == null) return;

                string maTacGia = GetOrCreateMaTacGia(cmbTacGia.Text.Trim());
                if (maTacGia == null) return;

                // ============================================================
                // BƯỚC 3: TẠO ĐỐI TƯỢNG SÁCH VÀ LƯU VÀO CSDL
                // ============================================================
                Sach newSach = new Sach();
                newSach.TenSach = txtTenSach.Text.Trim();
                newSach.NamXuatBan = (int)numNamXuatBan.Value;
                newSach.SoLuong = (int)numSoLuong.Value;
                newSach.MoTa = txtMoTa.Text.Trim();

                // Gán các Mã đã lấy được ở Bước 2
                newSach.MaNXB = maNXB;
                newSach.MaChuDe = maChuDe;
                newSach.MaTacGia = maTacGia;

                newSach.MaKeSach = cmbViTri.SelectedValue.ToString();
                newSach.TinhTrang = cmbTinhTrang.SelectedItem.ToString();

                // Gọi hàm Insert
                // (Lưu ý: SP Sach_InsertUpdateDelete cần có OUTPUT @MaSach để code này tối ưu nhất)
                sachBL.Insert(newSach);

                // ============================================================
                // BƯỚC 4: ĐẢM BẢO LẤY ĐƯỢC MÃ SÁCH VỪA TẠO
                // ============================================================
                
                if (string.IsNullOrEmpty(newSach.MaSach))
                {
                    var latestBook = sachBL.GetAll().OrderByDescending(s => s.MaSach).FirstOrDefault();
                    if (latestBook != null)
                    {
                        newSach.MaSach = latestBook.MaSach;
                    }
                }

                // ============================================================
                // BƯỚC 5: TỰ ĐỘNG TẠO GIAO DỊCH (NẾU SÁCH KHÔNG "CÓ SẴN")
                // ============================================================
                if (newSach.TinhTrang != "Có sẵn")
                {
                    MuonTra newGD = new MuonTra();
                    newGD.MaSach = newSach.MaSach;

                    // --- CẤU HÌNH GIAO DỊCH ẢO ---
                    newGD.MaDocGia = "DG_SYSTEM"; // Gán cho độc giả hệ thống
                    newGD.NgayMuon = DateTime.Now;
                    newGD.NgayTra = DateTime.Now.AddDays(7); // Mặc định hẹn 7 ngày
                    newGD.SoLuongGD = newSach.SoLuong; // Mượn toàn bộ số lượng vừa nhập

                    if (newSach.TinhTrang == "Đang cho mượn")
                        newGD.LoaiGiaoDich = "Cho mượn";
                    else
                        newGD.LoaiGiaoDich = "Mượn";

                    // Lưu giao dịch
                    muonTraBL.Insert(newGD);
                }

                // ============================================================
                // BƯỚC 6: HOÀN TẤT
                // ============================================================
                MessageBox.Show("Thêm sách thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Nhắc nhở người dùng nếu có tạo giao dịch ảo
                if (newSach.TinhTrang != "Có sẵn")
                {
                    MessageBox.Show("LƯU Ý QUAN TRỌNG:\n\nSách đã được lưu với trạng thái '" + newSach.TinhTrang + "'.\nHệ thống đã tự động tạo một giao dịch tạm cho 'DG_SYSTEM'.\n\nVui lòng vào phần Mượn/Trả để cập nhật thông tin người mượn thực tế sau.",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                this.DialogResult = DialogResult.OK; // Báo cho form cha biết để tải lại danh sách
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xảy ra khi lưu sách: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- CÁC HÀM TRỢ GIÚP XỬ LÝ COMBOBOX ---

        private string GetOrCreateMaNXB(string tenNXB)
        {
            if (string.IsNullOrEmpty(tenNXB))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn Nhà xuất bản.", "Validation");
                return null;
            }

            // Tìm xem NXB đã có trong danh sách chưa
            var existing = listNXB.FirstOrDefault(n => n.TenNXB.Equals(tenNXB, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                // Nếu có, trả về Mã
                return existing.MaNXB;
            }
            else
            {
                // Nếu không có, HỎI XÁC NHẬN trước khi thêm
                var confirm = MessageBox.Show($"Nhà xuất bản '{tenNXB}' không tồn tại.\nBạn có muốn tự động thêm mới vào CSDL không?",
                                              "Xác nhận thêm NXB", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    // Thêm mới
                    NhaXuatBan newNXB = new NhaXuatBan() { TenNXB = tenNXB };
                    nxbBL.Insert(newNXB); // << Yêu cầu SP/DA phải cập nhật MaNXB mới vào 'newNXB'

                    // Tải lại danh sách (để lần sau không hỏi nữa)
                    listNXB = nxbBL.GetAll();
                    cmbNhaXuatBan.DataSource = listNXB;

                    return newNXB.MaNXB; // Trả về Mã mới
                }
                else
                {
                    return null; // Người dùng hủy
                }
            }
        }

        private string GetOrCreateMaChuDe(string tenChuDe)
        {
            if (string.IsNullOrEmpty(tenChuDe))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn Chủ đề.", "Validation");
                return null;
            }
            var existing = listChuDe.FirstOrDefault(c => c.TenChuDe.Equals(tenChuDe, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                return existing.MaChuDe;
            }
            else
            {
                var confirm = MessageBox.Show($"Chủ đề '{tenChuDe}' không tồn tại.\nBạn có muốn tự động thêm mới?",
                                              "Xác nhận thêm Chủ đề", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    ChuDe newChuDe = new ChuDe() { TenChuDe = tenChuDe };
                    chuDeBL.Insert(newChuDe);
                    listChuDe = chuDeBL.GetAll();
                    cmbChuDe.DataSource = listChuDe;
                    return newChuDe.MaChuDe;
                }
                else
                {
                    return null;
                }
            }
        }

        private string GetOrCreateMaTacGia(string tenTacGia)
        {
            if (string.IsNullOrEmpty(tenTacGia))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn Tác giả.", "Validation");
                return null;
            }
            var existing = listTacGia.FirstOrDefault(t => t.TenTacGia.Equals(tenTacGia, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                return existing.MaTacGia;
            }
            else
            {
                var confirm = MessageBox.Show($"Tác giả '{tenTacGia}' không tồn tại.\nBạn có muốn tự động thêm mới?",
                                              "Xác nhận thêm Tác giả", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    TacGia newTacGia = new TacGia() { TenTacGia = tenTacGia };
                    tacGiaBL.Insert(newTacGia);
                    listTacGia = tacGiaBL.GetAll();
                    cmbTacGia.DataSource = listTacGia;
                    return newTacGia.MaTacGia;
                }
                else
                {
                    return null;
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