using Microsoft.AspNetCore.Mvc;

namespace routingProject.Controllers;

public class HomeController : Controller
{
    
    public ViewResult Index()
    {
        return View();
    }
    public ViewResult Details(int id)
    {
        return View();
    }
}
