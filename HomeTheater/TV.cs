using System;

namespace HomeTheater
{
    public class TV
    {
        public bool IsOn { get; private set; }
        public int Channel { get; private set; }

        public void PowerOn()
        {
            if (!IsOn)
            {
                IsOn = true;
                Console.WriteLine("TV: Включён.");
            }
            else Console.WriteLine("TV: Уже включён.");
        }

        public void PowerOff()
        {
            if (IsOn)
            {
                IsOn = false;
                Console.WriteLine("TV: Выключен.");
            }
            else Console.WriteLine("TV: Уже выключен.");
        }

        public void SetChannel(int channel)
        {
            if (IsOn)
            {
                Channel = channel;
                Console.WriteLine($"TV: Канал установлен на {channel}.");
            }
            else Console.WriteLine("TV: Нельзя сменить канал — телевизор выключен.");
        }
    }
}
