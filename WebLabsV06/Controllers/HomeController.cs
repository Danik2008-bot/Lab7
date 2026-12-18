using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebLabsV06.Controllers
{
    public class ListDemo
    {
        public int ListItemValue { get; set; }
        public string ListItemText { get; set; }
    }

    public class HomeController : Controller
    {
        private readonly List<ListDemo> _list = new()
        {
            new ListDemo { ListItemValue = 1, ListItemText = "Сидячий" },
            new ListDemo { ListItemValue = 2, ListItemText = "Плацкарт" },
            new ListDemo { ListItemValue = 3, ListItemText = "Купе" }
        };

        public IActionResult Index()
        {
            ViewData["Text"] = "Лабораторная работа №2";
            ViewData["Lst"] = new SelectList(_list, "ListItemValue", "ListItemText");
            return View();
        }
    }
}
