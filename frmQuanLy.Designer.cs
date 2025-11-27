namespace QLTVCaNhan
{
    partial class frmQuanLy
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.DataGridView dgvBooks;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuanLy));
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.colMaSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChuDe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTacGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNXB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNamSX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTinhTrang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colViTri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuMuonTra = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.quảnLýMượntrảToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sửaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xóaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.panelMain = new System.Windows.Forms.Panel();
            this.cmbSearchType = new System.Windows.Forms.ComboBox();
            this.pnSearch = new System.Windows.Forms.Panel();
            this.btnReset = new System.Windows.Forms.Button();
            this.txtSearchTerm = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.flpViTri = new System.Windows.Forms.FlowLayoutPanel();
            this.timerExpand = new System.Windows.Forms.Timer(this.components);
            this.timerCollapse = new System.Windows.Forms.Timer(this.components);
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnKeSach = new System.Windows.Forms.Button();
            this.btnNhaXuatBan = new System.Windows.Forms.Button();
            this.btnDocGia = new System.Windows.Forms.Button();
            this.btnChuDe = new System.Windows.Forms.Button();
            this.btnTacGia = new System.Windows.Forms.Button();
            this.btnSach = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.menuMuonTra.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.pnSearch.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(110)))));
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(277, 137);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(111, 46);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Nhập sách";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnStats
            // 
            this.btnStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(179)))), ((int)(((byte)(64)))));
            this.btnStats.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.btnStats.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStats.ForeColor = System.Drawing.Color.White;
            this.btnStats.Location = new System.Drawing.Point(432, 137);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(107, 46);
            this.btnStats.TabIndex = 1;
            this.btnStats.Text = "Thống kê";
            this.btnStats.UseVisualStyleBackColor = false;
            // 
            // dgvBooks
            // 
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AllowUserToDeleteRows = false;
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.BackgroundColor = System.Drawing.Color.White;
            this.dgvBooks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(102)))), ((int)(((byte)(119)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBooks.ColumnHeadersHeight = 36;
            this.dgvBooks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaSach,
            this.colTenSach,
            this.colChuDe,
            this.colTacGia,
            this.colNXB,
            this.colNamSX,
            this.colTinhTrang,
            this.colViTri,
            this.colMoTa});
            this.dgvBooks.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvBooks.EnableHeadersVisualStyles = false;
            this.dgvBooks.Location = new System.Drawing.Point(0, 270);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.RowHeadersVisible = false;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.Size = new System.Drawing.Size(1228, 426);
            this.dgvBooks.TabIndex = 0;
            this.dgvBooks.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvBooks_CellMouseDown);
            // 
            // colMaSach
            // 
            this.colMaSach.FillWeight = 68.74017F;
            this.colMaSach.HeaderText = "Mã sách";
            this.colMaSach.Name = "colMaSach";
            this.colMaSach.ReadOnly = true;
            // 
            // colTenSach
            // 
            this.colTenSach.FillWeight = 111.2703F;
            this.colTenSach.HeaderText = "Tên sách";
            this.colTenSach.Name = "colTenSach";
            this.colTenSach.ReadOnly = true;
            // 
            // colChuDe
            // 
            this.colChuDe.FillWeight = 110.5255F;
            this.colChuDe.HeaderText = "Chủ đề";
            this.colChuDe.Name = "colChuDe";
            this.colChuDe.ReadOnly = true;
            // 
            // colTacGia
            // 
            this.colTacGia.FillWeight = 111.2897F;
            this.colTacGia.HeaderText = "Tác giả";
            this.colTacGia.Name = "colTacGia";
            this.colTacGia.ReadOnly = true;
            // 
            // colNXB
            // 
            this.colNXB.FillWeight = 110.5424F;
            this.colNXB.HeaderText = "Nhà xuất bản";
            this.colNXB.Name = "colNXB";
            this.colNXB.ReadOnly = true;
            // 
            // colNamSX
            // 
            this.colNamSX.FillWeight = 42.53681F;
            this.colNamSX.HeaderText = "Năm sản xuất";
            this.colNamSX.Name = "colNamSX";
            this.colNamSX.ReadOnly = true;
            // 
            // colTinhTrang
            // 
            this.colTinhTrang.FillWeight = 57.41214F;
            this.colTinhTrang.HeaderText = "Tình trạng";
            this.colTinhTrang.Name = "colTinhTrang";
            this.colTinhTrang.ReadOnly = true;
            // 
            // colViTri
            // 
            this.colViTri.FillWeight = 59.51633F;
            this.colViTri.HeaderText = "Vị trí";
            this.colViTri.Name = "colViTri";
            this.colViTri.ReadOnly = true;
            // 
            // colMoTa
            // 
            this.colMoTa.FillWeight = 228.1667F;
            this.colMoTa.HeaderText = "Mô tả";
            this.colMoTa.Name = "colMoTa";
            this.colMoTa.ReadOnly = true;
            // 
            // menuMuonTra
            // 
            this.menuMuonTra.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýMượntrảToolStripMenuItem,
            this.sửaToolStripMenuItem,
            this.xóaToolStripMenuItem});
            this.menuMuonTra.Name = "menuMuonTra";
            this.menuMuonTra.Size = new System.Drawing.Size(170, 70);
            // 
            // quảnLýMượntrảToolStripMenuItem
            // 
            this.quảnLýMượntrảToolStripMenuItem.Name = "quảnLýMượntrảToolStripMenuItem";
            this.quảnLýMượntrảToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.quảnLýMượntrảToolStripMenuItem.Text = "Quản lý mượn-trả";
            this.quảnLýMượntrảToolStripMenuItem.Click += new System.EventHandler(this.quảnLýMượntrảToolStripMenuItem_Click);
            // 
            // sửaToolStripMenuItem
            // 
            this.sửaToolStripMenuItem.Name = "sửaToolStripMenuItem";
            this.sửaToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.sửaToolStripMenuItem.Text = "Sửa/Cập nhật";
            this.sửaToolStripMenuItem.Click += new System.EventHandler(this.sửaToolStripMenuItem_Click);
            // 
            // xóaToolStripMenuItem
            // 
            this.xóaToolStripMenuItem.Name = "xóaToolStripMenuItem";
            this.xóaToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.xóaToolStripMenuItem.Text = "Xóa";
            this.xóaToolStripMenuItem.Click += new System.EventHandler(this.xóaToolStripMenuItem_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "writer.png");
            this.imageList1.Images.SetKeyName(1, "title.png");
            this.imageList1.Images.SetKeyName(2, "reading.png");
            this.imageList1.Images.SetKeyName(3, "publishing.png");
            this.imageList1.Images.SetKeyName(4, "book.png");
            this.imageList1.Images.SetKeyName(5, "magnifying-glass.png");
            this.imageList1.Images.SetKeyName(6, "undo.png");
            this.imageList1.Images.SetKeyName(7, "bookshelf.png");
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.Beige;
            this.panelMain.Controls.Add(this.cmbSearchType);
            this.panelMain.Controls.Add(this.pnSearch);
            this.panelMain.Controls.Add(this.button2);
            this.panelMain.Controls.Add(this.button1);
            this.panelMain.Controls.Add(this.flpViTri);
            this.panelMain.Controls.Add(this.dgvBooks);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(200, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1228, 696);
            this.panelMain.TabIndex = 4;
            // 
            // cmbSearchType
            // 
            this.cmbSearchType.BackColor = System.Drawing.Color.White;
            this.cmbSearchType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSearchType.FormattingEnabled = true;
            this.cmbSearchType.Items.AddRange(new object[] {
            "Tên sách",
            "Chủ đề ",
            "Tác giả",
            "Nhà xuất bản",
            "Năm xuất bản",
            "Có sẵn ",
            "Đang cho mượn",
            "Đang mượn"});
            this.cmbSearchType.Location = new System.Drawing.Point(97, 126);
            this.cmbSearchType.Name = "cmbSearchType";
            this.cmbSearchType.Size = new System.Drawing.Size(121, 21);
            this.cmbSearchType.TabIndex = 5;
            this.cmbSearchType.SelectedIndexChanged += new System.EventHandler(this.cmbSearchType_SelectedIndexChanged);
            // 
            // pnSearch
            // 
            this.pnSearch.Controls.Add(this.btnReset);
            this.pnSearch.Controls.Add(this.txtSearchTerm);
            this.pnSearch.Controls.Add(this.btnSearch);
            this.pnSearch.Location = new System.Drawing.Point(237, 118);
            this.pnSearch.Name = "pnSearch";
            this.pnSearch.Size = new System.Drawing.Size(472, 35);
            this.pnSearch.TabIndex = 4;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.MintCream;
            this.btnReset.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ImageIndex = 6;
            this.btnReset.ImageList = this.imageList1;
            this.btnReset.Location = new System.Drawing.Point(387, 0);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(44, 35);
            this.btnReset.TabIndex = 3;
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // txtSearchTerm
            // 
            this.txtSearchTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearchTerm.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchTerm.Location = new System.Drawing.Point(0, 0);
            this.txtSearchTerm.Multiline = true;
            this.txtSearchTerm.Name = "txtSearchTerm";
            this.txtSearchTerm.Size = new System.Drawing.Size(431, 35);
            this.txtSearchTerm.TabIndex = 2;
            this.txtSearchTerm.TextChanged += new System.EventHandler(this.txtSearchTerm_TextChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ImageIndex = 5;
            this.btnSearch.ImageList = this.imageList1;
            this.btnSearch.Location = new System.Drawing.Point(431, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(41, 35);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(179)))), ((int)(((byte)(64)))));
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(454, 195);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(107, 46);
            this.button2.TabIndex = 3;
            this.button2.Text = "Thống kê";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(110)))));
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(278, 195);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(111, 46);
            this.button1.TabIndex = 2;
            this.button1.Text = "Nhập sách";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // flpViTri
            // 
            this.flpViTri.AutoScroll = true;
            this.flpViTri.BackColor = System.Drawing.Color.Beige;
            this.flpViTri.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpViTri.Location = new System.Drawing.Point(782, 0);
            this.flpViTri.Name = "flpViTri";
            this.flpViTri.Size = new System.Drawing.Size(446, 270);
            this.flpViTri.TabIndex = 1;
            // 
            // timerExpand
            // 
            this.timerExpand.Interval = 10;
            this.timerExpand.Tick += new System.EventHandler(this.timerExpand_Tick);
            // 
            // timerCollapse
            // 
            this.timerCollapse.Interval = 10;
            this.timerCollapse.Tick += new System.EventHandler(this.timerCollapse_Tick);
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(77)))), ((int)(((byte)(64)))));
            this.panelMenu.Controls.Add(this.btnKeSach);
            this.panelMenu.Controls.Add(this.btnNhaXuatBan);
            this.panelMenu.Controls.Add(this.btnDocGia);
            this.panelMenu.Controls.Add(this.btnChuDe);
            this.panelMenu.Controls.Add(this.btnTacGia);
            this.panelMenu.Controls.Add(this.btnSach);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 696);
            this.panelMenu.TabIndex = 5;
            this.panelMenu.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.panelMenu.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnKeSach
            // 
            this.btnKeSach.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnKeSach.FlatAppearance.BorderSize = 0;
            this.btnKeSach.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.btnKeSach.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnKeSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKeSach.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKeSach.ForeColor = System.Drawing.Color.White;
            this.btnKeSach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKeSach.ImageIndex = 7;
            this.btnKeSach.ImageList = this.imageList1;
            this.btnKeSach.Location = new System.Drawing.Point(0, 484);
            this.btnKeSach.Name = "btnKeSach";
            this.btnKeSach.Padding = new System.Windows.Forms.Padding(37, 0, 0, 0);
            this.btnKeSach.Size = new System.Drawing.Size(200, 101);
            this.btnKeSach.TabIndex = 5;
            this.btnKeSach.Text = "Kệ sách";
            this.btnKeSach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKeSach.UseVisualStyleBackColor = true;
            this.btnKeSach.Click += new System.EventHandler(this.btnKeSach_Click);
            this.btnKeSach.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnKeSach.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnNhaXuatBan
            // 
            this.btnNhaXuatBan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNhaXuatBan.FlatAppearance.BorderSize = 0;
            this.btnNhaXuatBan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.btnNhaXuatBan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnNhaXuatBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhaXuatBan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNhaXuatBan.ForeColor = System.Drawing.Color.White;
            this.btnNhaXuatBan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhaXuatBan.ImageIndex = 3;
            this.btnNhaXuatBan.ImageList = this.imageList1;
            this.btnNhaXuatBan.Location = new System.Drawing.Point(0, 383);
            this.btnNhaXuatBan.Name = "btnNhaXuatBan";
            this.btnNhaXuatBan.Padding = new System.Windows.Forms.Padding(37, 0, 0, 0);
            this.btnNhaXuatBan.Size = new System.Drawing.Size(200, 101);
            this.btnNhaXuatBan.TabIndex = 3;
            this.btnNhaXuatBan.Text = "Nhà xuất bản";
            this.btnNhaXuatBan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNhaXuatBan.UseVisualStyleBackColor = true;
            this.btnNhaXuatBan.Click += new System.EventHandler(this.btnNhaXuatBan_Click);
            this.btnNhaXuatBan.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnNhaXuatBan.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnDocGia
            // 
            this.btnDocGia.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDocGia.FlatAppearance.BorderSize = 0;
            this.btnDocGia.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.btnDocGia.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnDocGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDocGia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDocGia.ForeColor = System.Drawing.Color.White;
            this.btnDocGia.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDocGia.ImageIndex = 2;
            this.btnDocGia.ImageList = this.imageList1;
            this.btnDocGia.Location = new System.Drawing.Point(0, 285);
            this.btnDocGia.Name = "btnDocGia";
            this.btnDocGia.Padding = new System.Windows.Forms.Padding(37, 0, 0, 0);
            this.btnDocGia.Size = new System.Drawing.Size(200, 98);
            this.btnDocGia.TabIndex = 2;
            this.btnDocGia.Text = "Độc giả";
            this.btnDocGia.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDocGia.UseVisualStyleBackColor = true;
            this.btnDocGia.Click += new System.EventHandler(this.btnDocGia_Click);
            this.btnDocGia.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnDocGia.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnChuDe
            // 
            this.btnChuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnChuDe.FlatAppearance.BorderSize = 0;
            this.btnChuDe.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.btnChuDe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnChuDe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuDe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChuDe.ForeColor = System.Drawing.Color.White;
            this.btnChuDe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChuDe.ImageIndex = 1;
            this.btnChuDe.ImageList = this.imageList1;
            this.btnChuDe.Location = new System.Drawing.Point(0, 195);
            this.btnChuDe.Name = "btnChuDe";
            this.btnChuDe.Padding = new System.Windows.Forms.Padding(37, 0, 0, 0);
            this.btnChuDe.Size = new System.Drawing.Size(200, 90);
            this.btnChuDe.TabIndex = 1;
            this.btnChuDe.Text = "Chủ đề";
            this.btnChuDe.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnChuDe.UseVisualStyleBackColor = true;
            this.btnChuDe.Click += new System.EventHandler(this.btnChuDe_Click_1);
            this.btnChuDe.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnChuDe.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnTacGia
            // 
            this.btnTacGia.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTacGia.FlatAppearance.BorderSize = 0;
            this.btnTacGia.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.btnTacGia.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnTacGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTacGia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTacGia.ForeColor = System.Drawing.Color.Transparent;
            this.btnTacGia.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTacGia.ImageIndex = 0;
            this.btnTacGia.ImageList = this.imageList1;
            this.btnTacGia.Location = new System.Drawing.Point(0, 97);
            this.btnTacGia.Name = "btnTacGia";
            this.btnTacGia.Padding = new System.Windows.Forms.Padding(37, 0, 0, 0);
            this.btnTacGia.Size = new System.Drawing.Size(200, 98);
            this.btnTacGia.TabIndex = 0;
            this.btnTacGia.Text = "Tác giả";
            this.btnTacGia.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTacGia.UseVisualStyleBackColor = true;
            this.btnTacGia.Click += new System.EventHandler(this.btnTacGia_Click);
            this.btnTacGia.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnTacGia.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnSach
            // 
            this.btnSach.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSach.FlatAppearance.BorderSize = 0;
            this.btnSach.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.btnSach.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSach.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSach.ForeColor = System.Drawing.Color.White;
            this.btnSach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSach.ImageIndex = 4;
            this.btnSach.ImageList = this.imageList1;
            this.btnSach.Location = new System.Drawing.Point(0, 0);
            this.btnSach.Name = "btnSach";
            this.btnSach.Padding = new System.Windows.Forms.Padding(39, 0, 0, 0);
            this.btnSach.Size = new System.Drawing.Size(200, 97);
            this.btnSach.TabIndex = 4;
            this.btnSach.Text = " Sách";
            this.btnSach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSach.UseVisualStyleBackColor = true;
            this.btnSach.Click += new System.EventHandler(this.btnSach_Click_1);
            this.btnSach.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnSach.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // frmQuanLy
            // 
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(1428, 696);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelMenu);
            this.Name = "frmQuanLy";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý thư viện";
            this.Load += new System.EventHandler(this.frmQuanLy_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.menuMuonTra.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.pnSearch.ResumeLayout(false);
            this.pnSearch.PerformLayout();
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip menuMuonTra;
        private System.Windows.Forms.ToolStripMenuItem quảnLýMượntrảToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sửaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xóaToolStripMenuItem;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Panel panelMain;
        internal System.Windows.Forms.Timer timerExpand;
        internal System.Windows.Forms.Timer timerCollapse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChuDe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTacGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNXB;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNamSX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTinhTrang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colViTri;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;

        // CÁC CONTROL NÀY ĐÃ BỊ XÓA (VÌ BẠN CẮT/DÁN) - TÔI ĐỊNH NGHĨA LẠI
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnNhaXuatBan;
        private System.Windows.Forms.Button btnDocGia;
        private System.Windows.Forms.Button btnChuDe;
        private System.Windows.Forms.Button btnTacGia;
        private System.Windows.Forms.Button btnSach;
        private System.Windows.Forms.FlowLayoutPanel flpViTri;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel pnSearch;
        private System.Windows.Forms.TextBox txtSearchTerm;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cmbSearchType;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnKeSach;
    }
}