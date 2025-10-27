using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.BUS
{
    public class ProductBUS
    {
        private ProductDAL dal = new ProductDAL();

        public List<Product> GetAll()
        {
            return dal.GetAll();
        }

        public Product GetByID(int id)
        {
            return dal.GetByID(id);
        }

        public void AddProduct(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.ProductName))
                throw new System.Exception("Tên sản phẩm không được để trống!");
            if (p.Price < 0)
                throw new System.Exception("Giá sản phẩm không hợp lệ!");

            dal.Insert(p);
        }

        public void UpdateProduct(Product p)
        {
            if (p.ProductID <= 0)
                throw new System.Exception("Mã sản phẩm không hợp lệ!");
            dal.Update(p);
        }

        public void DeleteProduct(int id)
        {
            if (id <= 0)
                throw new System.Exception("ID không hợp lệ!");
            dal.Delete(id);
        }
    }
}
