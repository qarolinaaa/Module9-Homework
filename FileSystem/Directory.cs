using System;
using System.Collections.Generic;
using System.Linq;

namespace FileSystem
{
    public class Directory : FileSystemComponent
    {
        private List<FileSystemComponent> _children = new List<FileSystemComponent>();

        public Directory(string name) : base(name) { }

        public void Add(FileSystemComponent component)
        {
            if (_children.Any(c => c.Name == component.Name))
            {
                Console.WriteLine($"[Directory {Name}] Компонент '{component.Name}' уже существует.");
                return;
            }
            _children.Add(component);
            Console.WriteLine($"[Directory {Name}] Добавлен '{component.Name}'.");
        }

        public void Remove(string name)
        {
            var item = _children.FirstOrDefault(c => c.Name == name);
            if (item != null)
            {
                _children.Remove(item);
                Console.WriteLine($"[Directory {Name}] Удалён '{name}'.");
            }
            else
            {
                Console.WriteLine($"[Directory {Name}] Компонент '{name}' не найден.");
            }
        }

        public override void Display(string indent = "")
        {
            Console.WriteLine($"{indent}+ Directory: {Name}");
            foreach (var child in _children)
                child.Display(indent + "  ");
        }

        public override int GetSize() => _children.Sum(c => c.GetSize());
    }
}
