using System;

namespace TASK2;

public class Rectangle : Shape
{

     public double Length;
     public double Width;
    public override string ToString()
    {
        return "This is a Rectangle.";
    }
    public override double Area()
    {
        double A=Length*Width;
        return A;
    }
    public override double Perimeter()
    {
        double P=2*(Length+Width);
        return P;
    }
    
  
}
