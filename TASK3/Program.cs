
using TASK3;

System.Console.WriteLine("========== Wellcome to Smart House ==========");
System.Console.WriteLine();
System.Console.WriteLine();
Lamp lamp = new Lamp();
System.Console.WriteLine("===== Choise your light mode =====");
System.Console.WriteLine("Standart light mode - 1 ");
System.Console.WriteLine("Reading light mode - 2 ");
System.Console.WriteLine("RGB light mode - 3 ");
System.Console.Write(" Choise : ");
int choise = Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine();
System.Console.WriteLine();
System.Console.WriteLine("=============================");
System.Console.WriteLine();
lamp.TurnOn();
lamp.Choise(choise);
lamp.TurnOff();
System.Console.WriteLine();
System.Console.WriteLine("=============================");

System.Console.WriteLine();
System.Console.WriteLine();

Thermostat thermostat = new Thermostat();


System.Console.WriteLine("===== Choise your temperature mode =====");
System.Console.WriteLine("Cold temperature mode - 1 ");
System.Console.WriteLine("Standart temperature mode - 2 ");
System.Console.WriteLine("Warm temperature mode - 3 ");
System.Console.Write(" Choise : ");
int tchoise = Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine();
System.Console.WriteLine();
System.Console.WriteLine("=============================");
System.Console.WriteLine();
thermostat.TurnOn();
thermostat.Choise(tchoise);
thermostat.TurnOff();
System.Console.WriteLine();
System.Console.WriteLine("=============================");

System.Console.WriteLine();
System.Console.WriteLine();

TASK3.Lock LOCK = new TASK3.Lock(); 
LOCK.TurnOn();
LOCK.TurnOff();