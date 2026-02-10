using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CollectionsDemo.SortByPriceAscending;

namespace CollectionsDemo
{
    public class ProductInfo
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public double Rating { get; set; }


    }
    public class SortByPriceAscending : IComparer<ProductInfo>
    {
        public int Compare(ProductInfo x, ProductInfo y)
        {
            return x.Price.CompareTo(y.Price);

        }
        public class SortByPriceDescending : IComparer<ProductInfo>
        {
            public int Compare(ProductInfo x, ProductInfo y)
            {
                return y.Price.CompareTo(x.Price);
            }
        }
        public class SortByName : IComparer<ProductInfo>
        {
            public int Compare(ProductInfo x, ProductInfo y)
            {
                return x.ProductName.CompareTo(y.ProductName);
            }
        }
        public class SortByRating : IComparer<ProductInfo>
        {
            public int Compare(ProductInfo x, ProductInfo y)
            {
                return x.Rating.CompareTo(y.Rating);

            }
        }
    }
    internal class IComparerInterfaceDemo
    {
        static void Main(string[] args)
        {
            List<ProductInfo> list = new List<ProductInfo>()
            { new ProductInfo{ProductId=1,ProductName="Laptop",Price=95000,Rating=4.5},
              new ProductInfo{ProductId=2,ProductName="Mobile",Price=48000,Rating=5},
              new ProductInfo{ProductId=3,ProductName="Headphone",Price=4000,Rating=3.3},
              new ProductInfo{ProductId=4,ProductName="Charger",Price=500,Rating=2.5},
              new ProductInfo{ProductId=5,ProductName="Mouse",Price=300,Rating=3.8},
            };
            Console.WriteLine("1.Sort by Price");
            list.Sort(new SortByPriceAscending());
            DisplayProducts(list);
            Console.WriteLine("\n2.Sort by Price Descending");
            list.Sort(new SortByPriceDescending());
            DisplayProducts(list);
            Console.WriteLine("\n3.Sort by Name");
            list.Sort(new SortByName());
            DisplayProducts(list);
            Console.WriteLine("\n4.Sort by Rating");
            list.Sort(new SortByRating());
            DisplayProducts(list);
            Console.ReadLine();
        }

          public static void DisplayProducts(List<ProductInfo> products)
        {
            foreach (var product in products)
            {
                Console.WriteLine($"ProductId :{product.ProductId},ProductName:{product.ProductName},Price:{product.Price},Rating:{product.Rating}");
            }
        }
        
    }
}