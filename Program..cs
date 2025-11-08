using System;
using HomeTheater;
using FileSystem;

namespace Module09
{
    class Program
    {
        static void Main(string[] args)
        {
            DemoHomeTheater();
            DemoFileSystem();
        }

        static void DemoHomeTheater()
        {
            var tv = new TV();
            var audio = new AudioSystem();
            var dvd = new DVDPlayer();
            var console = new GameConsole();

            var facade = new HomeTheaterFacade(tv, audio, dvd, console);

            facade.WatchMovie(5, 40);
            facade.EndMovie();

            facade.ListenMusic(30);
            facade.SetVolume(20);
            facade.ShutdownAll();

            facade.StartGame("Super C# Bros", 60);
            facade.ShutdownAll();
        }

        static void DemoFileSystem()
        {
            var root = new Directory("Root");
            var docs = new Directory("Docs");
            var pics = new Directory("Pictures");

            root.Add(docs);
            root.Add(pics);

            docs.Add(new File("report.docx", 120));
            docs.Add(new File("notes.txt", 30));

            var archive = new Directory("Archive");
            docs.Add(archive);
            archive.Add(new File("old.txt", 50));

            pics.Add(new File("photo1.jpg", 2000));
            pics.Add(new File("photo2.jpg", 1800));

            Console.WriteLine("\nФайловая система:");
            root.Display();
            Console.WriteLine($"\nОбщий размер Root: {root.GetSize()} KB");

            pics.Remove("photo2.jpg");
            Console.WriteLine("\nПосле удаления photo2.jpg:");
            root.Display();
            Console.WriteLine($"\nОбщий размер Root: {root.GetSize()} KB");
        }
    }
}
