using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CardPortal.Data; using CardPortal.Models;
namespace CardPortal.Controllers;

public class AccountController : Controller {
    private readonly Db _db; public AccountController(Db db) => _db = db;
    [AllowAnonymous, HttpGet] public IActionResult Login() => User.Identity.IsAuthenticated ? RedirectToAction("Index", "CardHolders") : View(new LoginVm());
    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm) {
        if (!ModelState.IsValid) return View(vm);
        var name = _db.ValidateUser(vm.UserName, vm.Password);
        if (name == null) { ModelState.AddModelError("", "User name or password is incorrect."); return View(vm); }
        var id = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, name), new Claim("user", vm.UserName) }, "Cookies");
        await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(id));
        return RedirectToAction("Index", "CardHolders");
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync("Cookies"); return RedirectToAction("Login"); }
}
