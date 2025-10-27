using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.BUS
{
    public class CategoryBUS
    {
        private CategoryDAL dal = new CategoryDAL();

        public List<Category> GetAll()
        {
            return dal.GetAll();
        }

        public Category GetByID(int id)
        {
            return dal.GetByID(id);
        }

        public void AddCategory(Category c)
        {
            if (string.IsNullOrWhiteSpace(c.CategoryName))
                throw new Exception("Tên loại hàng không được để trống!");
            dal.Insert(c);
        }

        public void UpdateCategory(Category c)
        {
            if (c.CategoryID <= 0) throw new Exception("Mã loại hàng không hợp lệ.");
            if (string.IsNullOrWhiteSpace(c.CategoryName)) throw new Exception("Tên loại hàng không được để trống!");
            dal.Update(c);
        }

        public void DeleteCategory(int id)
        {
            if (id <= 0) throw new Exception("ID không hợp lệ.");
            dal.Delete(id);
        }
    }
}
