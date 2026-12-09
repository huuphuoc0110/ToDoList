using Entities;

namespace ToDoList.Models
{
    public class ToDoListModel
    {
        public required IEnumerable<ToDoItem>? ToDoItems { get; init; }
    }
}
