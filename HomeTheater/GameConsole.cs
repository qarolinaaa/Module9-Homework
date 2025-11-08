using System;

namespace HomeTheater
{
    public class GameConsole
    {
        public bool IsOn { get; private set; }
        public string CurrentGame { get; private set; }

        public void PowerOn()
        {
            if (!IsOn)
            {
                IsOn = true;
                Console.WriteLine("Console: Включена.");
            }
        }

        public void PowerOff()
        {
            if (IsOn)
            {
                IsOn = false;
                CurrentGame = null;
                Console.WriteLine("Console: Выключена.");
            }
        }

        public void StartGame(string gameName)
        {
            if (IsOn)
            {
                CurrentGame = gameName;
                Console.WriteLine($"Console: Запущена игра '{gameName}'.");
            }
            else Console.WriteLine("Console: Включите консоль перед запуском игры.");
        }
    }
}
