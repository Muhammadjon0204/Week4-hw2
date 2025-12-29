
using TASK2;

Rectangle rectangle = new Rectangle();
rectangle.Length=20;
rectangle.Width=20;
System.Console.WriteLine(rectangle.ToString());
System.Console.WriteLine($"Area of rectangle is : {rectangle.Area()}");
System.Console.WriteLine($"Perimeter of rectangle is : {rectangle.Perimeter()}");

Circle circle = new Circle();
circle.radius=100;
System.Console.WriteLine(circle.ToString());
System.Console.WriteLine($"Area of circle is : {circle.Area()}");
System.Console.WriteLine($"Perimeter of circle : {circle.Perimeter()}");

