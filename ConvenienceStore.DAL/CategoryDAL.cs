using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.DAL
{
    public class CategoryDAL
    {
        public List<Category> GetAll()
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                db.Configuration.LazyLoadingEnabled = false; // 🔥 tắt lazy load
                db.Configuration.ProxyCreationEnabled = false; // 🔥 tắt tạo proxy động
                return db.Category.ToList();
            }
        }

        public Category GetByID(int id)
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                return db.Category.FirstOrDefault(c => c.CategoryID == id);
            }
        }

        public void Insert(Category c)
        {
            try
            {
                using (var db = new ConvenienceStoreDBEntities2())
                {
                    db.Category.Add(c);
                    db.SaveChanges();
                }
            }
            catch (DbUpdateException dbEx)
            {
                var inner = dbEx.InnerException?.InnerException?.Message ?? dbEx.Message;
                throw new Exception("Lỗi khi thêm loại hàng: " + inner);
            }
        }

        public void Update(Category c)
        {
            try
            {
                using (var db = new ConvenienceStoreDBEntities2())
                {
                    var existing = db.Category.FirstOrDefault(x => x.CategoryID == c.CategoryID);
                    if (existing == null) throw new Exception("Không tìm thấy loại hàng để cập nhật.");
                    existing.CategoryName = c.CategoryName;
                    db.SaveChanges();
                }
            }
            catch (DbUpdateException dbEx)
            {
                var inner = dbEx.InnerException?.InnerException?.Message ?? dbEx.Message;
                throw new Exception("Lỗi khi cập nhật loại hàng: " + inner);
            }
        }

        public void Delete(int id)
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                var cat = db.Category.FirstOrDefault(c => c.CategoryID == id);
                if (cat != null)
                {
                    // Kiểm tra xem có sản phẩm nào dùng loại này không
                    bool hasProducts = db.Product.Any(p => p.CategoryID == id);
                    if (hasProducts)
                        throw new Exception("Không thể xóa loại hàng vì vẫn còn sản phẩm thuộc loại này!");

                    db.Category.Remove(cat);
                    db.SaveChanges();
                }
            }
        }

    }
}
