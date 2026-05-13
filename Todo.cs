using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp
{
    public class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsComplete { get; set; }
        public override string ToString()
        {
            return $"[{(IsComplete ? "X" : " ")}] {Title} (Id: {Id})";
        }
        public string ToFileString()
        {
            return $"{Id};{Title};{IsComplete}";
        }
        public static Todo FromFileString(string fileString)
        {
            var parts = fileString.Split(';');
            if (parts.Length != 3)
                throw new FormatException("Invalid file string format.");

            return new Todo
            {
                Id = int.Parse(parts[0]),
                Title = parts[1],
                IsComplete = bool.Parse(parts[2])
            };
        }
    }
}