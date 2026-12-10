using Entities;

namespace UseCases
{
    public class ToDoListManager
    {
        private readonly IToDoItemRepository _repository;

        //Constructor that takes an IToDoItemRepository as a dependency
        public ToDoListManager(IToDoItemRepository toDoItemRepository)
        {
            _repository = toDoItemRepository;
        }

        //Method to get all ToDo items
        public IEnumerable<ToDoItem> GetToDoItems()
        {
            return _repository.GetItems();
        }

        public void AddToDoItem(ToDoItem item)
        {
            _repository.Add(item);
        }
        public void MarkComplete(int id)
        {
            var item = _repository.GetById(id);
            if (item != null)
            {
                item.IsCompleted = true;
                _repository.Update(item);
            }
        }
        public void DeleteToDoItem(int id)
        {
            _repository.Delete(id);
        }
    }
}
