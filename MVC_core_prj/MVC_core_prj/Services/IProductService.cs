using MVC_core_prj.Models;
namespace MVC_core_prj.Services
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts();
        Product? GetProductById(int id);

    }
}
