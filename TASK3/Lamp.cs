using System;

namespace TASK3;

public class Lamp : IDevice
{
    public void TurnOff()
    {
        System.Console.WriteLine("Lamp is not brightning.");
    }

    public void TurnOn()
    {
        System.Console.WriteLine("Lamp is brightning.");
    }

    public void Choise(int choise)
    {
        switch (choise)
        {
            case 1:
                System.Console.WriteLine("Standart light mode is on.");
                break;
            case 2:
                System.Console.WriteLine("ReadMode is turn on .");
                break;
            case 3:
                System.Console.WriteLine("RGB mode is on.");
                break;
            default:
                System.Console.WriteLine("Lamp is on.");
                break;
        }
    }

}
