abstract class Animal(string name)
{
    public string Name{get;} = name;
    public abstract void MakeSound();
    public void DisplayName()
    {
        Console.Write($"Name {Name}: ");
    }
    public abstract void Move();
}

class Lion(string name) : Animal(name)
{
    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Rov!");
    }
    public override void Move()
    {
        Console.WriteLine($"{Name} yurgizib.");
    }
}

class Parrot(string name) : Animal(name)
{
    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Help!");
    }
    public override void Move()
    {
        Console.WriteLine($"{Name} uchib.");
    }
}

class Elephant(string name) : Animal(name)
{
    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Tup-tup!");
    }
    public override void Move()
    {
        Console.WriteLine($"{Name} astoydil yurib.");
    }
}

class Program
{
    static void Main()
    {
        Animal[] animals =
        [
            new Lion("Sulton"),
            new Parrot("Kesha"),
            new Elephant("Barno")
        ];

        foreach (Animal animal in animals)
        {
            animal.DisplayName();
            animal.MakeSound();
            animal.Move();
        }
    }
}