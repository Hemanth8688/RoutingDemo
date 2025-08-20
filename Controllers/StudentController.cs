using Microsoft.AspNetCore.Mvc;

namespace routingProject.Controllers;

// [Route("Student")]
[Route("[controller]/[action]")]
public class StudentController : Controller
{
    [Route("")]
    // [Route("/")]
    // [Route("Index")]
    public string Index()
    {
        return "Index() Action Method of HomeController";
    }
    [Route("Details/{id?}")]
    public string Details(int id)
    {
        return "Details() Action Method of HomeController, ID Value = " + id;
    }


    // [Route("")]
    // [Route("Student")]
    // [Route("Student/Index")]
    // public string Index()
    // {
    //     return "Index() Action Method of StudentController";
    // }
    // [Route("Student/Details/{id?}")]
    // public string Details(string id)
    // {
    //     return $"Details({id}) Action Method of StudentController";
    // }












    // Custom Routing 
    // public string Index(string id)
    // {
    //     return $"Index({id}) Action Method of StudentController";
    // }
    // public string Details(string id)
    // {
    //     return $"Details({id}) Action Method of StudentController";
    // }
}