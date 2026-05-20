using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceCatalog.Models.ViewModels;
using ServiceCatalog.Services;

namespace ServiceCatalog.Controllers;

[Authorize]
public class ServisController : Controller
{
    private readonly IServisService _servisService;

    public ServisController(IServisService servisService)
    {
        _servisService = servisService;
    }

    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.SearchQuery = q;
        var list = string.IsNullOrWhiteSpace(q)
            ? await _servisService.GetAllAsync()
            : await _servisService.SearchAsync(q);

        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View(new ServisCreateViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServisCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _servisService.CreateAsync(model);
            TempData["Success"] = "Servis başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _servisService.GetEditAsync(id);
        if (model == null)
        {
            TempData["Error"] = "Servis bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ServisEditViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var updated = await _servisService.UpdateAsync(model);
            if (!updated)
            {
                TempData["Error"] = "Servis bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Success"] = "Servis başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var model = await _servisService.GetDetailAsync(id);
        if (model == null)
        {
            TempData["Error"] = "Servis bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _servisService.GetDeleteConfirmAsync(id);
        if (model == null)
        {
            TempData["Error"] = "Servis bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var (success, name) = await _servisService.DeleteAsync(id);
        if (!success)
            TempData["Error"] = "Servis silinemedi.";
        else
            TempData["Info"] = $"\"{name}\" servisi başarıyla silindi.";

        return RedirectToAction(nameof(Index));
    }
}
