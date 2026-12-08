using BiblioCitation.Data.Repositories;
using LabWork.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LabWork.Controllers;

public class HomeController : Controller
{
    private readonly IBiblioRepository _biblioRepository;

    public HomeController(IBiblioRepository biblioRepository)
    {
        _biblioRepository = biblioRepository;
    }

    public async Task<IActionResult> Index()
    {
        var publications = await _biblioRepository.GetAllAsync();
        return View(publications);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}