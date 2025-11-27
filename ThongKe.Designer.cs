using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QLTVCaNhan
{
    partial class ThongKe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dgvDocGiaChuaTra = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label10 = new System.Windows.Forms.Label();
            this.grbTKDocGia = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSoLuongDocGiaChuaTra = new System.Windows.Forms.TextBox();
            this.txtSoLuongDocGia = new System.Windows.Forms.TextBox();
            this.grbTKSach = new System.Windows.Forms.GroupBox();
            this.txtSoLuongChoMuon = new System.Windows.Forms.TextBox();
            this.txtSoLuongMuon = new System.Windows.Forms.TextBox();
            this.txtSoLuongSach = new System.Windows.Forms.TextBox();
            this.txtSoLuongCon = new System.Windows.Forms.TextBox();
            this.txtSoLuongNXB = new System.Windows.Forms.TextBox();
            this.txtSoLuongChuDe = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.chartThongKeSach = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartDocGia = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocGiaChuaTra)).BeginInit();
            this.grbTKDocGia.SuspendLayout();
            this.grbTKSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartThongKeSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDocGia)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDocGiaChuaTra
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.AliceBlue;
            this.dgvDocGiaChuaTra.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDocGiaChuaTra.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDocGiaChuaTra.BackgroundColor = System.Drawing.Color.White;
            this.dgvDocGiaChuaTra.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDocGiaChuaTra.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDocGiaChuaTra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocGiaChuaTra.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDocGiaChuaTra.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDocGiaChuaTra.EnableHeadersVisualStyles = false;
            this.dgvDocGiaChuaTra.Location = new System.Drawing.Point(77, 480);
            this.dgvDocGiaChuaTra.Name = "dgvDocGiaChuaTra";
            this.dgvDocGiaChuaTra.RowHeadersWidth = 51;
            this.dgvDocGiaChuaTra.RowTemplate.Height = 24;
            this.dgvDocGiaChuaTra.Size = new System.Drawing.Size(1216, 262);
            this.dgvDocGiaChuaTra.TabIndex = 10;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Mã đọc giả";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Tên đọc giả";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Tên sách";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Số lượng mượn";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Số ngày trễ";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DarkRed;
            this.label10.Location = new System.Drawing.Point(180, 428);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(438, 38);
            this.label10.TabIndex = 7;
            this.label10.Text = "Danh sách độc giả chưa trả sách";
            // 
            // grbTKDocGia
            // 
            this.grbTKDocGia.BackColor = System.Drawing.Color.Honeydew;
            this.grbTKDocGia.Controls.Add(this.label9);
            this.grbTKDocGia.Controls.Add(this.label7);
            this.grbTKDocGia.Controls.Add(this.txtSoLuongDocGiaChuaTra);
            this.grbTKDocGia.Controls.Add(this.txtSoLuongDocGia);
            this.grbTKDocGia.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbTKDocGia.ForeColor = System.Drawing.Color.DarkGreen;
            this.grbTKDocGia.Location = new System.Drawing.Point(69, 252);
            this.grbTKDocGia.Name = "grbTKDocGia";
            this.grbTKDocGia.Size = new System.Drawing.Size(761, 155);
            this.grbTKDocGia.TabIndex = 9;
            this.grbTKDocGia.TabStop = false;
            this.grbTKDocGia.Text = "Thống kê độc giả";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label9.Location = new System.Drawing.Point(47, 118);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(230, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Số lượng đọc giả chưa trả sách: \r\n";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label7.Location = new System.Drawing.Point(47, 54);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(129, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Số lượng đọc giả:";
            // 
            // txtSoLuongDocGiaChuaTra
            // 
            this.txtSoLuongDocGiaChuaTra.Location = new System.Drawing.Point(317, 118);
            this.txtSoLuongDocGiaChuaTra.Name = "txtSoLuongDocGiaChuaTra";
            this.txtSoLuongDocGiaChuaTra.Size = new System.Drawing.Size(162, 32);
            this.txtSoLuongDocGiaChuaTra.TabIndex = 1;
            // 
            // txtSoLuongDocGia
            // 
            this.txtSoLuongDocGia.Location = new System.Drawing.Point(317, 48);
            this.txtSoLuongDocGia.Name = "txtSoLuongDocGia";
            this.txtSoLuongDocGia.Size = new System.Drawing.Size(162, 32);
            this.txtSoLuongDocGia.TabIndex = 1;
            // 
            // grbTKSach
            // 
            this.grbTKSach.BackColor = System.Drawing.Color.LightCyan;
            this.grbTKSach.Controls.Add(this.txtSoLuongChoMuon);
            this.grbTKSach.Controls.Add(this.txtSoLuongMuon);
            this.grbTKSach.Controls.Add(this.txtSoLuongSach);
            this.grbTKSach.Controls.Add(this.txtSoLuongCon);
            this.grbTKSach.Controls.Add(this.txtSoLuongNXB);
            this.grbTKSach.Controls.Add(this.txtSoLuongChuDe);
            this.grbTKSach.Controls.Add(this.label5);
            this.grbTKSach.Controls.Add(this.label11);
            this.grbTKSach.Controls.Add(this.label4);
            this.grbTKSach.Controls.Add(this.label3);
            this.grbTKSach.Controls.Add(this.label2);
            this.grbTKSach.Controls.Add(this.label1);
            this.grbTKSach.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbTKSach.ForeColor = System.Drawing.Color.MidnightBlue;
            this.grbTKSach.Location = new System.Drawing.Point(69, 34);
            this.grbTKSach.Name = "grbTKSach";
            this.grbTKSach.Size = new System.Drawing.Size(772, 189);
            this.grbTKSach.TabIndex = 8;
            this.grbTKSach.TabStop = false;
            this.grbTKSach.Text = "Thống kê sách";
            // 
            // txtSoLuongChoMuon
            // 
            this.txtSoLuongChoMuon.Location = new System.Drawing.Point(587, 140);
            this.txtSoLuongChoMuon.Name = "txtSoLuongChoMuon";
            this.txtSoLuongChoMuon.Size = new System.Drawing.Size(162, 32);
            this.txtSoLuongChoMuon.TabIndex = 1;
            // 
            // txtSoLuongMuon
            // 
            this.txtSoLuongMuon.Location = new System.Drawing.Point(587, 31);
            this.txtSoLuongMuon.Name = "txtSoLuongMuon";
            this.txtSoLuongMuon.Size = new System.Drawing.Size(162, 32);
            this.txtSoLuongMuon.TabIndex = 1;
            // 
            // txtSoLuongSach
            // 
            this.txtSoLuongSach.Location = new System.Drawing.Point(191, 147);
            this.txtSoLuongSach.Name = "txtSoLuongSach";
            this.txtSoLuongSach.Size = new System.Drawing.Size(162, 32);
            this.txtSoLuongSach.TabIndex = 1;
            // 
            // txtSoLuongCon
            // 
            this.txtSoLuongCon.Location = new System.Drawing.Point(587, 90);
            this.txtSoLuongCon.Name = "txtSoLuongCon";
            this.txtSoLuongCon.Size = new System.Drawing.Size(162, 32);
            this.txtSoLuongCon.TabIndex = 1;
            // 
            // txtSoLuongNXB
            // 
            this.txtSoLuongNXB.Location = new System.Drawing.Point(191, 90);
            this.txtSoLuongNXB.Name = "txtSoLuongNXB";
            this.txtSoLuongNXB.Size = new System.Drawing.Size(162, 32);
            this.txtSoLuongNXB.TabIndex = 1;
            // 
            // txtSoLuongChuDe
            // 
            this.txtSoLuongChuDe.Location = new System.Drawing.Point(191, 34);
            this.txtSoLuongChuDe.Name = "txtSoLuongChuDe";
            this.txtSoLuongChuDe.Size = new System.Drawing.Size(162, 32);
            this.txtSoLuongChuDe.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Navy;
            this.label5.Location = new System.Drawing.Point(419, 84);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Số lượng còn:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Navy;
            this.label11.Location = new System.Drawing.Point(419, 147);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(146, 20);
            this.label11.TabIndex = 0;
            this.label11.Text = "Số lượng cho mượn";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Navy;
            this.label4.Location = new System.Drawing.Point(419, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Số lượng mượn:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(47, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Số lượng sách:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(47, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Số lượng NXB:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(47, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Số lượng chủ đề:";
            // 
            // chartThongKeSach
            // 
            chartArea1.Name = "ChartArea1";
            this.chartThongKeSach.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartThongKeSach.Legends.Add(legend1);
            this.chartThongKeSach.Location = new System.Drawing.Point(886, 34);
            this.chartThongKeSach.Name = "chartThongKeSach";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartThongKeSach.Series.Add(series1);
            this.chartThongKeSach.Size = new System.Drawing.Size(407, 189);
            this.chartThongKeSach.TabIndex = 11;
            this.chartThongKeSach.Text = "chart1";
            // 
            // chartDocGia
            // 
            chartArea2.Name = "ChartArea1";
            this.chartDocGia.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartDocGia.Legends.Add(legend2);
            this.chartDocGia.Location = new System.Drawing.Point(886, 238);
            this.chartDocGia.Name = "chartDocGia";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartDocGia.Series.Add(series2);
            this.chartDocGia.Size = new System.Drawing.Size(407, 189);
            this.chartDocGia.TabIndex = 11;
            this.chartDocGia.Text = "chart1";
            // 
            // ThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1363, 777);
            this.Controls.Add(this.chartDocGia);
            this.Controls.Add(this.chartThongKeSach);
            this.Controls.Add(this.dgvDocGiaChuaTra);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.grbTKDocGia);
            this.Controls.Add(this.grbTKSach);
            this.Name = "ThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ThongKe";
            this.Load += new System.EventHandler(this.ThongKe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocGiaChuaTra)).EndInit();
            this.grbTKDocGia.ResumeLayout(false);
            this.grbTKDocGia.PerformLayout();
            this.grbTKSach.ResumeLayout(false);
            this.grbTKSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartThongKeSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDocGia)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDocGiaChuaTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox grbTKDocGia;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSoLuongDocGiaChuaTra;
        private System.Windows.Forms.TextBox txtSoLuongDocGia;
        private System.Windows.Forms.GroupBox grbTKSach;
        private System.Windows.Forms.TextBox txtSoLuongChoMuon;
        private System.Windows.Forms.TextBox txtSoLuongMuon;
        private System.Windows.Forms.TextBox txtSoLuongSach;
        private System.Windows.Forms.TextBox txtSoLuongCon;
        private System.Windows.Forms.TextBox txtSoLuongNXB;
        private System.Windows.Forms.TextBox txtSoLuongChuDe;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartThongKeSach;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDocGia;
    }
}