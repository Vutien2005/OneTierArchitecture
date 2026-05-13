using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp
{
    public class TodoService
    {
      private readonly TodoRepository _repository = new();
        public TodoService() => _repository = new TodoRepository();
            
            public List<Todo> GetAllTodos() => _repository.GetAll();
            public bool AddTodo(string title) => _repository.AddTodo(title);
            public bool RemoveTodo(int id) => _repository.RemoveTodo(id);
            public void ToggleComplete(int id) => _repository.ToggleComplete(id);
            public bool UpdateTodo(int id, string title) => _repository.UpdateTodo(id, title);

    }
}