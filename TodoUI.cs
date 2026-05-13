using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp
{
    public class TodoUI
    {
     private readonly TodoService _service = new();
     public void ShowTodos()
        {
            var todos = _service.GetTodos();
            Console.WriteLine("Danh sach cong viec:");
            foreach (var item in todos)
            {
                Console.WriteLine($"- {item.ToString()}");
            }
            if(todos.Count == 0)
            {
                Console.WriteLine("Khong co cong viec nao.");
            }
        }
        public void Showmenu()
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Them cong viec");
            Console.WriteLine("2. Danh dau hoan thanh");
            Console.WriteLine("3. Xoa cong viec");
            Console.WriteLine("4. Sua cong viec");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon chuc nang: ");
            var choice = Console.ReadLine();
        }
        public void AddTodo()
        {
            Console.Write("Nhap tieu de cong viec: ");
            string input = Console.ReadLine();
            _service.AddTodo(input);
        }
        public void DeleteTodo()
        {
            Console.Write("Nhap id cong viec can xoa: ");
            int id = int.Parse(Console.ReadLine());
            _service.RemoveTodo(id);
        }
        public void ToggleTodo()
        {
            Console.Write("Nhap id cong viec muon danh dau: "   );
            int id = int.Parse(Console.ReadLine());
            _service.ToggleComplete(id);    
        }
        public void EditTodo()
        {
            Console.Write("Nhap id cong viec can sua: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Nhap tieu de moi: ");
            string title = Console.ReadLine();
            _service.UpdateTodo(id, title);
        }
        public void Run()
        {
            while (true)
            {
                ShowTodos();
                Showmenu();
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddTodo();
                        break;
                    case "2":
                        ToggleTodo();
                        break;
                    case "3":
                        DeleteTodo();
                        break;
                    case "4":
                        EditTodo();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lua chon khong hop le. Vui long thu lai.");
                        break;
                }
                Console.WriteLine("Nhan Enter de tiep tuc...");
                Console.ReadLine();
            }
                
    }
    }
}