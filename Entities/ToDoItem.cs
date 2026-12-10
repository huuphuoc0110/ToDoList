using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class ToDoItem
    {
        //[Key]
        public int Id { get; set; }
        //[Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;
        //[DataType(DataType.MultilineText)]
        public string Details { get; set; } = string.Empty;
        //[Display(Name = "Completed")]
        public bool IsCompleted { get; set; }
    }
}
