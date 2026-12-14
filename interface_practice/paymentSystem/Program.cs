interface IPayment
{
    void Pay(decimal amount);
}

class CashPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Payment cash: {amount} sum.");
    }
}

class CardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Payment card: {amount} sum.");
    }
}

class Program
{
    static void Main()
    {
        IPayment[] payments =
        [
            new CashPayment(),
            new CardPayment()
        ];

        foreach(IPayment payment in payments)
        {
            payment.Pay(5000m);
        }
    }
}
// Interface - bu o'zining tanasini boshqa classga berib turadigan class. 
// Undagi methodlarni biz override qilmasdan ham foydalansak bo'ladi.
// 

