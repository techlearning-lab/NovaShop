using Microsoft.AspNetCore.Mvc;
using NovaShop.Models;
using NovaShop.Services;

namespace NovaShop.Controllers
{
    public class CartController : Controller
    {
        private readonly CartService _cartService;
        private readonly ProductService _productService;

        public CartController(
            CartService cartService,
            ProductService productService)
        {
            _cartService = cartService;
            _productService = productService;
        }

        public IActionResult Index()
        {
            return View(_cartService.GetCart());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId)
        {
            var product = await _productService.GetProductByIdAsync(productId);

            if (product == null)
            {
                return NotFound();
            }

            var cartItem = new CartItem 
            { 
                ProductId = productId,
                Name = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl
            };

            _cartService.AddToCart(cartItem);
            TempData["SuccessMessage"] = "Product added to your cart!";
            return RedirectToAction("Details","Shop", new {id = productId});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Increase(int productId)
        {
            _cartService.IncreaseQuantity(productId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Decrease(int productId)
        {
            _cartService.DecreaseQuantity(productId);
            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            _cartService.RemoveFromCart(productId);
            return RedirectToAction(nameof(Index));
        }

    }
}
