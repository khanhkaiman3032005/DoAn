using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.DAL
{
    public class ProductDAL
    {
        private ConvenienceStoreDBEntities2 db = new ConvenienceStoreDBEntities2();
        public List<Product> GetAll()
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                return db.Product.ToList();
            }
        }

        public Product GetByID(int id)
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                return db.Product.FirstOrDefault(p => p.ProductID == id);
            }
        }

        public void Insert(Product p)
        {
            try
            {
                using (var db = new ConvenienceStoreDBEntities2())
                {
                    db.Product.Add(p);
                    db.SaveChanges();
                }
            }
            catch (DbUpdateException dbEx)
            {
                var inner = dbEx.InnerException?.InnerException?.Message ?? dbEx.Message;
                throw new Exception("Lỗi khi thêm sản phẩm: " + inner);
            }
        }
        public void Update(Product p)
        {
            try
            {
                using (var db = new ConvenienceStoreDBEntities2())
                {
                    var existing = db.Product.FirstOrDefault(x => x.ProductID == p.ProductID);
                    if (existing == null) throw new Exception("Không tìm thấy sản phẩm để cập nhật.");

                    existing.ProductName = p.ProductName;
                    existing.CategoryID = p.CategoryID;
                    existing.Price = p.Price;
                    existing.Quantity = p.Quantity;
                    existing.Unit = p.Unit;

                    db.SaveChanges();
                }
            }
            catch (DbUpdateException dbEx)
            {
                var inner = dbEx.InnerException?.InnerException?.Message ?? dbEx.Message;
                throw new Exception("Lỗi khi cập nhật sản phẩm: " + inner);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (var db = new ConvenienceStoreDBEntities2())
                {
                    var p = db.Product.FirstOrDefault(x => x.ProductID == id);
                    if (p != null)
                    {
                        db.Product.Remove(p);
                        db.SaveChanges();
                    }
                }
            }
            catch (DbUpdateException dbEx)
            {
                var inner = dbEx.InnerException?.InnerException?.Message ?? dbEx.Message;
                throw new Exception("Lỗi khi xóa sản phẩm: " + inner);
            }
        }

    }
}
