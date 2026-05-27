using Charitix.Models;
using Charitix.Models.View_Modal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Charitix.Controllers
{
    public class CharitixController : Controller
    {
        private readonly SignInManager<Users> _signInManager;
        private readonly UserManager<Users> _userManager;
        public CharitixController(SignInManager<Users> signInManager, UserManager<Users> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login_VM model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    TempData["success"] = "Login successful!";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["error"] = "Email or password is incorrect.";
                    return View(model);
                }
            }
            TempData["error"] = "Please fill all required fields.";
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Register_VM model)
        {
            if (ModelState.IsValid)
            {
                Users user = new Users()
                {
                    FullName = model.Name,
                    Email = model.Email,
                    UserName = model.Email,
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    TempData["success"] = "Registration successful! Please login.";
                    return RedirectToAction("Login", "Charitix");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    TempData["error"] = "Registration failed!";
                    return View(model);
                }
            }
            TempData["error"] = "Please fill all required fields correctly.";
            return View(model);
        }

        public IActionResult VerifyEmail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> VerifyEmail(Verify_Email_VM model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    TempData["error"] = "Something is wrong!";
                    return View(model);
                }
                else
                {
                    TempData["info"] = "Email verified. You can change your password now.";
                    return RedirectToAction("ChangePassword", "Charitix", new { username = user.UserName });
                }
            }
            TempData["error"] = "Please enter a valid email.";
            return View(model);
        }

        public IActionResult ChangePassword(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                TempData["error"] = "Invalid request!";
                return RedirectToAction("VerifyEmail", "Charitix");
            }
            return View(new ChangePasswordVM { Email = username });
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordVM model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(model.Email);
                if (user != null)
                {
                    var result = await _userManager.RemovePasswordAsync(user);
                    if (result.Succeeded)
                    {
                        result = await _userManager.AddPasswordAsync(user, model.NewPassword);
                        TempData["success"] = "Password changed successfully! Please login.";
                        return RedirectToAction("Login", "Charitix");
                    }
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError("", error.Description);
                        }
                        TempData["error"] = "Failed to change password!";
                        return View(model);
                    }
                }
                else
                {
                    TempData["error"] = "User not found!";
                    return View(model);
                }
            }
            TempData["error"] = "Please fill all fields correctly.";
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["success"] = "Logged out successfully!";
            return RedirectToAction("Index", "Home");
        }
    }
}
