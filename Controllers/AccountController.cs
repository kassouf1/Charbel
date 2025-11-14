using FurniApp.Data;
using FurniApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FurniApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                TempData["Error"] = "You must log in before proceeding.";
                return RedirectToAction("Login", new { returnUrl = "/Checkout/Index" });
            }

            return View();
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string returnUrl = null)
        {
            var user = _context.UserAccounts.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                var sessionCart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
                if (sessionCart != null && sessionCart.Any())
                {
                    foreach (var item in sessionCart)
                    {
                        var existing = _context.CartItems.FirstOrDefault(
                            x => x.ProductId == item.ProductId && x.UserAccountId == user.Id);

                        if (existing != null)
                        {
                            existing.Quantity += item.Quantity;
                        }
                        else
                        {
                            _context.CartItems.Add(new CartItem
                            {
                                ProductId = item.ProductId,
                                Title = item.Title,
                                Price = item.Price,
                                Quantity = item.Quantity,
                                UserAccountId = user.Id
                            });
                        }
                    }

                    HttpContext.Session.Remove("Cart");
                    _context.SaveChanges();
                }

                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim("UserId", user.Id.ToString())
        };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties { IsPersistent = true };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties
                );

                TempData["Success"] = "Login successful!";

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            TempData["Error"] = "Invalid credentials. Try again.";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string username, string email, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "All fields are required!";
                return View();
            }

            if (_context.UserAccounts.Any(u => u.Email == email))
            {
                TempData["Error"] = "Email already registered!";
                return View();
            }

            var user = new UserAccount
            {
                Username = username,
                Email = email,
                Password = password
            };

            _context.UserAccounts.Add(user);
            _context.SaveChanges();

            TempData["Success"] = "Account created successfully!";
            return RedirectToAction("Login");
        }
    }
}
