using Microsoft.AspNetCore.Mvc;
using NovaShop.Services;
using NovaShop.ViewModels;

namespace NovaShop.Controllers
{
    public class ShopController : Controller
    {
        private readonly ProductService _productService;

        public ShopController(ProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index(string? searchTerm)
        {
            List<ProductViewModel> products;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                products = await _productService.GetAllProductsAsync();
            }
            else
            {
                products = await _productService.SearchProductsAsync(searchTerm);
            }

            ViewBag.SearchTerm = searchTerm;

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}