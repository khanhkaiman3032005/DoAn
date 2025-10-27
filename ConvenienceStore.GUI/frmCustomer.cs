using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ConvenienceStore.BUS;
using ConvenienceStore.DAL;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.GUI
{
    public partial class frmCustomer : Form
    {
        private CustomerBUS bus = new CustomerBUS();
        public frmCustomer()
        {
            InitializeComponent();
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                var list = db.Customer
                    .Select(c => new CustomerDTO
                    {
                        CustomerID = c.CustomerID,
                        CustomerName = c.CustomerName,
                        Phone = c.Phone,
                        Points = c.Points
                    })
                    .ToList();

                dgvCustomer.AutoGenerateColumns = true;
                dgvCustomer.DataSource = list;
            }

            dgvCustomer.DataSource = bus.GetAllCustomers();
            dgvCustomer.Columns["CustomerID"].HeaderText = "Mã KH";
            dgvCustomer.Columns["CustomerName"].HeaderText = "Tên KH";
            dgvCustomer.Columns["Phone"].HeaderText = "Số điện thoại";
            dgvCustomer.Columns["Points"].HeaderText = "Điểm";

            

        }



        private void SearchCustomer()
        {
            string keyword = txtSearch.Text.Trim();

            using (var db = new ConvenienceStoreDBEntities2())
            {
                var query = db.Customer.AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    query = query.Where(c => c.CustomerName.Contains(keyword) || c.Phone.Contains(keyword));
                }

                var list = query
                    .Select(c => new
                    {
                        c.CustomerID,
                        c.CustomerName,
                        c.Phone,
                        c.Points
                    })
                    .ToList();

                dgvCustomer.DataSource = list;
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCustomerID.Text = dgvCustomer.Rows[e.RowIndex].Cells["CustomerID"].Value.ToString();
                txtCustomerName.Text = dgvCustomer.Rows[e.RowIndex].Cells["CustomerName"].Value.ToString();
                txtPhone.Text = dgvCustomer.Rows[e.RowIndex].Cells["Phone"].Value.ToString();
                txtPoints.Text = dgvCustomer.Rows[e.RowIndex].Cells["Points"].Value.ToString();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtPhone.Clear();
            txtPoints.Text = "0";
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var c = new Customer
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Points = int.Parse(txtPoints.Text)
                };

                bus.AddCustomer(c);
                MessageBox.Show("Thêm khách hàng thành công!");
                LoadData();
                AppEvents.RaiseCustomerUpdated();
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
                if (dgvCustomer.CurrentRow != null)
                {
                    int id = (int)dgvCustomer.CurrentRow.Cells["CustomerID"].Value;
                    var c = new Customer
                    {
                        CustomerID = id,
                        CustomerName = txtCustomerName.Text.Trim(),
                        Phone = txtPhone.Text.Trim(),
                        Points = int.Parse(txtPoints.Text)
                    };

                    bus.UpdateCustomer(c);
                    MessageBox.Show("Cập nhật thành công!");
                    LoadData();
                    AppEvents.RaiseCustomerUpdated();
                }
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
                // Kiểm tra xem có khách hàng nào được chọn không
                if (string.IsNullOrEmpty(txtCustomerID.Text))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int customerId = int.Parse(txtCustomerID.Text);

                // Xác nhận người dùng thật sự muốn xóa
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa khách hàng này không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (var db = new ConvenienceStoreDBEntities2())
                    {
                        var customer = db.Customer.FirstOrDefault(c => c.CustomerID == customerId);
                        if (customer == null)
                        {
                            MessageBox.Show("Không tìm thấy khách hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Xóa khách hàng
                        db.Customer.Remove(customer);
                        db.SaveChanges();
                    }

                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData(); // Gọi hàm load lại danh sách
                    ClearInputFields(); // Làm trống các textbox
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                // Lỗi này thường do khách hàng có dữ liệu liên quan (ví dụ: hóa đơn)
                MessageBox.Show("Không thể xóa khách hàng này vì có dữ liệu liên quan trong bảng khác (ví dụ hóa đơn).",
                    "Lỗi ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi xóa khách hàng:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputFields()
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtPhone.Clear();
            txtPoints.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchCustomer();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblCustomerName_Click(object sender, EventArgs e)
        {

        }
    }
}
