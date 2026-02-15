using Microsoft.AspNetCore.Mvc;

namespace ProductosComputo.Server.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Productos");
    public IActionResult Error() => View();
}
