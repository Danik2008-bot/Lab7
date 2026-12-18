using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebLabsV06.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index() => Content("Вагоны поезда");
        [Authorize]
        public IActionResult UserProducts() => Content("Мои билеты");
    }

    public class CartController : Controller
    {
        [Authorize]
        public IActionResult Index() => Content("Корзина");
    }
}
