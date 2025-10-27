using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.DAL
{
    public class CustomerDAL
    {
        private ConvenienceStoreDBEntities2 db = new ConvenienceStoreDBEntities2();

        public List<Customer> GetAll()
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                return db.Customer.ToList();
            }
        }

        public Customer GetByID(int id)
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                return db.Customer.Find(id);
            }
        }

        public void Insert(Customer c)
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                db.Customer.Add(c);
                db.SaveChanges();
            }
        }

        public void Update(Customer c)
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                var existing = db.Customer.Find(c.CustomerID);
                if (existing != null)
                {
                    existing.CustomerName = c.CustomerName;
                    existing.Phone = c.Phone;
                    existing.Points = c.Points;
                    db.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                var c = db.Customer.Find(id);
                if (c != null)
                {
                    db.Customer.Remove(c);
                    db.SaveChanges();
                }
            }
        }
    }
}
