using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.DAL
{
    public class InvoiceDetailDAL
    {
        private ConvenienceStoreDBEntities2 db = new ConvenienceStoreDBEntities2();

        public List<InvoiceDetail> GetByInvoiceID(int invoiceID)
        {
            return db.InvoiceDetail.Where(d => d.InvoiceID == invoiceID).ToList();
        }

        public void Insert(InvoiceDetail d)
        {
            db.InvoiceDetail.Add(d);
            db.SaveChanges();
        }

        public void Update(InvoiceDetail d)
        {
            var detail = db.InvoiceDetail.FirstOrDefault(x => x.InvoiceDetailID == d.InvoiceDetailID);
            if (detail != null)
            {
                detail.ProductID = d.ProductID;
                detail.Quantity = d.Quantity;
                detail.UnitPrice = d.UnitPrice;
                db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var detail = db.InvoiceDetail.FirstOrDefault(x => x.InvoiceDetailID == id);
            if (detail != null)
            {
                db.InvoiceDetail.Remove(detail);
                db.SaveChanges();
            }
        }
    }
}
