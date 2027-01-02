using Microsoft.AspNetCore.Mvc;
using WebApplication8.Model;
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
            SidBarModel model = new SidBarModel();
            model.About = "About";
            model.Contact = "My Contact";
            model.Home = "Home";
            model.Menu = "Today's Menu";
            model.Orders = "My Orders";
            model.Products = "My Products";
            ViewData["model"]= model;
            return View();
        }

        [Route("Home/Orders")]
        public IActionResult Orders()
        {
            return View();
        }

        [Route("/customer/LoadOrders")]
        public IActionResult LoadOrders()
        {
            List<string> orders = new List<string>() { "Samosa", "green chatni", "Alu samosa", "pepi samosa" };
            return PartialView("_LoadOrders", orders);
        }

    }
}
