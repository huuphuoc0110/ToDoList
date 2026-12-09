using Entities;

namespace UseCases
{
    public class ToDoListManager
    {
        private readonly IToDoItemRepository repository;

        public ToDoListManager(IToDoItemRepository toDoItemRepository)
        {
            repository = toDoItemRepository;
        }

        public IEnumerable<ToDoItem> GetToDoItems()
        {
            return repository.GetItems();
        }
        public void AddToDoItem(ToDoItem item)
        {
            repository.Add(item);
        }
        public void MarkComplete(int id)
        {
            var item = repository.GetById(id);
            if (item != null)
            {
                item.IsCompleted = true;
                repository.Update(item);
            }

        }
        public void DeleteToDoItem(int id)
        {
            repository.Delete(id);
        }
    }
}
