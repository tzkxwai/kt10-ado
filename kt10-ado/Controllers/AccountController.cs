using kt10_ado.Models;
using kt10_ado.Services;
using Microsoft.AspNetCore.Mvc;

namespace kt10_ado.Controllers;

public class AccountController(IUserStore userStore) : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var (ok, _, error) = userStore.TryAdd(model.Username.Trim(), model.Email.Trim(), model.Password);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(model);
        }

        ModelState.Clear();
        return View(new RegisterViewModel { RegistrationSucceeded = true });
    }
}
