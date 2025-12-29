using System;

namespace TASK1;

public class Person
{

    public int _age;

    public virtual void Greet()
    {
        System.Console.WriteLine("Hello");
    }
    public void SetAge(int age)
    {
        _age = age;
    }




}
