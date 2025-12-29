using System;

namespace TASK3;

public class Thermostat : IDevice
{
    public void TurnOff()
    {
        System.Console.WriteLine("Thermostat is on.");
    }

    public void TurnOn()
    {
        System.Console.WriteLine("Thermostat is off.");
    }


    public void Choise(int choise)
    {
        switch (choise)
        {
            case 1:
                System.Console.WriteLine("Cold temperature mode is turn on.");
                break;
            case 2:
                System.Console.WriteLine("Standart temperature mode is turn on .");
                break;
            case 3:
                System.Console.WriteLine("Warm temperature mode is turn on.");
                break;
            default:
                System.Console.WriteLine("Thermostat is on.");
                break;
        }
    }

}
