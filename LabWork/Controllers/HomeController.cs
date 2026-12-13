using System.Diagnostics;
using BiblioCitation.Data.Models;
using BiblioCitation.Data.Repositories;
using LabWork.Configuration;
using LabWork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using LabWork.ViewModels;

namespace LabWork.Controllers;

public class HomeController : Controller
{
    private readonly IBiblioRepository _biblioRepository;
    private readonly AppConfigOptions _appConfig;
    private readonly IAuthorizationService _authorizationService;
    private readonly IStringLocalizer<HomeController> _localizer;

    public HomeController(
        IBiblioRepository biblioRepository,
        AppConfigOptions appConfig,
        IAuthorizationService authorizationService,
        IStringLocalizer<HomeController> localizer)
    {
        _biblioRepository = biblioRepository;
        _appConfig = appConfig;
        _authorizationService = authorizationService;
        _localizer = localizer;
    }


    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        ViewData["AppConfig"] = _appConfig;
        ViewData["LocalizedWelcome"] = _localizer["WelcomeMessage"].Value;
        var publications = await _biblioRepository.GetAllAsync();
        return View(publications);
    }

    public IActionResult Privacy()
    {
        ViewData["AppConfig"] = _appConfig;
        return View();
    }

    // Задание 2: Архив материалов (требуется claim IsVerifiedClient)
    [Authorize(Policy = "VerifiedClientOnly")]
    public IActionResult Archive()
    {
        ViewData["AppConfig"] = _appConfig;
        return View();
    }

    // Задание 4: Преміум (требуется claim WorkingHours >= 100)
    [Authorize(Policy = "MinimumWorkingHours100")]
    public IActionResult Premium()
    {
        ViewData["AppConfig"] = _appConfig;
        return View();
    }

    // Задание 5: Форум (требуется хотя бы один claim: IsMentor, IsVerifiedUser, HasForumAccess)
    [Authorize(Policy = "ForumAccessPolicy")]
    public IActionResult Forum()
    {
        ViewData["AppConfig"] = _appConfig;
        return View();
    }

    // Задание 3: Ресурсная авторизация для редактирования публикации автором
    [HttpGet]
    public async Task<IActionResult> EditPublication(int id)
    {
        var publication = await _biblioRepository.GetByIdAsync(id);
        if (publication == null)
        {
            return NotFound();
        }

        var authResult = await _authorizationService.AuthorizeAsync(User, publication, "CanEditPublication");
        if (!authResult.Succeeded)
        {
            return Forbid();
        }

        ViewData["AppConfig"] = _appConfig;
        return View(publication);
    }
    [HttpGet]
    public IActionResult CreatePublication()
    {
        ViewData["AppConfig"] = _appConfig;
        return View(new PublicationCreateViewModel { Year = DateTime.UtcNow.Year, PagesCount = 100 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePublication(PublicationCreateViewModel model)
    {
        ViewData["AppConfig"] = _appConfig;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var publication = new Publication
        {
            Title = model.Title.Trim(),
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
        };

        await _biblioRepository.AddAsync(publication);
        await _biblioRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPublication(Publication model)
    {
        var publication = await _biblioRepository.GetByIdAsync(model.Id);
        if (publication == null)
        {
            return NotFound();
        }

        var authResult = await _authorizationService.AuthorizeAsync(User, publication, "CanEditPublication");
        if (!authResult.Succeeded)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            ViewData["AppConfig"] = _appConfig;
            return View(model);
        }

        publication.Title = model.Title;
        _biblioRepository.Update(publication);
        await _biblioRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}