using NovaShop.Models;
using System.Text.Json;

namespace NovaShop.Services
{
    public class CartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartKey = "ShoppingCart";

        public CartService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session =>
            _httpContextAccessor.HttpContext!.Session;

        public List<CartItem> GetCart()
        {
            var cartJson = Session.GetString(CartKey);

            return string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson)
                    ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            Session.SetString(CartKey, JsonSerializer.Serialize(cart));
        }

        public void AddToCart(CartItem item)
        {
            var cart = GetCart();

            var exsistingItem = cart.FirstOrDefault(
                x => x.ProductId == item.ProductId);

            if (exsistingItem != null)
            {
                exsistingItem.Quantity++;
            }
            else
            {
                item.Quantity = 1;
                cart.Add(item);
            }

            SaveCart(cart);
        }

        public void IncreaseQuantity(int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(
                x => x.ProductId == productId);

            if (item != null)
            {
                item.Quantity++;
                SaveCart(cart);
            }
        }

        public void DecreaseQuantity(int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(
                x => x.ProductId == productId);

            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    cart.Remove(item);
                }

                SaveCart(cart);
            }
        }

        public void RemoveFromCart(int productId)
        {
            var cart = GetCart();

            cart.RemoveAll(x => x.ProductId == productId);

            SaveCart(cart);
        }

        public int GetCartCount()
        {
            return GetCart().Sum(x => x.Quantity);
        }

        public decimal GetCartTotal()
        {
            return GetCart().Sum(x => x.Subtotal);
        }

        public void ClearCart()
        {
            Session.Remove(CartKey);
        }

    }
}
