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
    public partial class FormQLNXB : Form
    {
        NhaXuatBanBL nhaXuatBanBL = new NhaXuatBanBL();
        List<NhaXuatBan> listNhaXuatBan = new List<NhaXuatBan>();
        public FormQLNXB()
        {
            InitializeComponent();
        }
        private void LoadNhaXuatBan()
        {
            listNhaXuatBan = nhaXuatBanBL.GetAll();
            listViewNXB.Items.Clear();
            foreach (var nxb in listNhaXuatBan)
            {
                var item = new ListViewItem(nxb.MaNXB);
                item.SubItems.Add(nxb.TenNXB);
                listViewNXB.Items.Add(item);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNXB.Text))
            {
                MessageBox.Show("Tên nhà xuất bản không được để trống.");
                return;
            }

            NhaXuatBan nxb = new NhaXuatBan
            {
                MaNXB = null,
                TenNXB = txtTenNXB.Text.Trim()
            };

            nhaXuatBanBL.Insert(nxb);
            LoadNhaXuatBan();
            txtTenNXB.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (listViewNXB.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhà xuất bản cần xóa");
                return;
            }

            NhaXuatBan nxb = new NhaXuatBan
            {
                MaNXB = listViewNXB.SelectedItems[0].SubItems[0].Text.Trim()
            };

            nhaXuatBanBL.Delete(nxb);
            LoadNhaXuatBan();
            txtTenNXB.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (listViewNXB.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhà xuất bản cần sửa");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenNXB.Text))
            {
                MessageBox.Show("Tên nhà xuất bản không được để trống.");
                return;
            }

            NhaXuatBan nxb = new NhaXuatBan
            {
                MaNXB = listViewNXB.SelectedItems[0].SubItems[0].Text.Trim(),
                TenNXB = txtTenNXB.Text.Trim()
            };

            nhaXuatBanBL.Update(nxb);
            LoadNhaXuatBan();
        }

        private void tbnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormQLNXB_Load(object sender, EventArgs e)
        {
            LoadNhaXuatBan();
        }

        private void listViewNXB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewNXB.SelectedItems.Count > 0)
            {
                var item = listViewNXB.SelectedItems[0];
                // Chỉ hiển thị tên nhà xuất bản, không hiển thị mã
                txtTenNXB.Text = item.SubItems[1].Text;
            }
        }
    }
}
