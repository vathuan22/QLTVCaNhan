using BusinessLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccess;
namespace QLTVCaNhan
{
    public partial class FormQLTacGia : Form
    {
        TacGiaBL tgBL = new TacGiaBL();
        List<TacGia> listTG = new List<TacGia>();

        public FormQLTacGia()
        {
            InitializeComponent();
        }
        private void LoadTacGia()
        {
            listTG = tgBL.GetAll();
            listViewTG.Items.Clear();

            foreach (var tg in listTG)
            {
                var item = new ListViewItem(tg.MaTacGia.Trim());
                item.SubItems.Add(tg.TenTacGia);
                listViewTG.Items.Add(item);
            }
        }
        private void FormQLTacGia_Load(object sender, EventArgs e)
        {
            LoadTacGia();
        }

        private void listViewTG_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewTG.SelectedItems.Count > 0)
            {
                var item = listViewTG.SelectedItems[0];
                txtTenTG.Text = item.SubItems[1].Text;
            }
        }

        private void txtTenTG_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenTG.Text))
            {
                MessageBox.Show("Tên tác giả không được để trống.");
                return;
            }

            TacGia tg = new TacGia
            {
                MaTacGia = null, // để stored procedure tự sinh
                TenTacGia = txtTenTG.Text.Trim()
            };

            tgBL.Insert(tg);
            LoadTacGia();
            ClearInputs();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (listViewTG.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn tác giả cần xóa.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa tác giả này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                TacGia tg = new TacGia
                {
                    MaTacGia = listViewTG.SelectedItems[0].SubItems[0].Text.Trim()
                };

                tgBL.Delete(tg);
                LoadTacGia();
                ClearInputs();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (listViewTG.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn tác giả cần sửa.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenTG.Text))
            {
                MessageBox.Show("Tên tác giả không được để trống.");
                return;
            }

            TacGia tg = new TacGia
            {
                MaTacGia = listViewTG.SelectedItems[0].SubItems[0].Text.Trim(),
                TenTacGia = txtTenTG.Text.Trim()
            };

            tgBL.Update(tg);
            LoadTacGia();
            ClearInputs();
        }
        private void ClearInputs()
        {
            txtTenTG.Clear();
            txtTenTG.Focus();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
