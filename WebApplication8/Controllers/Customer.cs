using Microsoft.AspNetCore.Mvc;

namespace WebApplication8.Controllers
{
    public class CustomerController : Controller
    {
        [Route("customer/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("customer/about")]
        public IActionResult About()
        {
            return View();
        }
    }
}
