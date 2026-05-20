using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalog.Controllers;

[Authorize]
public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Servis");
}
