using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.GUI
{
    public partial class frmInvoice : Form
    {
        public frmInvoice()
        {
            InitializeComponent();
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                var list = db.Invoice
                    .Select(i => new
                    {
                        i.InvoiceID,
                        CustomerName = i.Customer != null ? i.Customer.CustomerName : "(Khách lẻ)",
                        EmployeeID = i.EmployeeID,
                        i.Date,
                        i.Total
                    })
                    .OrderByDescending(i => i.Date)
                    .ToList();

                dgvInvoice.DataSource = list;

                // Thiết lập tiêu đề cột tiếng Việt
                dgvInvoice.Columns["InvoiceID"].HeaderText = "Mã HĐ";
                dgvInvoice.Columns["CustomerName"].HeaderText = "Khách hàng";
                dgvInvoice.Columns["EmployeeID"].HeaderText = "Nhân viên";
                dgvInvoice.Columns["Date"].HeaderText = "Ngày lập";
                dgvInvoice.Columns["Total"].HeaderText = "Tổng tiền";

                dgvInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvInvoice.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvInvoice.ReadOnly = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvInvoice.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xem chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int invoiceID = Convert.ToInt32(dgvInvoice.SelectedRows[0].Cells["InvoiceID"].Value);

            // Mở form chi tiết hóa đơn (nếu có)
            frmInvoiceDetail frm = new frmInvoiceDetail(invoiceID);
            frm.ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            using (var db = new ConvenienceStoreDBEntities2())
            {
                var list = db.Invoice
                    .Where(i =>
                        i.Customer.CustomerName.ToLower().Contains(keyword) ||
                        i.InvoiceID.ToString().Contains(keyword))
                    .Select(i => new
                    {
                        i.InvoiceID,
                        CustomerName = i.Customer != null ? i.Customer.CustomerName : "(Khách lẻ)",
                        EmployeeID = i.EmployeeID,
                        i.Date,
                        i.Total
                    })
                    .OrderByDescending(i => i.Date)
                    .ToList();

                dgvInvoice.DataSource = list;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvInvoice.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int invoiceID = Convert.ToInt32(dgvInvoice.SelectedRows[0].Cells["InvoiceID"].Value);

            DialogResult confirm = MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                using (var db = new ConvenienceStoreDBEntities2())
                {
                    var details = db.InvoiceDetail.Where(d => d.InvoiceID == invoiceID);
                    db.InvoiceDetail.RemoveRange(details);

                    var invoice = db.Invoice.FirstOrDefault(i => i.InvoiceID == invoiceID);
                    if (invoice != null)
                    {
                        db.Invoice.Remove(invoice);
                        db.SaveChanges();
                        MessageBox.Show("Đã xóa hóa đơn thành công!", "Thông báo");
                        LoadData();
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void dgvInvoice_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
