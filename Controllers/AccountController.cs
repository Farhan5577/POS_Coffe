using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using POSCoffe.DTOs;
using POSCoffe.Models;

namespace POSCoffe.Controllers
{
    public class AccountController(SignInManager<UserModel> _signInManager, UserManager<UserModel> _userManager) : Controller
    {
        // private readonly SignInManager<UserModel> _signInManager;
        // private readonly UserManager<UserModel> _userManager;

        // public AccountController(SignInManager<UserModel> signInManager, UserManager<UserModel> userManager)
        // {
        //     _signInManager = signInManager;
        //     _userManager = userManager;
        // }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated ?? false)
            {
                return RedirectToAction("Index", "Pos");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null || !user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Email atau password salah, atau akun nonaktif.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Email atau password salah.");
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Pos");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DemoLogin(string role = "Cashier")
        {
            var email = role == "Admin" ? "admin@poscoffe.local" : "kasir@poscoffe.local";
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
            {
                TempData["Error"] = "Akun demo belum tersedia. Pastikan database sudah terhubung.";
                return RedirectToAction(nameof(Login));
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Pos");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated ?? false)
            {
                return RedirectToAction("Index", "Pos");
            }

            return View(new RegisterDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new UserModel
            {
                Id = Guid.NewGuid(),
                UserName = model.Email,
                Email = model.Email,
                Fullname = model.Fullname.Trim(),
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Cashier");
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Pos");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
