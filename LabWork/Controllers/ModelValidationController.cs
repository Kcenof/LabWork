using BiblioCitation.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabWork.Controllers;

[AllowAnonymous]
public class ModelValidationController : Controller
{
    private readonly IBiblioRepository _biblioRepository;

    public ModelValidationController(IBiblioRepository biblioRepository)
    {
        _biblioRepository = biblioRepository;
    }

    // Задание 5: Проверка уникальности названия публикации
    [AcceptVerbs("GET", "POST")]
    public async Task<IActionResult> CheckPublicationTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return Json(true);
        }

        var all = await _biblioRepository.GetAllAsync();
        var exists = all.Any(p => string.Equals(p.Title.Trim(), title.Trim(), StringComparison.OrdinalIgnoreCase));
        return Json(!exists);
    }

    // Задание 5: Проверка уникальности email автора (имитация проверки занятых адресов)
    [AcceptVerbs("GET", "POST")]
    public IActionResult CheckAuthorEmail(string authorEmail)
    {
        if (string.IsNullOrWhiteSpace(authorEmail))
        {
            return Json(true);
        }

        var reservedEmails = new[] { "admin@bibliocitation.ua", "test@bibliocitation.ua" };
        var isTaken = reservedEmails.Contains(authorEmail.Trim(), StringComparer.OrdinalIgnoreCase);
        return Json(!isTaken);
    }

    // Задание 6: Зависимая Remote-валидация (PagesCount зависит от Year)
    // Например: для старинных изданий (до 1900 года) количество страниц не может превышать 800
    [AcceptVerbs("GET", "POST")]
    public IActionResult ValidatePagesForYear(int pagesCount, int year)
    {
        if (year > 0 && year < 1900 && pagesCount > 800)
        {
            return Json(false);
        }

        return Json(true);
    }
}