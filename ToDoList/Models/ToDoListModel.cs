using Entities;

namespace ToDoList.Models
{
    public class ToDoListModel
    {
        public IEnumerable<ToDoItem> Items { get; set; } = new List<ToDoItem>();
        public ToDoItem NewItem { get; set; } = new ToDoItem();
    }
}
