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
    public partial class frmSale : Form
    {
        private const decimal POINT_VALUE = 1000m; // 1 điểm = 1000đ
        private const decimal POINT_PER_AMOUNT = 100000m; // 100k = 1 điểm
        public frmSale()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void frmSale_Load(object sender, EventArgs e)
        {
            LoadData();
            AppEvents.CustomerUpdated += LoadCustomerAndProduct;
            AppEvents.ProductUpdated += LoadCustomerAndProduct;
            cboCustomer.SelectedIndexChanged += cboCustomer_SelectedIndexChanged;
            chkUsePoints.CheckedChanged += chkUsePoints_CheckedChanged;
            nudUsePoints.ValueChanged += (s, e2) => UpdateTotal();

        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedValue == null) return;

            using (var db = new ConvenienceStoreDBEntities2())
            {
                int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
                var customer = db.Customer.FirstOrDefault(c => c.CustomerID == customerId);
                if (customer != null)
                {
                    lblCustomerPoints.Text = (customer.Points ?? 0).ToString();
                    nudUsePoints.Maximum = customer.Points ?? 0;
                    nudUsePoints.Value = 0;
                }
            }
        }

        private void chkUsePoints_CheckedChanged(object sender, EventArgs e)
        {
            nudUsePoints.Enabled = chkUsePoints.Checked;
            if (!chkUsePoints.Checked)
            {
                nudUsePoints.Value = 0;
            }
            UpdateTotal();
        }


        private void LoadCustomerAndProduct()
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                cboCustomer.DataSource = db.Customer.ToList();
                cboCustomer.DisplayMember = "CustomerName";
                cboCustomer.ValueMember = "CustomerID";

                cboProduct.DataSource = db.Product.ToList();
                cboProduct.DisplayMember = "ProductName";
                cboProduct.ValueMember = "ProductID";
            }
        }

        private void LoadData()
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                // Load danh sách khách hàng
                cboCustomer.DataSource = db.Customer.ToList();
                cboCustomer.DisplayMember = "CustomerName";
                cboCustomer.ValueMember = "CustomerID";

                // Load danh sách sản phẩm
                cboProduct.DataSource = db.Product.ToList();
                cboProduct.DisplayMember = "ProductName";
                cboProduct.ValueMember = "ProductID";
            }

            // Thiết lập DataGridView nếu chưa có cột
            if (dgvCart.Columns.Count == 0)
            {
                dgvCart.Columns.Add("ProductID", "Mã SP");
                dgvCart.Columns.Add("ProductName", "Tên sản phẩm");
                dgvCart.Columns.Add("Quantity", "Số lượng");
                dgvCart.Columns.Add("UnitPrice", "Đơn giá");
                dgvCart.Columns.Add("TotalPrice", "Thành tiền");
            }

            dgvCart.AutoGenerateColumns = false;
            dgvCart.Rows.Clear();
            txtTotal.Text = "0";
        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new ConvenienceStoreDBEntities2())
            {
                int? customerId = cboCustomer.SelectedValue != null ? Convert.ToInt32(cboCustomer.SelectedValue) : (int?)null;

                // 1️⃣ Tạo hóa đơn mới
                var invoice = new Invoice
                {
                    CustomerID = customerId,
                    EmployeeID = 1,
                    Date = DateTime.Now,
                    Total = decimal.Parse(txtTotal.Text)
                };
                db.Invoice.Add(invoice);
                db.SaveChanges();

                // 2️⃣ Thêm chi tiết hóa đơn
                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                    decimal unitPrice = Convert.ToDecimal(row.Cells["UnitPrice"].Value);

                    var detail = new InvoiceDetail
                    {
                        InvoiceID = invoice.InvoiceID,
                        ProductID = productId,
                        Quantity = quantity,
                        UnitPrice = unitPrice
                    };
                    db.InvoiceDetail.Add(detail);
                }

                db.SaveChanges();

                // 3️⃣ Cập nhật điểm khách hàng
                if (customerId.HasValue)
                {
                    var customer = db.Customer.FirstOrDefault(c => c.CustomerID == customerId.Value);
                    if (customer != null)
                    {
                        int currentPoints = customer.Points ?? 0;
                        int usedPoints = chkUsePoints.Checked ? (int)nudUsePoints.Value : 0;

                        // Trừ điểm đã dùng
                        currentPoints = Math.Max(0, currentPoints - usedPoints);

                        // Tính điểm mới (1 điểm / 100,000đ)
                        decimal totalAfterDiscount = decimal.Parse(txtTotal.Text);
                        int pointsEarned = (int)Math.Floor(totalAfterDiscount / POINT_PER_AMOUNT);
                        currentPoints += pointsEarned;

                        customer.Points = currentPoints;
                        customer.MembershipLevel = GetMembershipLevel(currentPoints);

                        db.SaveChanges();

                        MessageBox.Show($"Thanh toán thành công!\n" +
                                        $"Điểm sử dụng: {usedPoints}\n" +
                                        $"Điểm nhận thêm: {pointsEarned}\n" +
                                        $"Tổng điểm mới: {currentPoints}\n" +
                                        $"Hạng: {customer.MembershipLevel}",
                                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                // 4️⃣ Làm mới form
                dgvCart.Rows.Clear();
                txtQuantity.Clear();
                txtTotal.Text = "0";
                lblDiscount.Text = "Giảm giá: 0đ";
                lblCustomerPoints.Text = "0";
            }
        }

        private string GetMembershipLevel(int points)
        {
            if (points >= 1000) return "Kim cương";
            if (points >= 500) return "Vàng";
            if (points >= 100) return "Bạc";
            return "Đồng";
        }





        private void button3_Click(object sender, EventArgs e)
        {
            dgvCart.Rows.Clear();
            txtQuantity.Text = "";
            txtTotal.Text = "0";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboProduct.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProduct = (Product)cboProduct.SelectedItem;
            decimal unitPrice = selectedProduct.Price;
            decimal total = unitPrice * qty;

            // Kiểm tra nếu sản phẩm đã có trong giỏ thì cộng dồn
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (Convert.ToInt32(row.Cells["ProductID"].Value) == selectedProduct.ProductID)
                {
                    int oldQty = Convert.ToInt32(row.Cells["Quantity"].Value);
                    row.Cells["Quantity"].Value = oldQty + qty;
                    row.Cells["TotalPrice"].Value = (oldQty + qty) * unitPrice;
                    UpdateTotal();
                    return;
                }
            }

            // Thêm dòng mới
            dgvCart.Rows.Add(selectedProduct.ProductID, selectedProduct.ProductName, qty, unitPrice, total);
            UpdateTotal();
        }


        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                total += Convert.ToDecimal(row.Cells["TotalPrice"].Value);
            }

            decimal discount = 0;
            if (chkUsePoints.Checked && nudUsePoints.Value > 0)
            {
                discount = (decimal)nudUsePoints.Value * POINT_VALUE;
            }

            decimal finalTotal = Math.Max(0, total - discount);
            txtTotal.Text = finalTotal.ToString("0.00");
            lblDiscount.Text = $"Giảm giá: {discount:0,0}đ";
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSale_FormClosed(object sender, FormClosedEventArgs e)
        {
            AppEvents.CustomerUpdated -= LoadCustomerAndProduct;
            AppEvents.ProductUpdated -= LoadCustomerAndProduct;
        }

        private void lblQty_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
