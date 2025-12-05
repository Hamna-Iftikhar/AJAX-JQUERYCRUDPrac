using AJAX_JQUERYCRUDPrac.Models;

namespace AJAX_JQUERYCRUDPrac.Data
{
    public class InMemoryStore
    {
        private static readonly List<TodoItem> _items = new()
        {
            new TodoItem { Id = 1, Name = "Sample item", Age = 20 , Designation = "Sample", Done = false }
        };

        private static int _nextId = 2;

        public static List<TodoItem> Items => _items;

        public static int GetNextId() => _nextId++;
    }
}

