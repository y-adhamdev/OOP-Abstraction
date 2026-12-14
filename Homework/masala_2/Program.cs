abstract class Appliance(string name)
{
    public string Name {get;} = name;

    public abstract double CalculatePowerConsumption(int hours);

    public void ShowName()
    {
        Console.Write($"{Name}: ");
    }
    public abstract double CalculateWeeklyConsumption(int hoursPerDay);
}

class WashingMachine(string name): Appliance(name)
{
    public override double CalculatePowerConsumption(int hours)
    {
        return hours;
    }
    public override double CalculateWeeklyConsumption(int hoursPerDay)
    {
        return hoursPerDay * 7;
    }
}

class AirHeater(string name) : Appliance(name)
{
    public override double CalculatePowerConsumption(int hours)
    {
        return hours * 2;
    }
    public override double CalculateWeeklyConsumption(int hoursPerDay)
    {
        return (hoursPerDay * 2) * 7;
    } 
}

class ElectricKettle(string name): Appliance(name)
{
    public override double CalculatePowerConsumption(int hours)
    {
        return hours * 1.5;
    }

    public override double CalculateWeeklyConsumption(int hoursPerDay)
    {
        return (hoursPerDay * 1.5) * 7;
    } 

}

class Program
{
    static void Main()
    {
        Appliance[] appliances =
        [
            new WashingMachine("Washing machine"),
            new AirHeater("Air heater"),
            new ElectricKettle("Electric kettle"),
        ];

        foreach(Appliance appliance in appliances)
        {
            appliance.ShowName();
            Console.WriteLine($"{appliance.CalculatePowerConsumption(3)} kVt");
            Console.WriteLine($"Weekly: {appliance.CalculateWeeklyConsumption(3)} kVt");

        }
    }
}