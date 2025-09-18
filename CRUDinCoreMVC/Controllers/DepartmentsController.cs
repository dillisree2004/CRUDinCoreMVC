using Microsoft.AspNetCore.Mvc;

namespace CRUDinCoreMVC.Controllers
{
    public class DepartmentsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
