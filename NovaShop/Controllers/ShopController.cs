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

        public async Task<IActionResult> Index(string? searchTerm,
            int? categoryId, string? sortBy, decimal? minPrice, decimal? maxPrice)
        {
            var products = await _productService
                .GetFilteredProductsAsync(searchTerm, categoryId, sortBy,
                minPrice, maxPrice);

            var categories = await _productService
                .GetCategoriesAsync();

            var viewModel = new ShopViewModel
            {
                Products = products,
                Categories = categories,
                SearchTerm = searchTerm,
                CategoryId = categoryId,
                SortBy = sortBy,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            return View(viewModel);
            
            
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