public abstract class Worker
{
    public string Name { get; set; }

    public Worker(string name)
    {
        Name = name;
    }

    public abstract void Print();
}

public class President : Worker
{
    public string Party { get; set; }
    public string Country { get; set; }

    public President(string name, string party, string country) : base(name)
    {
        Party = party;
        Country = country;
    }

    public override void Print()
    {
            Console.WriteLine("--- Presidential Profile ---");
            Console.WriteLine($"President: {Name}");
            Console.WriteLine($"Country:   {Country}");
            Console.WriteLine($"Party:     {Party}");
            Console.WriteLine("----------------------------");
    }
}

public class Security : Worker
{
    public string ClearanceLevel { get; set; }

    public Security(string name, string clearanceLevel) : base(name)
    {
        ClearanceLevel = clearanceLevel;
    }

    public override void Print()
    {
        Console.WriteLine("--- Security Profile ---");
        Console.WriteLine($"Guard:    {Name}");
        Console.WriteLine($"Level:    {ClearanceLevel}");
        Console.WriteLine("------------------------");
    }
}

public class Manager : Worker
{
    public string Department { get; set; }

    public Manager(string name, string department) : base(name)
    {
        Department = department;
    }

    public override void Print()
    {
        Console.WriteLine("--- Manager Profile ---");
        Console.WriteLine($"Manager:    {Name}");
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine("-----------------------");
    }
}

public class Engineer : Worker
{
    public string Specialty { get; set; }

    public Engineer(string name, string specialty) : base(name)
    {
        Specialty = specialty;
    }

    public override void Print()
    {
        Console.WriteLine("--- Engineer Profile ---");
        Console.WriteLine($"Engineer:   {Name}");
        Console.WriteLine($"Specialty:  {Specialty}");
        Console.WriteLine("------------------------");
    }
}