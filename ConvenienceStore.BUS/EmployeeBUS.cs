using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.BUS
{
    public class EmployeeBUS
    {
        private EmployeeDAL dal = new EmployeeDAL();

        public List<Employee> GetAllEmployees()
        {
            return dal.GetAll();
        }

        public Employee GetByID(int id)
        {
            return dal.GetByID(id);
        }

        public void AddEmployee(Employee e)
        {
            if (string.IsNullOrWhiteSpace(e.Username) || string.IsNullOrWhiteSpace(e.Password))
                throw new System.Exception("Tên đăng nhập và mật khẩu không được trống!");

            dal.Insert(e);
        }

        public void UpdateEmployee(Employee e)
        {
            if (e.EmployeeID <= 0)
                throw new System.Exception("ID nhân viên không hợp lệ!");
            dal.Update(e);
        }

        public void DeleteEmployee(int id)
        {
            dal.Delete(id);
        }

        public Employee Login(string username, string password)
        {
            var emp = dal.Login(username, password);
            if (emp == null)
                throw new System.Exception("Sai tên đăng nhập hoặc mật khẩu!");
            return emp;
        }
    }
}
