using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using aspClientApp.Models;

namespace aspClientApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    
    
}
