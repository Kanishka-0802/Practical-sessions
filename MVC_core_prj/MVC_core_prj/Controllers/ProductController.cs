using Microsoft.AspNetCore.Mvc;
using MVC_core_prj.Services;

namespace MVC_core_prj.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        public IActionResult Index()
        {
            var productdetails = _productService.GetAllProducts();
            return View(productdetails);
        }

        public IActionResult Details(int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null)
                return NotFound();
            return View(product);
        }
    
}
}
