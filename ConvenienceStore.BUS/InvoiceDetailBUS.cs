using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.BUS
{
    public class InvoiceDetailBUS
    {
        private InvoiceDetailDAL dal = new InvoiceDetailDAL();

        public List<InvoiceDetail> GetDetailsByInvoice(int invoiceID)
        {
            return dal.GetByInvoiceID(invoiceID);
        }

        public void AddDetail(InvoiceDetail d)
        {
            if (d.Quantity <= 0)
                throw new System.Exception("Số lượng phải lớn hơn 0!");
            dal.Insert(d);
        }

        public void UpdateDetail(InvoiceDetail d)
        {
            dal.Update(d);
        }

        public void DeleteDetail(int id)
        {
            dal.Delete(id);
        }
    }
}
