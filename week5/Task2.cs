
using System;

public class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public void Start()
    {
        Console.WriteLine($"{Brand} is starting...");
    }

    public void Stop()
    {
        Console.WriteLine($"{Brand} is stopping...");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
    }
}

public class Car : Vehicle
{
    public int Seats { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Seats: {Seats}");
    }
}

public class Motorcycle : Vehicle
{
    public string Type { get; set; }  

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Motorcycle Type: {Type}");
    }
}


class Task2
{
    static void Main(string[] args)
    {
        
        Car car = new Car()
        {
            Brand = "Toyota",
            Speed = 180,
            Seats = 5
        };

        
        Motorcycle bike = new Motorcycle()
        {
            Brand = "Yamaha",
            Speed = 220,
            Type = "Sports"
        };

       
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

       
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.ReadLine();
    }
}

