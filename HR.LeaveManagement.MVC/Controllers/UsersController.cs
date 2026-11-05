using HR.LeaveManagement.MVC.Contracts;
using HR.LeaveManagement.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.MVC.Controllers;

public class UsersController(IAuthenticationService authenticationService) : Controller
{
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) => View(new LoginVM { ReturnUrl = returnUrl ?? Url.Content("~/") });

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (await authenticationService.Authenticate(model.Email, model.Password))
            return LocalRedirect(model.ReturnUrl ?? Url.Content("~/"));

        ModelState.AddModelError(string.Empty, "The email or password is incorrect.");
        return View(model);
    }

    [AllowAnonymous]
    public IActionResult Register() => View(new RegisterVM());

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (await authenticationService.Register(model))
            return RedirectToAction(nameof(Login));

        ModelState.AddModelError(string.Empty, "Registration could not be completed.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await authenticationService.Logout();
        return RedirectToAction("Index", "Home");
    }
}