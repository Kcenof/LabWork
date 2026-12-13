using System.Security.Claims;
using System.Text;
using BiblioCitation.Data.Models;
using BiblioCitation.Data.Repositories;
using LabWork.Configuration;
using LabWork.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabWork.Controllers;

[AllowAnonymous]
public class PublicationsController : Controller
{
    private readonly IBiblioRepository _biblioRepository;
    private readonly AppConfigOptions _appConfig;

    public PublicationsController(IBiblioRepository biblioRepository, AppConfigOptions appConfig)
    {
        _biblioRepository = biblioRepository;
        _appConfig = appConfig;
    }

    // GET /Publications?search=Lup — параметры примитивных типов
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        ViewData["AppConfig"] = _appConfig;
        ViewData["SearchQuery"] = search;

        var items = await _biblioRepository.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(p => p.Title.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return View(items);
    }

    // GET /Publications/Details/1 или /Publications/Details?id=1 — nullable-параметр int?
    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (!id.HasValue)
        {
            return BadRequest("Не передано ідентифікатор публікації (id).");
        }

        var publication = await _biblioRepository.GetByIdAsync(id.Value);
        if (publication == null)
        {
            return NotFound();
        }

        ViewData["AppConfig"] = _appConfig;
        return View(publication);
    }

    // GET /Publications/Create
    [HttpGet]
    public IActionResult Create()
    {
        ViewData["AppConfig"] = _appConfig;
        return View(new PublicationCreateViewModel { Year = DateTime.UtcNow.Year, PagesCount = 120 });
    }

    // POST /Publications/Create — параметр складного типу
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PublicationCreateViewModel model)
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

    // Приклади різних типів IActionResult для демонстрації в Л.Р. 8
    [HttpGet]
    public async Task<IActionResult> ExportJson()
    {
        var items = await _biblioRepository.GetAllAsync();
        return Json(items.Select(p => new { p.Id, p.Title, p.UserId }));
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv()
    {
        var items = await _biblioRepository.GetAllAsync();
        var sb = new StringBuilder();
        sb.AppendLine("Id,Title,UserId");
        foreach (var item in items)
        {
            sb.AppendLine($"{item.Id},\"{item.Title.Replace("\"", "\"\"")}\",{item.UserId}");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv; charset=utf-8", "publications.csv");
    }

    [HttpGet]
    public IActionResult Info()
    {
        return Content("PublicationsController працює (ContentResult).", "text/plain; charset=utf-8");
    }
    // GET /Publications/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (!id.HasValue)
        {
            return BadRequest("Не передано ідентифікатор публікації.");
        }

        var publication = await _biblioRepository.GetByIdAsync(id.Value);
        if (publication == null)
        {
            return NotFound();
        }

        ViewData["AppConfig"] = _appConfig;
        return View(publication);
    }

    // POST /Publications/Edit/5 — оновлення з перевіркою ModelState та бізнес-правила унікальності
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Publication model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ViewData["AppConfig"] = _appConfig;

        var existing = await _biblioRepository.GetByIdAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(model.Title))
        {
            var all = await _biblioRepository.GetAllAsync();
            var duplicate = all.Any(p =>
                p.Id != id &&
                string.Equals(p.Title.Trim(), model.Title.Trim(), StringComparison.OrdinalIgnoreCase));

            if (duplicate)
            {
                ModelState.AddModelError(nameof(model.Title), "Публікація з такою назвою вже існує.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Внутри POST Edit:
        existing.Title = model.Title.Trim();
        _biblioRepository.Update(existing);
        await _biblioRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET /Publications/Delete/5 — форма підтвердження видалення
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (!id.HasValue)
        {
            return BadRequest();
        }

        var publication = await _biblioRepository.GetByIdAsync(id.Value);
        if (publication == null)
        {
            return NotFound();
        }

        ViewData["AppConfig"] = _appConfig;
        return View(publication);
    }

    // POST /Publications/Delete/5 — видалення запису
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var publication = await _biblioRepository.GetByIdAsync(id);
        if (publication == null)
        {
            return NotFound();
        }

        // Внутри POST DeleteConfirmed:
        _biblioRepository.Delete(publication);
        await _biblioRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}