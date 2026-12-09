using UseCases;
using Infratructure;
using Entities;

namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            // Arrange
            var mockRepository = new InMemoryToDoItemRepository();
            var toDoListManager = new ToDoListManager(mockRepository);

            var todoItem = new ToDoItem { Id = 1, Text = "Test Item", IsCompleted = false };
            
            // Act
            toDoListManager.AddToDoItem(todoItem);
            toDoListManager.MarkComplete(1);

            Assert.True(toDoListManager.GetToDoItems().First().IsCompleted);
        }
    }
}