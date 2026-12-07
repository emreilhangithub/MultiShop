using Microsoft.AspNetCore.Mvc;

namespace MultiShop.Basket.Controllers
{
    public class BasketsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
