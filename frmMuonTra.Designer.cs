namespace QLTVCaNhan
{
    partial class frmMuonTra
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.TextBox txtBookTitle;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.ComboBox cmbMode;
        private System.Windows.Forms.Label lblPerson;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDue;
        private System.Windows.Forms.DateTimePicker dtpDue;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnTra;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.ComboBox cmbDocGia;
        private System.Windows.Forms.GroupBox gbSach;
        private System.Windows.Forms.GroupBox gbGiaoDich;
        private System.Windows.Forms.GroupBox gbThoiGian;
        private System.Windows.Forms.GroupBox gbGhiChu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBook = new System.Windows.Forms.Label();
            this.txtBookTitle = new System.Windows.Forms.TextBox();
            this.lblMode = new System.Windows.Forms.Label();
            this.cmbMode = new System.Windows.Forms.ComboBox();
            this.lblPerson = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDue = new System.Windows.Forms.Label();
            this.dtpDue = new System.Windows.Forms.DateTimePicker();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnTra = new System.Windows.Forms.Button();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.cmbDocGia = new System.Windows.Forms.ComboBox();
            this.gbSach = new System.Windows.Forms.GroupBox();
            this.gbGiaoDich = new System.Windows.Forms.GroupBox();
            this.gbThoiGian = new System.Windows.Forms.GroupBox();
            this.gbGhiChu = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.gbSach.SuspendLayout();
            this.gbGiaoDich.SuspendLayout();
            this.gbThoiGian.SuspendLayout();
            this.gbGhiChu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBook
            // 
            this.lblBook.AutoSize = true;
            this.lblBook.Location = new System.Drawing.Point(54, 25);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(35, 15);
            this.lblBook.TabIndex = 0;
            this.lblBook.Text = "Sách:";
            // 
            // txtBookTitle
            // 
            this.txtBookTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBookTitle.BackColor = System.Drawing.SystemColors.ControlLight;
            this.txtBookTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBookTitle.Location = new System.Drawing.Point(99, 22);
            this.txtBookTitle.Name = "txtBookTitle";
            this.txtBookTitle.ReadOnly = true;
            this.txtBookTitle.Size = new System.Drawing.Size(398, 23);
            this.txtBookTitle.TabIndex = 0;
            this.txtBookTitle.TabStop = false;
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(40, 54);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(51, 15);
            this.lblMode.TabIndex = 3;
            this.lblMode.Text = "Loại GD:";
            // 
            // cmbMode
            // 
            this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMode.FormattingEnabled = true;
            this.cmbMode.Items.AddRange(new object[] {
            "Cho mượn",
            "Mượn"});
            this.cmbMode.Location = new System.Drawing.Point(99, 51);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new System.Drawing.Size(130, 23);
            this.cmbMode.TabIndex = 1;
            this.cmbMode.SelectedIndexChanged += new System.EventHandler(this.cmbMode_SelectedIndexChanged);
            // 
            // lblPerson
            // 
            this.lblPerson.AutoSize = true;
            this.lblPerson.Location = new System.Drawing.Point(40, 27);
            this.lblPerson.Name = "lblPerson";
            this.lblPerson.Size = new System.Drawing.Size(50, 15);
            this.lblPerson.TabIndex = 5;
            this.lblPerson.Text = "Độc giả:";
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new System.Drawing.Point(245, 27);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(48, 15);
            this.lblContact.TabIndex = 7;
            this.lblContact.Text = "Liên hệ:";
            // 
            // txtContact
            // 
            this.txtContact.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtContact.BackColor = System.Drawing.SystemColors.ControlLight;
            this.txtContact.Location = new System.Drawing.Point(299, 24);
            this.txtContact.Name = "txtContact";
            this.txtContact.ReadOnly = true;
            this.txtContact.Size = new System.Drawing.Size(198, 23);
            this.txtContact.TabIndex = 1;
            this.txtContact.TabStop = false;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(34, 58);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(57, 15);
            this.lblQuantity.TabIndex = 9;
            this.lblQuantity.Text = "Số lượng:";
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(99, 56);
            this.numQuantity.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(70, 23);
            this.numQuantity.TabIndex = 2;
            this.numQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(21, 28);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(73, 15);
            this.lblDate.TabIndex = 11;
            this.lblDate.Text = "Ngày mượn:";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(99, 24);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(130, 23);
            this.dtpDate.TabIndex = 0;
            // 
            // lblDue
            // 
            this.lblDue.AutoSize = true;
            this.lblDue.Location = new System.Drawing.Point(255, 28);
            this.lblDue.Name = "lblDue";
            this.lblDue.Size = new System.Drawing.Size(78, 15);
            this.lblDue.TabIndex = 13;
            this.lblDue.Text = "Ngày hẹn trả:";
            // 
            // dtpDue
            // 
            this.dtpDue.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDue.Location = new System.Drawing.Point(340, 24);
            this.dtpDue.Name = "dtpDue";
            this.dtpDue.Size = new System.Drawing.Size(130, 23);
            this.dtpDue.TabIndex = 1;
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Location = new System.Drawing.Point(15, 22);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(482, 161);
            this.txtNotes.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(267, 513);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(442, 513);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnTra
            // 
            this.btnTra.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTra.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTra.Location = new System.Drawing.Point(354, 513);
            this.btnTra.Name = "btnTra";
            this.btnTra.Size = new System.Drawing.Size(80, 30);
            this.btnTra.TabIndex = 5;
            this.btnTra.Text = "Trả";
            this.btnTra.UseVisualStyleBackColor = true;
            this.btnTra.Click += new System.EventHandler(this.btnTra_Click);
            // 
            // lblAvailable
            // 
            this.lblAvailable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAvailable.AutoSize = true;
            this.lblAvailable.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailable.Location = new System.Drawing.Point(296, 54);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(108, 15);
            this.lblAvailable.TabIndex = 23;
            this.lblAvailable.Text = "Số lượng còn lại: 0";
            // 
            // cmbDocGia
            // 
            this.cmbDocGia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDocGia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDocGia.FormattingEnabled = true;
            this.cmbDocGia.Location = new System.Drawing.Point(99, 24);
            this.cmbDocGia.Name = "cmbDocGia";
            this.cmbDocGia.Size = new System.Drawing.Size(130, 23);
            this.cmbDocGia.TabIndex = 0;
            this.cmbDocGia.SelectedIndexChanged += new System.EventHandler(this.cmbDocGia_SelectedIndexChanged);
            // 
            // gbSach
            // 
            this.gbSach.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbSach.Controls.Add(this.lblBook);
            this.gbSach.Controls.Add(this.txtBookTitle);
            this.gbSach.Controls.Add(this.lblAvailable);
            this.gbSach.Controls.Add(this.lblMode);
            this.gbSach.Controls.Add(this.cmbMode);
            this.gbSach.Location = new System.Drawing.Point(12, 12);
            this.gbSach.Name = "gbSach";
            this.gbSach.Size = new System.Drawing.Size(510, 90);
            this.gbSach.TabIndex = 0;
            this.gbSach.TabStop = false;
            this.gbSach.Text = "Thông tin Sách";
            // 
            // gbGiaoDich
            // 
            this.gbGiaoDich.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbGiaoDich.Controls.Add(this.lblPerson);
            this.gbGiaoDich.Controls.Add(this.cmbDocGia);
            this.gbGiaoDich.Controls.Add(this.lblContact);
            this.gbGiaoDich.Controls.Add(this.txtContact);
            this.gbGiaoDich.Controls.Add(this.lblQuantity);
            this.gbGiaoDich.Controls.Add(this.numQuantity);
            this.gbGiaoDich.Location = new System.Drawing.Point(12, 108);
            this.gbGiaoDich.Name = "gbGiaoDich";
            this.gbGiaoDich.Size = new System.Drawing.Size(510, 95);
            this.gbGiaoDich.TabIndex = 1;
            this.gbGiaoDich.TabStop = false;
            this.gbGiaoDich.Text = "Thông tin Giao dịch";
            // 
            // gbThoiGian
            // 
            this.gbThoiGian.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbThoiGian.Controls.Add(this.lblDate);
            this.gbThoiGian.Controls.Add(this.dtpDate);
            this.gbThoiGian.Controls.Add(this.lblDue);
            this.gbThoiGian.Controls.Add(this.dtpDue);
            this.gbThoiGian.Location = new System.Drawing.Point(12, 209);
            this.gbThoiGian.Name = "gbThoiGian";
            this.gbThoiGian.Size = new System.Drawing.Size(510, 65);
            this.gbThoiGian.TabIndex = 2;
            this.gbThoiGian.TabStop = false;
            this.gbThoiGian.Text = "Thời gian";
            // 
            // gbGhiChu
            // 
            this.gbGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbGhiChu.Controls.Add(this.txtNotes);
            this.gbGhiChu.Location = new System.Drawing.Point(12, 280);
            this.gbGhiChu.Name = "gbGhiChu";
            this.gbGhiChu.Size = new System.Drawing.Size(510, 218);
            this.gbGhiChu.TabIndex = 3;
            this.gbGhiChu.TabStop = false;
            this.gbGhiChu.Text = "Ghi chú";
            // 
            // frmMuonTra
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(534, 555);
            this.Controls.Add(this.gbGhiChu);
            this.Controls.Add(this.gbThoiGian);
            this.Controls.Add(this.gbGiaoDich);
            this.Controls.Add(this.gbSach);
            this.Controls.Add(this.btnTra);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMuonTra";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Mượn / Trả";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.gbSach.ResumeLayout(false);
            this.gbSach.PerformLayout();
            this.gbGiaoDich.ResumeLayout(false);
            this.gbGiaoDich.PerformLayout();
            this.gbThoiGian.ResumeLayout(false);
            this.gbThoiGian.PerformLayout();
            this.gbGhiChu.ResumeLayout(false);
            this.gbGhiChu.PerformLayout();
            this.ResumeLayout(false);

        }

    }
}