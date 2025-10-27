using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConvenienceStore.BUS;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.GUI
{
    public partial class frmCategory : Form
    {
        public event EventHandler CategoryUpdated;
        private CategoryBUS bus = new CategoryBUS();

        public frmCategory()
        {
            InitializeComponent();
        }

        private void frmCategory_Load(object sender, EventArgs e)
        {
            dgvCategory.DataSource = bus.GetAll();
            ConfigureGrid();
            LoadData();

            dgvCategory.Columns["CategoryID"].HeaderText = "Mã loại hàng";
            dgvCategory.Columns["CategoryName"].HeaderText = "Tên loại hàng";

            if (dgvCategory.Columns["Product"] != null)
                dgvCategory.Columns["Product"].Visible = false;
        }

        private void ConfigureGrid()
        {
            dgvCategory.AutoGenerateColumns = false;
            dgvCategory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategory.ReadOnly = true;
            dgvCategory.AllowUserToAddRows = false;
            dgvCategory.MultiSelect = false;
            dgvCategory.RowHeadersVisible = false;
            dgvCategory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadData()
        {
            dgvCategory.DataSource = bus.GetAll();
        }

        private void dgvCategory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCategoryID.Text = dgvCategory.Rows[e.RowIndex].Cells["CategoryID"].Value.ToString();
                txtCategoryName.Text = dgvCategory.Rows[e.RowIndex].Cells["CategoryName"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var c = new Category { CategoryName = txtCategoryName.Text.Trim() };
                bus.AddCategory(c);
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                btnRefresh.PerformClick();
                CategoryUpdated?.Invoke(this, EventArgs.Empty);
                AppEvents.RaiseCategoriesChanged();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCategoryID.Text)) throw new Exception("Chưa chọn loại hàng.");
                var c = new Category
                {
                    CategoryID = int.Parse(txtCategoryID.Text),
                    CategoryName = txtCategoryName.Text.Trim()
                };
                bus.UpdateCategory(c);
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                CategoryUpdated?.Invoke(this, EventArgs.Empty);
                AppEvents.RaiseCategoriesChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCategoryID.Text)) throw new Exception("Chưa chọn loại hàng.");
                int id = int.Parse(txtCategoryID.Text);
                if (MessageBox.Show("Bạn có chắc muốn xóa loại này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                bus.DeleteCategory(id);
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                btnRefresh.PerformClick();
                CategoryUpdated?.Invoke(this, EventArgs.Empty);
                AppEvents.RaiseCategoriesChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtCategoryID.Clear();
            txtCategoryName.Clear();
            LoadData();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtCategoryID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
