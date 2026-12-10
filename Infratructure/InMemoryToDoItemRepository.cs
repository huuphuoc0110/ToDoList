using Entities;
using UseCases;

namespace Infratructure
{
    public class InMemoryToDoItemRepository : IToDoItemRepository
    {
        private readonly List<ToDoItem> _items;
        public InMemoryToDoItemRepository()
        {
            _items = [];
        }
        public void Add(ToDoItem item)
        {
            _items.Add(item);
        }

        public void Delete(int id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public ToDoItem? GetById(int id)
        {
            return _items.FirstOrDefault(i => i.Id == id);  
        }


        public IEnumerable<ToDoItem> GetItems()
        {
            return _items;
        }

        public void Update(ToDoItem item)
        {
            var existingItem = _items.FirstOrDefault(i => i.Id == item.Id);
            if (existingItem != null)
            {
                existingItem.Title = item.Title;
                existingItem.Details = item.Details;
                existingItem.IsCompleted = item.IsCompleted;
            }
        }
    }
}
