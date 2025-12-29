using System;

namespace TASK2;

public class Circle : Shape
{

    private const double PI=3.14;
    public double radius;

    public override string ToString()
    {
        return "This is a Circle.";
    }
    public override double Area()
    {
        double S=PI*radius*radius;
        return S;
    }
    public override double Perimeter()
    {
        double L=2*PI*radius;
        return L;
    }

}
