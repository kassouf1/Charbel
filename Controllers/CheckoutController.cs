using FurniApp.Data;
using FurniApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace FurniApp.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<CartItem> cart;

            if (User.Identity.IsAuthenticated && TryGetUserAccountId(out var userId))
            {
                cart = _context.CartItems
                    .Where(c => c.UserAccountId == userId).Select(c => new CartItem
                    {
                        ProductId = c.ProductId,
                        Title = c.Title,
                        Price = c.Price,
                        Quantity = c.Quantity,
                        ProductImage = _context.Products.Where(p => p.Id == c.ProductId).Select(p => p.Image).FirstOrDefault()
                    })
                    .ToList();
            }
            else
            {
                cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

                foreach (var item in cart)
                {
                    item.ProductImage = _context.Products.Where(p => p.Id == item.ProductId).Select(p => p.Image).FirstOrDefault();
                }
            }

            if (cart == null || !cart.Any())
            {
                ViewBag.CartItems = new List<CartItem>();
                ViewBag.Subtotal = 0;
                ViewBag.Total = 0;
                return View();
            }

            decimal subtotal = cart.Sum(x => x.Price * x.Quantity);
            decimal total = subtotal;

            ViewBag.CartItems = cart;
            ViewBag.Subtotal = subtotal;
            ViewBag.Total = total;

            return View();
        }

        [HttpPost]
        public IActionResult PlaceOrder(Order order)
        {
            List<CartItem> cart;
            int? userId = null;

            if (User.Identity.IsAuthenticated && TryGetUserAccountId(out var parsedUserId))
            {
                userId = parsedUserId;
                var user = _context.UserAccounts.FirstOrDefault(u => u.Id == userId);
                if (user != null)
                {
                    order.Email = user.Email;
                }
                cart = _context.CartItems
                    .Where(c => c.UserAccountId == userId)
                    .Select(c => new CartItem
                    {
                        ProductId = c.ProductId,
                        Title = c.Title,
                        Price = c.Price,
                        Quantity = c.Quantity
                    })
                    .ToList();
            }
            else
            {
                cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            }

            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Your cart is empty!";
                return RedirectToAction("Index");
            }

            order.OrderDate = DateTime.Now;
            order.FullName = $"{order.FirstName} {order.LastName}";
            order.Subtotal = cart.Sum(x => x.Price * x.Quantity);
            order.DiscountAmount = 0;
            order.Total = order.Subtotal;

            if (userId.HasValue)
                order.UserId = userId.Value;

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cart)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Title = item.Title,
                    Price = item.Price,
                    Quantity = item.Quantity
                };
                _context.OrderItems.Add(orderItem);
            }

            _context.SaveChanges();

            if (userId.HasValue)
            {
                var itemsToRemove = _context.CartItems.Where(c => c.UserAccountId == userId);
                _context.CartItems.RemoveRange(itemsToRemove);
                _context.SaveChanges();
            }
            else
            {
                HttpContext.Session.Remove("Cart");
            }

            return RedirectToAction("ThankYou", new { orderId = order.Id });
        }

        private bool TryGetUserAccountId(out int userAccountId)
        {
            userAccountId = 0;
            var userIdClaim = User.FindFirstValue("UserId");
            return int.TryParse(userIdClaim, out userAccountId);
        }

        public IActionResult ThankYou(int orderId)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
                return RedirectToAction("Index", "Home");

            ViewBag.Order = order;
            return View();
        }
    }
}
