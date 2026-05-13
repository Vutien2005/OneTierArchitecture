using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp
{
    public class TodoRepository
    {
       private readonly List<Todo> _todos = new();
       private readonly string _path = "todos.txt";
       private  int _nextId = 1;
       public TodoRepository()
        {
            LoadFromFile();
        }
        private void LoadFromFile()
        {
            if(!File.Exists(_path))
            {
                _todos = new List<Todo>();
                return;
            }
            foreach(var line in File.ReadAllLines(_path))
            {
                try
                {
                    var item = Todo.FromFileString(line);
                    _todos.Add(item);
                    if (item.Id >= _nextId)
                        _nextId = item.Id + 1;
                }
                catch (FormatException)
                {
                    Console.WriteLine($"Skipping invalid line in file: {line}");
                }
            }
        }
        private void SaveToFile()
        {
            File.WriteAllLines(_path, _todos.Select(x => x.ToFileString()));
        }
        public List<Todo> GetAll() => _todos;
        public void AddTodo(String title)
        {
            var item = new Todo()
            {
                Id = _nextId++,
                Title = title,
                IsComplete = false
            };
            _todos.Add(item);
            SaveToFile();
            return item;
    }
    public bool RemoveTodo(int id)
        {
            var item = _todos.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                _todos.Remove(item);
                SaveToFile();
                return true;
            }
            return false;
        }
    public bool ToggleComplete(int id)
        {
            var item = _todos.FirstOrDefault(x => x.Id == id);
             if (item != null)
            {
                item.IsComplete = !item.IsComplete;
                SaveToFile();
                return true;
            }
            return false;
        }
    public bool UpdateTodo( int id , string title)
        {
            var item = _todos.FirstOrDefault(x => x.Id == id);
             if (item != null)
            {
                item.Title = title;
                SaveToFile();
                return true;
            }
            return false;
        }

    }
}