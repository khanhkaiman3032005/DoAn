using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvenienceStore.BUS
{
    public class AppEvents
    {
        public static event EventHandler CategoriesChanged;

        // Hàm để phát tín hiệu cho các form khác biết
        public static void RaiseCategoriesChanged()
        {
            CategoriesChanged?.Invoke(null, EventArgs.Empty);
        }

        public static event Action CategoryUpdated;
        public static event Action ProductUpdated;
        public static event Action CustomerUpdated;

        public static void RaiseCategoryUpdated() => CategoryUpdated?.Invoke();
        public static void RaiseProductUpdated() => ProductUpdated?.Invoke();
        public static void RaiseCustomerUpdated() => CustomerUpdated?.Invoke();
    }
}
