using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ToDoList.Models;
using UseCases;

namespace ToDoList.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ToDoListManager _listManager;

        public HomeController(ToDoListManager listManager,ILogger<HomeController> logger)
        {
            _logger = logger;
            _listManager = listManager;
        }

        public IActionResult Index()
        {
            var toDoList = _listManager.GetToDoItems(); 
            return View(new ToDoListModel { ToDoItems = toDoList });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
