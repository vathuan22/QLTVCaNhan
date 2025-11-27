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
    public partial class FormQLKS : Form
    {
        KeSachBL keSachBL = new KeSachBL();
        List<KeSach> listKeSach = new List<KeSach>();
        public FormQLKS()
        {
            InitializeComponent();
        }

        private void LoadKeSach()
        {
            listKeSach = keSachBL.GetAll();
            listViewKeSach.Items.Clear();

            // Cài đặt hiển thị cho ListView (Chỉ cần chạy 1 lần trong Form_Load)
            if (listViewKeSach.Columns.Count == 0)
            {
                // Giả định tên control là listViewKeSach
                listViewKeSach.View = View.Details;
                listViewKeSach.FullRowSelect = true;
                listViewKeSach.Columns.Add("Mã kệ sách", 100);
                listViewKeSach.Columns.Add("Tên kệ sách", 200);
            }

            foreach (var ks in listKeSach)
            {
                // Mã kệ sách thường là NChar(10) nên cần Trim()
                var item = new ListViewItem(ks.MaKeSach.Trim());
                item.SubItems.Add(ks.TenKeSach);
                listViewKeSach.Items.Add(item);
            }
        }
        private void ClearInputs()
        {
            // Giả định tên control là txtTenKeSach
            txtTenKeSach.Clear();
            txtTenKeSach.Focus();
        }
        private void listViewChuDe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewKeSach.SelectedItems.Count > 0)
            {
                var item = listViewKeSach.SelectedItems[0];
                // SubItems[1] là cột TenKeSach
                txtTenKeSach.Text = item.SubItems[1].Text;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKeSach.Text))
            {
                MessageBox.Show("Tên kệ sách không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            KeSach ks = new KeSach
            {
                MaKeSach = null, // Để null, SP sẽ tự sinh mã
                TenKeSach = txtTenKeSach.Text.Trim()
            };

            keSachBL.Insert(ks);
            LoadKeSach();
            ClearInputs();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (listViewKeSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn kệ sách cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa kệ sách này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Lấy Mã Kệ Sách từ cột đầu tiên của item được chọn
                KeSach ks = new KeSach
                {
                    MaKeSach = listViewKeSach.SelectedItems[0].SubItems[0].Text.Trim()
                };

                keSachBL.Delete(ks);
                LoadKeSach();
                ClearInputs();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (listViewKeSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn kệ sách cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenKeSach.Text))
            {
                MessageBox.Show("Tên kệ sách không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Lấy Mã Kệ Sách từ item được chọn và Tên Kệ Sách từ TextBox
            KeSach ks = new KeSach
            {
                MaKeSach = listViewKeSach.SelectedItems[0].SubItems[0].Text.Trim(),
                TenKeSach = txtTenKeSach.Text.Trim()
            };

            keSachBL.Update(ks);
            LoadKeSach();
            ClearInputs();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormQLKS_Load(object sender, EventArgs e)
        {
            LoadKeSach();
        }
    }
}
