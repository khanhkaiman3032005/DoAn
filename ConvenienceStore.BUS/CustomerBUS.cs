using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.BUS
{
    public class CustomerBUS
    {
        private CustomerDAL dal = new CustomerDAL();

        public List<CustomerDTO> GetAllCustomers()
        {
            return dal.GetAll().Select(c => new CustomerDTO
            {
                CustomerID = c.CustomerID,
                CustomerName = c.CustomerName,
                Phone = c.Phone,
                Points = c.Points
            }).ToList();
        }

        public Customer GetByID(int id)
        {
            return dal.GetByID(id);
        }

        public void AddCustomer(Customer c)
        {
            if (string.IsNullOrWhiteSpace(c.CustomerName))
                throw new Exception("Tên khách hàng không được để trống!");
            if (string.IsNullOrWhiteSpace(c.Phone))
                throw new Exception("Số điện thoại không được để trống!");
            if (c.Points < 0)
                throw new Exception("Điểm không hợp lệ!");

            dal.Insert(c);
        }

        public void UpdateCustomer(Customer c)
        {
            if (c.CustomerID <= 0)
                throw new Exception("Mã khách hàng không hợp lệ!");
            dal.Update(c);
        }

        public void DeleteCustomer(int id)
        {
            if (id <= 0)
                throw new Exception("ID không hợp lệ!");
            dal.Delete(id);
        }
    }
}
