using System;

namespace HomeTheater
{
    public class HomeTheaterFacade
    {
        private TV tv;
        private AudioSystem audio;
        private DVDPlayer dvd;
        private GameConsole console;

        public HomeTheaterFacade(TV tv, AudioSystem audio, DVDPlayer dvd, GameConsole console)
        {
            this.tv = tv;
            this.audio = audio;
            this.dvd = dvd;
            this.console = console;
        }

        public void WatchMovie(int channel, int volume)
        {
            Console.WriteLine("\n[Сценарий] Начать просмотр фильма");
            tv.PowerOn();
            tv.SetChannel(channel);
            audio.PowerOn();
            audio.SetInput("DVD");
            audio.SetVolume(volume);
            dvd.PowerOn();
            dvd.Play();
        }

        public void EndMovie()
        {
            Console.WriteLine("\n[Сценарий] Завершить просмотр фильма");
            dvd.Stop();
            dvd.PowerOff();
            audio.PowerOff();
            tv.PowerOff();
        }

        public void ListenMusic(int volume)
        {
            Console.WriteLine("\n[Сценарий] Прослушивание музыки");
            tv.PowerOn();
            audio.PowerOn();
            audio.SetInput("TV");
            audio.SetVolume(volume);
        }

        public void StartGame(string gameName, int volume)
        {
            Console.WriteLine("\n[Сценарий] Запуск игры");
            dvd.PowerOff();
            tv.PowerOn();
            audio.PowerOn();
            audio.SetInput("Console");
            audio.SetVolume(volume);
            console.PowerOn();
            console.StartGame(gameName);
        }

        public void SetVolume(int volume)
        {
            audio.SetVolume(volume);
        }

        public void ShutdownAll()
        {
            Console.WriteLine("\n[Фасад] Выключение всех устройств");
            console.PowerOff();
            dvd.PowerOff();
            audio.PowerOff();
            tv.PowerOff();
        }
    }
}
