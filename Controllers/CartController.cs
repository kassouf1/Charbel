using FurniApp.Data;
using FurniApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;

namespace FurniApp.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<CartItem> cart;

            if (User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);

                cart = _context.CartItems
                    .Where(c => c.UserAccountId == userId)
                    .Select(c => new CartItem
                    {
                        Id = c.Id,
                        ProductId = c.ProductId,
                        Title = c.Title,
                        Price = c.Price,
                        Quantity = c.Quantity,
                        UserAccountId = c.UserAccountId,
                        ProductImage = _context.Products.Where(p => p.Id == c.ProductId).Select(p => p.Image).FirstOrDefault()
                    })
                    .ToList();
            }
            else
            {
                var sessionCart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

                foreach (var item in sessionCart)
                {
                    item.ProductImage = _context.Products.Where(p => p.Id == item.ProductId).Select(p => p.Image).FirstOrDefault();
                }

                cart = sessionCart;
            }

            return View(cart);
        }

        [HttpPost]
        public IActionResult Add(int ProductId, string Title, decimal Price)
        {
            if (User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
                var existing = _context.CartItems.FirstOrDefault(x => x.ProductId == ProductId && x.UserAccountId == userId);

                if (existing != null)
                    existing.Quantity += 1;
                else
                    _context.CartItems.Add(new CartItem
                    {
                        ProductId = ProductId,
                        Title = Title,
                        Price = Price,
                        Quantity = 1,
                        UserAccountId = userId
                    });

                _context.SaveChanges();
            }
            else
            {
                var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
                var existing = cart.FirstOrDefault(x => x.ProductId == ProductId);

                if (existing != null)
                    existing.Quantity += 1;
                else
                    cart.Add(new CartItem { ProductId = ProductId, Title = Title, Price = Price, Quantity = 1 });

                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public IActionResult Remove(int ProductId)
        {
            if (User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
                var item = _context.CartItems.FirstOrDefault(x => x.ProductId == ProductId && x.UserAccountId == userId);
                if (item != null)
                {
                    _context.CartItems.Remove(item);
                    _context.SaveChanges();
                }
            }
            else
            {
                var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
                cart.RemoveAll(x => x.ProductId == ProductId);
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return RedirectToAction("Index");
        }

        // -------------------- UPDATE QUANTITY (single + / - click) --------------------
        [HttpPost]
        public IActionResult UpdateQuantity(int ProductId, string action)
        {
            if (User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
                var item = _context.CartItems.FirstOrDefault(x => x.ProductId == ProductId && x.UserAccountId == userId);
                if (item != null)
                {
                    if (action == "increase") item.Quantity++;
                    else if (action == "decrease" && item.Quantity > 1) item.Quantity--;
                    _context.SaveChanges();
                }
            }
            else
            {
                var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
                var item = cart.FirstOrDefault(x => x.ProductId == ProductId);
                if (item != null)
                {
                    if (action == "increase") item.Quantity++;
                    else if (action == "decrease" && item.Quantity > 1) item.Quantity--;
                    HttpContext.Session.SetObjectAsJson("Cart", cart);
                }
            }

            return RedirectToAction("Index");
        }

        // -------------------- UPDATE CART (called when clicking Update Cart button) --------------------
        [HttpPost]
        public IActionResult UpdateCart([FromBody] List<CartItem> updatedItems)
        {
            if (updatedItems == null || !updatedItems.Any())
                return BadRequest();

            if (User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
                var userCart = _context.CartItems.Where(c => c.UserAccountId == userId).ToList();

                foreach (var updated in updatedItems)
                {
                    var item = userCart.FirstOrDefault(c => c.ProductId == updated.ProductId);
                    if (item != null)
                    {
                        item.Quantity = updated.Quantity;
                        // If your prices change with quantity, adjust here
                    }
                }

                _context.SaveChanges();
            }
            else
            {
                var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

                foreach (var updated in updatedItems)
                {
                    var item = cart.FirstOrDefault(c => c.ProductId == updated.ProductId);
                    if (item != null)
                    {
                        item.Quantity = updated.Quantity;
                    }
                }

                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return Ok();
        }

        public IActionResult ThankYou()
        {
            return View();
        }
    }

    // -------------------- SESSION EXTENSIONS --------------------
    public static class SessionExtensions
    {
        public static void SetObjectAsJson(this ISession session, string key, object value) =>
            session.SetString(key, System.Text.Json.JsonSerializer.Serialize(value));

        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : System.Text.Json.JsonSerializer.Deserialize<T>(value);
        }
    }
}
