using System;

public class Tiger
{
    public int Energy { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public Tiger(string name, int age)
    {
        Name = name;
        Energy = 100;
        Age = age;
        Console.WriteLine($"Родился тигр по имени {Name}!");
    }

    public void Roar()
    {
        Console.WriteLine($"{Name} говорит: РРРРЫЫКК!");
        Energy -= 10;
    }
    
    public void Hunting()
    {
        Console.WriteLine($"{Name} вышел на охоту!!!");
        Energy -= 10;
    }

    public void ShowEnergy()
    {
        Console.WriteLine($"Энергия {Name}: {Energy}");
    }
}

class Program
{
    static void Main()
    {
       
        Tiger tiger1 = new Tiger("Гоша", 3);
        
       
        tiger1.Roar();
        tiger1.ShowEnergy();
        
        tiger1.Hunting();
        tiger1.ShowEnergy();
        
       
        Tiger tiger2 = new Tiger("Амур", 5);
        tiger2.Roar();
        tiger2.Hunting();
    }
}