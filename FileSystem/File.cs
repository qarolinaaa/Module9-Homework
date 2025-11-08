using System;

namespace FileSystem
{
    public class File : FileSystemComponent
    {
        public int Size { get; private set; }

        public File(string name, int size) : base(name)
        {
            Size = size;
        }

        public override void Display(string indent = "")
        {
            Console.WriteLine($"{indent}- File: {Name} ({Size} KB)");
        }

        public override int GetSize() => Size;
    }
}
