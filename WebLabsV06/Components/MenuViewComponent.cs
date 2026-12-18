using Microsoft.AspNetCore.Mvc;
using WebLabsV06.Models;

namespace WebLabsV06.Components
{
    public class MenuViewComponent : ViewComponent
    {
        private readonly List<MenuItem> _items = new()
        {
            new MenuItem { Controller = "Home", Action = "Index", Text = "Lab 2" },
            new MenuItem { Controller = "Product", Action = "Index", Text = "Вагоны" },
            new MenuItem { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" }
        };

        public IViewComponentResult Invoke()
        {
            var controller = ViewContext.RouteData.Values["controller"];
            var area = ViewContext.RouteData.Values["area"];
            foreach (var item in _items)
                if ((controller?.Equals(item.Controller) ?? false) || (area?.Equals(item.Area) ?? false))
                    item.Active = "active";
            return View(_items);
        }
    }

    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke() => View();
    }
}
