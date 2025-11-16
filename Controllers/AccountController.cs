using FurniApp.Data;
using FurniApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FurniApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [Authorize]
        public IActionResult Index()
        {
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
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["Error"] = "Email and password are required.";
                return View();
            }

            var identityUser = await _userManager.FindByEmailAsync(email);
            if (identityUser == null)
            {
                TempData["Error"] = "Invalid credentials. Try again.";
                return View();
            }

            var passwordCheck = await _signInManager.CheckPasswordSignInAsync(identityUser, password, lockoutOnFailure: false);
            if (!passwordCheck.Succeeded)
            {
                TempData["Error"] = "Invalid credentials. Try again.";
                return View();
            }

            var userAccount = await _context.UserAccounts.FirstOrDefaultAsync(u => u.IdentityUserId == identityUser.Id);
            if (userAccount == null)
            {
                userAccount = new UserAccount
                {
                    Username = identityUser.UserName ?? email,
                    Email = identityUser.Email ?? email,
                    Password = identityUser.PasswordHash ?? string.Empty,
                    IdentityUserId = identityUser.Id
                };

                _context.UserAccounts.Add(userAccount);
                await _context.SaveChangesAsync();
            }

            var sessionCart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (sessionCart != null && sessionCart.Any())
            {
                foreach (var item in sessionCart)
                {
                    var existing = await _context.CartItems.FirstOrDefaultAsync(
                        x => x.ProductId == item.ProductId && x.UserAccountId == userAccount.Id);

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
                            UserAccountId = userAccount.Id
                        });
                    }
                }

                HttpContext.Session.Remove("Cart");
                await _context.SaveChangesAsync();
            }

            await _signInManager.SignOutAsync();
            await _signInManager.SignInWithClaimsAsync(
                identityUser,
                new AuthenticationProperties { IsPersistent = true },
                new[] { new Claim("UserId", userAccount.Id.ToString()) });

            TempData["Success"] = "Login successful!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string username, string email, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "All fields are required!";
                return View();
            }

            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                TempData["Error"] = "Email already registered!";
                return View();
            }

            var identityUser = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(identityUser, password);
            if (!createResult.Succeeded)
            {
                TempData["Error"] = string.Join(" ", createResult.Errors.Select(e => e.Description));
                return View();
            }

            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }

            await _userManager.AddToRoleAsync(identityUser, "User");

            _context.UserAccounts.Add(new UserAccount
            {
                Username = username,
                Email = email,
                Password = identityUser.PasswordHash ?? string.Empty,
                IdentityUserId = identityUser.Id
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Account created successfully! You can now log in.";
            return RedirectToAction("Login");
        }
    }
}
