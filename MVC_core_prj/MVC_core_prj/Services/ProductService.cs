using MVC_core_prj.Models;
using System.Collections.Generic;
using System.Linq;

namespace MVC_core_prj.Services
{
    public class ProductService : IProductService
    {
        private readonly List<Product> products = new List<Product>()
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Description = "High Quality Laptop with 16GB RAM and 512 SSD",
                Price = 100000,
                StockQty = 20,
                ImageURL = "https://www.bing.com/th/id/OIP.30y29wUXqS17aMfWTdQ7rQHaE8?w=309&h=211&c=8&rs=1&qlt=90&o=6&dpr=1.5&pid=3.1&rm=2",
                Category = "Electronics",
                CreatedDate = DateTime.Now.AddDays(-3),
                IsActive = true,
            },
            new Product
            {
                Id = 2,
                Name = "SmartPhone",
                Description = "Latest Model with OLED Display",
                Price = 50000,
                StockQty = 10,
                ImageURL = "https://www.bing.com/th/id/OIP.30y29wUXqS17aMfWTdQ7rQHaE8?w=309&h=211&c=8&rs=1&qlt=90&o=6&dpr=1.5&pid=3.1&rm=2",
                Category = "Electronics",
                CreatedDate = DateTime.Now.AddDays(-3),
                IsActive = true,
            },
            new Product
            {
                Id = 3,
                Name = "HeadPhones",
                Description = "Wireless headphones with noise cancellation",
                Price = 1500,
                StockQty = 20,
                ImageURL = "https://www.bing.com/th/id/OIP.30y29wUXqS17aMfWTdQ7rQHaE8?w=309&h=211&c=8&rs=1&qlt=90&o=6&dpr=1.5&pid=3.1&rm=2",
                Category = "Electronics",
                CreatedDate = DateTime.Now.AddDays(-3),
                IsActive = true,
            }
        };

        public IEnumerable<Product> GetAllProducts()
        {
            return products;
        }

        public Product? GetProductById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }


    }
}
