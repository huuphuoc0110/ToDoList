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
            var model = _listManager.GetToDoItems(); 
            return View(new ToDoListModel { Items = model });
        }

        // 2. Xử lý Form Thêm công việc mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(ToDoListModel model)
        {
            // Kiểm tra validation từ Data Annotations ([Required] trên Title)
            if (!ModelState.IsValid)
            {
                model.Items = _listManager.GetToDoItems();
                return View("Index", model);
            }

            _listManager.AddToDoItem(model.NewItem);

            // Chuyển hướng về GET Index (mẫu PRG - Post/Redirect/Get) để tránh gửi trùng dữ liệu khi nhấn F5
            return RedirectToAction(nameof(Index));
        }

        // 3. Xử lý nút Đánh dấu hoàn thành
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Complete(int id)
        {
            _listManager.MarkComplete(id);
            return RedirectToAction(nameof(Index));
        }

        // 4. Xử lý nút Xóa công việc
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _listManager.DeleteToDoItem(id);
            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
