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
    public partial class FormQLChuDe : Form
    {
        ChuDeBL chuDeBL = new ChuDeBL();
        List<ChuDe> listChuDe = new List<ChuDe>();
        public FormQLChuDe()
        {
            InitializeComponent();
        }

        private void FormQLChuDe_Load(object sender, EventArgs e)
        {
            LoadChuDe();
        }
        private void LoadChuDe()
        {
            listChuDe = chuDeBL.GetAll();
            listViewChuDe.Items.Clear();

            foreach (var cd in listChuDe)
            {
                var item = new ListViewItem(cd.MaChuDe);
                item.SubItems.Add(cd.TenChuDe);
                listViewChuDe.Items.Add(item);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenChuDe.Text))
            {
                MessageBox.Show("Tên chủ đề không được để trống.");
                return;
            }

            ChuDe cd = new ChuDe
            {
                MaChuDe = null,  // để SQL tự sinh
                TenChuDe = txtTenChuDe.Text.Trim()
            };

            chuDeBL.Insert(cd);
            LoadChuDe();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (listViewChuDe.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn chủ đề cần xóa");
                return;
            }

            ChuDe cd = new ChuDe
            {
                MaChuDe = listViewChuDe.SelectedItems[0].SubItems[0].Text.Trim()
            };

            chuDeBL.Delete(cd);
            LoadChuDe();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (listViewChuDe.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn chủ đề cần sửa");
                return;
            }

            ChuDe cd = new ChuDe
            {
                MaChuDe = listViewChuDe.SelectedItems[0].SubItems[0].Text.Trim(),
                TenChuDe = txtTenChuDe.Text.Trim()
            };

            chuDeBL.Update(cd);
            LoadChuDe();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listViewChuDe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewChuDe.SelectedItems.Count > 0)
            {
                var item = listViewChuDe.SelectedItems[0];

                // Không set txtMaChuDe nữa
                txtTenChuDe.Text = item.SubItems[1].Text;
            }
        }
    }
}
