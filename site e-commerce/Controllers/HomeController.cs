using Microsoft.AspNetCore.Mvc;

namespace site_e_commerce.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Products");
}
