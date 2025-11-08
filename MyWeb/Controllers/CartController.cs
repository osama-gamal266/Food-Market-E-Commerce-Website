using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModelClasses;
using System.Text.Json;

namespace MyWeb.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            var cart = GetCartFromSession() ?? new Cart();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId, string productName, decimal price, string imageUrl)
        {
            var cart = GetCartFromSession() ?? new Cart();

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = productName,
                    Price = price,
                    Quantity = 1,
                    ImageUrl = imageUrl
                });
            }

            SaveCartToSession(cart);
            return RedirectToAction("Index");
        }

        private Cart? GetCartFromSession()
        {
            var cartData = HttpContext.Session.GetString("Cart");
            return cartData != null ? JsonSerializer.Deserialize<Cart>(cartData) : null;
        }

        private void SaveCartToSession(Cart cart)
        {
            var cartData = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("Cart", cartData);
        }
    }
}
