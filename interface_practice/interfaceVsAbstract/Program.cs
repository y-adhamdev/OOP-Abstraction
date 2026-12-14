
abstract class Vehicle(string brand)
{
    public string Brand {get;} = brand;
    public abstract void StartEngine();
    public void StopEngine()
    {
        System.Console.WriteLine("Enigne is stopping.");
    }
    
} 

interface IFlyable
{
    void Fly();
}

class Car(string brand) : Vehicle(brand)
{
    public override void StartEngine()
    {
        System.Console.WriteLine("Engine is starting.");
    }
}

class Airplane(string brand) : Vehicle(brand), IFlyable
{
    public override void StartEngine()
    {
        System.Console.WriteLine("Engine is starting.");
    }

    public void Fly()
    {
        Console.WriteLine("Flying.....");
    }
}

class Program
{
    static void Main()
    {
        Vehicle[] vehicles =
        [
            new Car("Tahoe"),
            new Airplane("UzAirWays")
        ];
        
        // IFlyable flyable = new Airplane("QatarAirWays.");

        foreach(Vehicle vehicle in vehicles)
        {
            System.Console.WriteLine($"Brand: {vehicle.Brand}");
            vehicle.StartEngine();
            vehicle.StopEngine();
        }
    }
}

// Car IFlyable'ga implemant qilmaganligi uchun IFlyable'ga qo'shib bo'lmaydi. 
// Lekin Airplane vehicledan inheretance olgani uchun uni Vehicle massiviga qo'shsak bo'ladi.