using System;

namespace TASK3;

public class Lock : IDevice
{
    public void TurnOff()
    {
        System.Console.WriteLine("Lock is in block.");
    }

    public void TurnOn()
    {
        System.Console.WriteLine("Lock is in unblock.");
    }
}
