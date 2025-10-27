using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.GUI
{
    public partial class frmReport : Form
    {
        public frmReport()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            cboReportType.SelectedIndex = 0; // Mặc định "Theo ngày"
            dtpFromDate.Value = DateTime.Now.AddDays(-7);
            dtpToDate.Value = DateTime.Now;

            chartRevenue.Series.Clear();
            chartRevenue.ChartAreas.Add(new ChartArea("MainArea"));
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                DateTime from = dtpFromDate.Value.Date;
                DateTime to = dtpToDate.Value.Date.AddDays(1); // lấy đến hết ngày chọn

                string reportType = cboReportType.SelectedItem.ToString();

                // Lấy hóa đơn trong khoảng thời gian, an toàn với Date nullable
                var invoices = db.Invoice
                    .Where(i => i.Date.HasValue && i.Date.Value >= from && i.Date.Value < to)
                    .ToList();

                if (!invoices.Any())
                {
                    MessageBox.Show("Không có dữ liệu trong khoảng thời gian này!", "Thông báo");
                    dgvReport.DataSource = null;
                    chartRevenue.Series.Clear();
                    txtTotalRevenue.Text = "0";
                    txtInvoiceCount.Text = "0";
                    txtBestProduct.Text = "Không có";
                    return;
                }

                // Hiển thị danh sách hóa đơn
                var reportData = invoices.Select(i => new
                {
                    MãHóaĐơn = i.InvoiceID,
                    Ngày = i.Date.HasValue ? i.Date.Value.ToString("dd/MM/yyyy") : "",
                    TổngTiền = i.Total ?? 0
                }).ToList();
                dgvReport.DataSource = reportData;

                // Tổng doanh thu & số hóa đơn
                decimal totalRevenue = invoices.Sum(i => i.Total ?? 0);
                int invoiceCount = invoices.Count;

                // --- TÌM SẢN PHẨM BÁN CHẠY NHẤT (sử dụng method syntax để tránh lỗi parser)
                var bestProduct = db.InvoiceDetail
                    .Join(db.Invoice, d => d.InvoiceID, inv => inv.InvoiceID, (d, inv) => new { Detail = d, Inv = inv })
                    .Where(x => x.Inv.Date.HasValue && x.Inv.Date.Value >= from && x.Inv.Date.Value < to)
                    .Join(db.Product, x => x.Detail.ProductID, p => p.ProductID, (x, p) => new { x.Detail, x.Inv, Product = p })
                    .GroupBy(x => x.Product.ProductName)
                    .Select(g => new
                    {
                        ProductName = g.Key,
                        TotalQuantity = g.Sum(x => x.Detail.Quantity)
                    })
                    .OrderByDescending(x => x.TotalQuantity)
                    .FirstOrDefault();

                // Cập nhật textbox/label
                txtTotalRevenue.Text = $"{totalRevenue:N0} VNĐ";
                txtInvoiceCount.Text = invoiceCount.ToString();
                txtBestProduct.Text = bestProduct?.ProductName ?? "Không có";

                // VẼ BIỂU ĐỒ theo ngày (cột)
                chartRevenue.Series.Clear();
                if (chartRevenue.ChartAreas.Count == 0) chartRevenue.ChartAreas.Add(new System.Windows.Forms.DataVisualization.Charting.ChartArea());
                chartRevenue.ChartAreas[0].AxisX.Title = "Ngày";
                chartRevenue.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";

                var chartSeries = new System.Windows.Forms.DataVisualization.Charting.Series("Doanh thu")
                {
                    ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column
                };

                var groupedData = invoices
                    .Where(i => i.Date.HasValue)
                    .GroupBy(i => i.Date.Value.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Total = g.Sum(i => i.Total ?? 0)
                    })
                    .OrderBy(g => g.Date)
                    .ToList();



                foreach (var item in groupedData)
                {
                    chartSeries.Points.AddXY(item.Date.ToString("dd/MM"), item.Total);
                }

                chartRevenue.Series.Add(chartSeries);
            }
        }

        private void txtTotalRevenue_TextChanged(object sender, EventArgs e)
        {

        }

        private void chartRevenue_Click(object sender, EventArgs e)
        {

        }

        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy dòng được chọn
                var row = dgvReport.Rows[e.RowIndex];

                // Kiểm tra cột có tên "Ngày"
                if (row.Cells["Ngày"] == null || row.Cells["Ngày"].Value == null)
                {
                    MessageBox.Show("Không tìm thấy ngày trong dòng được chọn.", "Thông báo");
                    return;
                }

                // Lấy ngày từ dòng
                DateTime selectedDate;
                try
                {
                    selectedDate = Convert.ToDateTime(row.Cells["Ngày"].Value);
                }
                catch
                {
                    MessageBox.Show("Dữ liệu ngày không hợp lệ.", "Lỗi");
                    return;
                }

                // Mở form chi tiết doanh thu trong ngày đó
                frmReportDetail detailForm = new frmReportDetail(selectedDate);
                detailForm.ShowDialog();
            }
        }

        private void txtBestProduct_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtInvoiceCount_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblBestProduct_Click(object sender, EventArgs e)
        {

        }

        private void lblInvoiceCount_Click(object sender, EventArgs e)
        {

        }
    }
}
