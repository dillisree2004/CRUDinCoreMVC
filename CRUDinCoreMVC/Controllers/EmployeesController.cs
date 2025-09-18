using Microsoft.AspNetCore.Mvc;

namespace CRUDinCoreMVC.Controllers
{
    public class EmployeesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
