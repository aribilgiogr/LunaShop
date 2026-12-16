using LunaShop.Core.Abstracts.IServices;
using LunaShop.Core.Concretes.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunaShop.UI.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService auth;

        public AccountController(IAuthService auth)
        {
            this.auth = auth;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var model = await auth.GetProfileAsync(User);
            return View(model);
        }

        public IActionResult Login() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (ModelState.IsValid)
            {
                var result = await auth.LoginAsync(model);
                if (result.IsSuccess)
                {
                    return Redirect("/");
                }

                foreach (var err in result.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }

            return View(model);
        }

        public IActionResult Register() => View();
        
        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (ModelState.IsValid)
            {
                var result = await auth.RegisterAsync(model);
                if (result.IsSuccess)
                {
                    return RedirectToAction("login");
                }

                foreach (var err in result.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }

            return View(model);
        }

        [Authorize, HttpPost]
        public async Task<IActionResult> Logout()
        {
            await auth.LogoutAsync();
            return RedirectToAction("index", "home");
        }
    }
}
