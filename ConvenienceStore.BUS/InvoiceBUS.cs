using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.BUS
{
    public class InvoiceBUS
    {
        private InvoiceDAL dal = new InvoiceDAL();

        public List<Invoice> GetAllInvoices()
        {
            return dal.GetAll();
        }

        public Invoice GetByID(int id)
        {
            return dal.GetByID(id);
        }

        public void AddInvoice(Invoice i)
        {
            if (i.EmployeeID <= 0)
                throw new System.Exception("Phải có nhân viên lập hóa đơn!");
            dal.Insert(i);
        }

        public void UpdateInvoice(Invoice i)
        {
            dal.Update(i);
        }

        public void DeleteInvoice(int id)
        {
            dal.Delete(id);
        }
    }
}
