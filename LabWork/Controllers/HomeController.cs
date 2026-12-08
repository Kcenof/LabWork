using BiblioCitation.Data.Repositories;
using LabWork.Configuration;
using LabWork.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LabWork.Controllers;

public class HomeController : Controller
{
    private readonly IBiblioRepository _biblioRepository;
    private readonly AppConfigOptions _appConfig;

    public HomeController(IBiblioRepository biblioRepository, AppConfigOptions appConfig)
    {
        _biblioRepository = biblioRepository;
        _appConfig = appConfig;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["AppConfig"] = _appConfig;
        var publications = await _biblioRepository.GetAllAsync();
        return View(publications);
    }

    public IActionResult Privacy()
    {
        ViewData["AppConfig"] = _appConfig;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}