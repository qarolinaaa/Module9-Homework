using System;

namespace HomeTheater
{
    public class AudioSystem
    {
        public bool IsOn { get; private set; }
        public int Volume { get; private set; } = 50;
        public string InputSource { get; private set; } = "AUX";

        public void PowerOn()
        {
            if (!IsOn)
            {
                IsOn = true;
                Console.WriteLine("Audio: Включена.");
            }
            else Console.WriteLine("Audio: Уже включена.");
        }

        public void PowerOff()
        {
            if (IsOn)
            {
                IsOn = false;
                Console.WriteLine("Audio: Выключена.");
            }
            else Console.WriteLine("Audio: Уже выключена.");
        }

        public void SetVolume(int vol)
        {
            if (IsOn)
            {
                Volume = Math.Clamp(vol, 0, 100);
                Console.WriteLine($"Audio: Громкость установлена на {Volume}.");
            }
            else Console.WriteLine("Audio: Нельзя регулировать громкость — система выключена.");
        }

        public void SetInput(string source)
        {
            if (IsOn)
            {
                InputSource = source;
                Console.WriteLine($"Audio: Вход установлен на {source}.");
            }
            else Console.WriteLine("Audio: Нельзя сменить вход — система выключена.");
        }
    }
}
