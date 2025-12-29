using System;

namespace TASK2;

public abstract class Shape
{

private string color;

    public override string ToString()
    {
        return "This is the shape.";
    }
    public abstract double Area();

    public abstract double Perimeter();
}
