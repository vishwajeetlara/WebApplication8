using Microsoft.AspNetCore.Mvc;
using WebApplication8.Model;
namespace WebApplication8.Controllers
{
    public class HomeController : Controller
    {

        [Route("home/index")]
        public IActionResult Index()
        {
            Customers customer = new Customers()
            {
                Name = "Kumar",
                Email = "kumar@gmail.com",
                Skills = new List<string> { "Angular", "SQL", "MCV" }
            };

            //ViewBag.Customers = customer;
            return View(customer);
        }

        [Route("home/about")]
        public IActionResult About()
        {
            return View();
        }

        [Route("home/contact")]
        public IActionResult Contact() {
            Customers customer = new Customers()
            {
                Name = "som",
                Email = "som@gmail.com",
                Skills = new List<string> { "devops", "cloud", "support" }
            };
            return View("Index", customer);
        
        }
    }
}
