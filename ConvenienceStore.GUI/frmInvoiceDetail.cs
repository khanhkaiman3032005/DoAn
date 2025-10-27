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
    public partial class frmInvoiceDetail : Form
    {
        private int _invoiceID;

        public frmInvoiceDetail(int invoiceID)
        {
            InitializeComponent();
            _invoiceID = invoiceID;


        }

        private void frmInvoiceDetail_Load(object sender, EventArgs e)
        {
            txtInvoiceID.Text = _invoiceID.ToString();
            LoadInvoiceDetail();
        }

        private void LoadInvoiceDetail()
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                var details = db.InvoiceDetail
                    .Where(d => d.InvoiceID == _invoiceID)
                    .Select(d => new
                    {
                        Sản_phẩm = d.Product.ProductName,
                        Số_lượng = d.Quantity,
                        Đơn_giá = d.UnitPrice,
                        Thành_tiền = d.Quantity * d.UnitPrice
                    })
                    .ToList();

                dgvInvoiceDetail.DataSource = details;

                decimal total = details.Sum(d => d.Thành_tiền);
                txtTotal.Text = total.ToString("N2");
            }
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
