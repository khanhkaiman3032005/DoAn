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
    public partial class frmReportDetail : Form
    {
        private DateTime selectedDate;

        public frmReportDetail(DateTime date)
        {
            InitializeComponent();
            selectedDate = date;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmReportDetail_Load(object sender, EventArgs e)
        {
            lblTitle.Text = $"CHI TIẾT DOANH THU NGÀY {selectedDate:dd/MM/yyyy}";

            using (var db = new ConvenienceStoreDBEntities2())
            {
                // Lấy danh sách hóa đơn trong ngày đó
                DateTime startDate = selectedDate.Date;
                DateTime endDate = startDate.AddDays(1);

                var invoices = db.Invoice
                    .Where(i => i.Date.HasValue && i.Date.Value >= startDate && i.Date.Value < endDate)
                    .Select(i => new
                    {
                        MãHóaĐơn = i.InvoiceID,
                        Ngày = i.Date,
                        TổngTiền = i.Total
                    })
                    .ToList();


                dgvInvoiceDetail.DataSource = invoices;

                // Tính tổng doanh thu
                decimal total = invoices.Sum(i => i.TổngTiền ?? 0);
                txtTotal.Text = total.ToString("N0") + " VNĐ";
            }
        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvInvoiceDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
