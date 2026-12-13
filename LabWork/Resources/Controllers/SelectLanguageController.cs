using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace LabWork.Resources.Controllers;

[AllowAnonymous]
public class SelectLanguageController : Controller
{
    private readonly IOptions<RequestLocalizationOptions> _locOptions;

    public SelectLanguageController(IOptions<RequestLocalizationOptions> locOptions)
    {
        _locOptions = locOptions;
    }

    public IActionResult Index(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        var cultureItems = _locOptions.Value.SupportedUICultures?.ToList() ?? [];
        return View(cultureItems);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetLanguage(string cultureName, string? returnUrl = null)
    {
        if (!string.IsNullOrWhiteSpace(cultureName))
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(cultureName)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}