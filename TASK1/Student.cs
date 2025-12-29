using System;

namespace TASK1;

public class Student : Person
{

    public void Study()
    {
        System.Console.WriteLine("I'm studying.");
    }
    public int ShowAge()
    {
        return _age;
    }

}
