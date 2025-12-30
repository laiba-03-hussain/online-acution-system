using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineAuctionSystem.Models;
using OnlineAuctionSystem.Models.ViewModels;

namespace OnlineAuctionSystem.Controllers
{
    /// <summary>
    /// AccountController handles user authentication
    /// Registration, Login, and Logout functionality
    /// </summary>
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;

        // Constructor - dependency injection
        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        // GET: /Account/Register
        // Display registration form
        [HttpGet]
        public IActionResult Register()
        {
            // If user is already logged in, redirect to home
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: /Account/Register
        // Process registration form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Check if the form data is valid
            if (ModelState.IsValid)
            {
                // Create new user object
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    Name = model.Name
                };

                // Try to create the user
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Add user to "User" role (not Admin)
                    await _userManager.AddToRoleAsync(user, "User");

                    // Automatically log in the user
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    _logger.LogInformation($"New user registered: {user.Email}");

                    // Redirect to home page
                    return RedirectToAction("Index", "Home");
                }

                // If there were errors, add them to ModelState
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        // GET: /Account/Login
        // Display login form
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // If user is already logged in, redirect to home
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Account/Login
        // Process login form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                // Check if user is blocked
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && user.IsBlocked)
                {
                    ModelState.AddModelError(string.Empty, "Your account has been blocked. Please contact administrator.");
                    return View(model);
                }

                // Try to sign in the user
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"User logged in: {model.Email}");

                    // Redirect to returnUrl or home page
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }

                // Login failed
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        // POST: /Account/Logout
        // Log out the current user
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize] // Only logged-in users can log out
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out");
            return RedirectToAction("Login", "Account");
        }

        // GET: /Account/AccessDenied
        // Shown when user tries to access a page they don't have permission for
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
