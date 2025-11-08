using System;

namespace HomeTheater
{
    public class DVDPlayer
    {
        public bool IsOn { get; private set; }
        public bool IsPlaying { get; private set; }

        public void PowerOn()
        {
            if (!IsOn)
            {
                IsOn = true;
                Console.WriteLine("DVD: Включен.");
            }
        }

        public void PowerOff()
        {
            if (IsOn)
            {
                Stop();
                IsOn = false;
                Console.WriteLine("DVD: Выключен.");
            }
        }

        public void Play()
        {
            if (IsOn)
            {
                IsPlaying = true;
                Console.WriteLine("DVD: Воспроизведение.");
            }
            else Console.WriteLine("DVD: Включите плеер перед воспроизведением.");
        }

        public void Pause()
        {
            if (IsOn && IsPlaying)
            {
                IsPlaying = false;
                Console.WriteLine("DVD: Пауза.");
            }
        }

        public void Stop()
        {
            if (IsOn && IsPlaying)
            {
                IsPlaying = false;
                Console.WriteLine("DVD: Остановлено.");
            }
        }
    }
}
