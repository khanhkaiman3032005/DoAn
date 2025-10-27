using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.DAL
{
    public class InvoiceDAL
    {
        private ConvenienceStoreDBEntities2 db = new ConvenienceStoreDBEntities2();

        public List<Invoice> GetAll()
        {
            return db.Invoice.ToList();
        }

        public Invoice GetByID(int id)
        {
            return db.Invoice.FirstOrDefault(i => i.InvoiceID == id);
        }

        public void Insert(Invoice i)
        {
            db.Invoice.Add(i);
            db.SaveChanges();
        }

        public void Update(Invoice i)
        {
            var inv = db.Invoice.FirstOrDefault(x => x.InvoiceID == i.InvoiceID);
            if (inv != null)
            {
                inv.CustomerID = i.CustomerID;
                inv.EmployeeID = i.EmployeeID;
                inv.Date = i.Date;
                inv.Total = i.Total;
                db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var inv = db.Invoice.FirstOrDefault(x => x.InvoiceID == id);
            if (inv != null)
            {
                db.Invoice.Remove(inv);
                db.SaveChanges();
            }
        }
    }
}
