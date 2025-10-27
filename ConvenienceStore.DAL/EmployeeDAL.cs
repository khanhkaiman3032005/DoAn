using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.DAL
{
    public class EmployeeDAL
    {
        private ConvenienceStoreDBEntities2 db = new ConvenienceStoreDBEntities2();

        public List<Employee> GetAll()
        {
            return db.Employee.ToList();
        }

        public Employee GetByID(int id)
        {
            return db.Employee.FirstOrDefault(e => e.EmployeeID == id);
        }

        public void Insert(Employee e)
        {
            db.Employee.Add(e);
            db.SaveChanges();
        }

        public void Update(Employee e)
        {
            var emp = db.Employee.FirstOrDefault(x => x.EmployeeID == e.EmployeeID);
            if (emp != null)
            {
                emp.FullName = e.FullName;
                emp.Username = e.Username;
                emp.Password = e.Password;
                emp.Role = e.Role;
                db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var emp = db.Employee.FirstOrDefault(x => x.EmployeeID == id);
            if (emp != null)
            {
                db.Employee.Remove(emp);
                db.SaveChanges();
            }
        }

        public Employee Login(string username, string password)
        {
            return db.Employee.FirstOrDefault(e => e.Username == username && e.Password == password);
        }
    }
}
