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
    public partial class FormQLDocGia : Form
    {
        DocGiaBL docGiaBL = new DocGiaBL();
        List<DocGia> listDocGia = new List<DocGia>();
        public FormQLDocGia()
        {
            InitializeComponent();
        }
        private void LoadDocGia()
        {
            listDocGia = docGiaBL.GetAll();
            listViewDocGia.Items.Clear();
            foreach (var dg in listDocGia)
            {
                var item = new ListViewItem(dg.MaDocGia);
                item.SubItems.Add(dg.TenDocGia);
                item.SubItems.Add(dg.LienLac);
                listViewDocGia.Items.Add(item);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDocGia.Text))
            {
                MessageBox.Show("Tên đọc giả không được để trống.");
                return;
            }

            DocGia dg = new DocGia
            {
                MaDocGia = null,  // Để null, stored procedure sẽ tự sinh mã
                TenDocGia = txtTenDocGia.Text.Trim(),
                LienLac = txtLienLac.Text.Trim()
            };

            docGiaBL.Insert(dg);
            LoadDocGia();
            ClearInputs();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (listViewDocGia.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đọc giả cần xóa");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa đọc giả này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DocGia dg = new DocGia
                {
                    MaDocGia = listViewDocGia.SelectedItems[0].SubItems[0].Text.Trim()
                };

                docGiaBL.Delete(dg);
                LoadDocGia();
                ClearInputs();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (listViewDocGia.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đọc giả cần sửa");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenDocGia.Text))
            {
                MessageBox.Show("Tên đọc giả không được để trống.");
                return;
            }

            DocGia dg = new DocGia
            {
                MaDocGia = listViewDocGia.SelectedItems[0].SubItems[0].Text.Trim(),
                TenDocGia = txtTenDocGia.Text.Trim(),
                LienLac = txtLienLac.Text.Trim()
            };

            docGiaBL.Update(dg);
            LoadDocGia();
        }
        private void ClearInputs()
        {
            txtTenDocGia.Clear();
            txtLienLac.Clear();
            txtTenDocGia.Focus();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listViewDocGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewDocGia.SelectedItems.Count > 0)
            {
                var item = listViewDocGia.SelectedItems[0];
                txtTenDocGia.Text = item.SubItems[1].Text;
                txtLienLac.Text = item.SubItems[2].Text;
            }
        }

        private void FormQLDocGia_Load(object sender, EventArgs e)
        {
            LoadDocGia();
        }
    }
}
