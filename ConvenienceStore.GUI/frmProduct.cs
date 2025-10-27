using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConvenienceStore.BUS;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.GUI
{
    public partial class frmProduct : Form
    {
        private ProductBUS bus = new ProductBUS();

        private CategoryBUS categoryBUS = new CategoryBUS();
        public frmProduct()
        {
            InitializeComponent();
        }

        private void frmProduct_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadCategoriesToCombo();

            using (var db = new ConvenienceStoreDBEntities2())
            {
                cboCategory.DataSource = db.Category.ToList();
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryID";
            }
            AppEvents.CategoriesChanged += OnCategoriesChanged;
        }

        private void LoadCategoriesToCombo()
        {
            var list = categoryBUS.GetAll();
            cboCategory.DataSource = null;
            cboCategory.DataSource = list;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryID";
        }

        private void OnCategoriesChanged(object sender, EventArgs e)
        {
            LoadCategoriesToCombo(); // reload lại combobox loại hàng
        }

        private void frmProduct_FormClosed(object sender, FormClosedEventArgs e)
        {
            AppEvents.CategoriesChanged -= OnCategoriesChanged;
        }


        void LoadData()
        {
            dgvProduct.AutoGenerateColumns = false;
            dgvProduct.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProduct.ReadOnly = true;
            dgvProduct.AllowUserToAddRows = false;
            dgvProduct.AllowUserToDeleteRows = false;
            dgvProduct.MultiSelect = false;
            dgvProduct.RowHeadersVisible = false;
            dgvProduct.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Thiết kế cột
            dgvProduct.Columns.Clear();
            dgvProduct.Columns.Add("ProductID", "Mã SP");
            dgvProduct.Columns["ProductID"].DataPropertyName = "ProductID";

            dgvProduct.Columns.Add("ProductName", "Tên sản phẩm");
            dgvProduct.Columns["ProductName"].DataPropertyName = "ProductName";

            dgvProduct.Columns.Add("CategoryID", "Mã loại hàng");
            dgvProduct.Columns["CategoryID"].DataPropertyName = "CategoryID";

            dgvProduct.Columns.Add("Price", "Giá bán");
            dgvProduct.Columns["Price"].DataPropertyName = "Price";

            dgvProduct.Columns.Add("Quantity", "Số lượng tồn");
            dgvProduct.Columns["Quantity"].DataPropertyName = "Quantity";

            dgvProduct.Columns.Add("Unit", "Đơn vị");
            dgvProduct.Columns["Unit"].DataPropertyName = "Unit";

            // Tùy chỉnh giao diện
            dgvProduct.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvProduct.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProduct.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvProduct.DefaultCellStyle.BackColor = Color.White;
            dgvProduct.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);

            // ✅ Thêm dòng này để hiển thị dữ liệu
            dgvProduct.DataSource = bus.GetAll();

        }

        

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ Lấy dữ liệu từ các textbox
                decimal price = 0;
                int qty = 0;

                if (!decimal.TryParse(txtPrice.Text, out price))
                {
                    MessageBox.Show("Giá không hợp lệ!");
                    return;
                }
                if (!int.TryParse(txtQuantity.Text, out qty))
                {
                    MessageBox.Show("Số lượng không hợp lệ!");
                    return;
                }

                // 2️⃣ Tạo đối tượng Product
                var p = new Product
                {
                    ProductName = txtProductName.Text.Trim(),
                    CategoryID = cboCategory.SelectedValue != null ? (int)cboCategory.SelectedValue : 0,
                    Price = price,
                    Quantity = qty,
                    Unit = txtUnit.Text
                };

                // 3️⃣ Gọi BUS để thêm sản phẩm
                bus.AddProduct(p);
                MessageBox.Show("✅ Thêm sản phẩm thành công!");

                // 4️⃣ Load lại danh sách
                LoadData();
                AppEvents.RaiseCustomerUpdated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProduct.CurrentRow == null) throw new Exception("Chưa chọn sản phẩm.");
                int id = Convert.ToInt32(dgvProduct.CurrentRow.Cells["ProductID"].Value);

                // Lấy entity tươi từ DB
                var p = bus.GetByID(id);
                if (p == null) throw new Exception("Sản phẩm không tồn tại.");

                // Validate & parse
                if (string.IsNullOrWhiteSpace(txtProductName.Text)) throw new Exception("Tên sản phẩm rỗng.");
                if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price))
                    throw new Exception("Giá không hợp lệ.");
                if (!int.TryParse(txtQuantity.Text, out int qty))
                    throw new Exception("Số lượng không hợp lệ.");

                p.ProductName = txtProductName.Text;
                p.Price = price;
                p.Quantity = qty;
                p.Unit = txtUnit.Text;
                p.CategoryID = cboCategory?.SelectedValue != null ? Convert.ToInt32(cboCategory.SelectedValue) : p.CategoryID;

                bus.UpdateProduct(p);
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                AppEvents.RaiseCustomerUpdated();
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
                if (dgvProduct.CurrentRow == null) throw new Exception("Chưa chọn sản phẩm.");
                int id = Convert.ToInt32(dgvProduct.CurrentRow.Cells["ProductID"].Value);
                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                bus.DeleteProduct(id);
                MessageBox.Show("Xóa thành công!");
                LoadData();
                AppEvents.RaiseCustomerUpdated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtProductID.Text = dgvProduct.Rows[e.RowIndex].Cells["ProductID"].Value.ToString();
                txtProductName.Text = dgvProduct.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
                cboCategory.SelectedValue = dgvProduct.Rows[e.RowIndex].Cells["CategoryID"].Value;
                txtPrice.Text = dgvProduct.Rows[e.RowIndex].Cells["Price"].Value.ToString();
                txtQuantity.Text = dgvProduct.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();
                txtUnit.Text = dgvProduct.Rows[e.RowIndex].Cells["Unit"].Value.ToString();
            }
        }

        private void txtProductID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }
    }
}
