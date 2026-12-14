
interface IPower
{
    void TurnOn();
    void TurnOff();
}

interface IConnectable
{
    void ConnectToWifi(string networkName);
}

class SmartPhone : IPower,IConnectable
{
    public void TurnOn()
    {
        Console.WriteLine("Phone is turned on.");
    }
    public void TurnOff()
    {
        Console.WriteLine("Phone is turned off.");
    }
    public void ConnectToWifi(string networkName)
    {
        Console.WriteLine($"Connected to WiFi: {networkName}");
    }
}

class Program
{
    static void Main()
    {
        var smartPhone = new SmartPhone();

        smartPhone.TurnOn();
        smartPhone.TurnOff();
        smartPhone.ConnectToWifi("Office");
    }
}