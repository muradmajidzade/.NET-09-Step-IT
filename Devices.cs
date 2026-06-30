public class Device
{
    private string name;
    private double price;

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Name cannot be empty!");
            else
            {
                name = value;
            }
        }
    }

    public double Price
    {
        get { return price; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Price cannot be negative!");
            }
            else
            {
                price = value;
            }
        }
    }

    public Device(string fname, double fprice)
    {
        Name = fname;
        Price = fprice;
    }

    public virtual void Sound()
    {
        Console.WriteLine("Device Sound!");
    }

    public virtual void Show()
    {
        Console.WriteLine("Device Show!");
    }

    public virtual void Desc()
    {
        Console.WriteLine("Device Description!");
    }
}

public class Teapot : Device
{
    private double capacity;
    private string material;

    public double Capacity
    {
        get { return capacity; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Capacity cannot be negative or 0!");
            }
            else
            {
                capacity = value;
            }
        }
    }

    public string Material
    {
        get { return material; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Material name cannot be empty!");
            }
            else
            {
                material = value;
            }
        }
    }

    public Teapot(string name, double price, double fcapacity, string fmaterial) : base(name, price)
    {
        capacity = fcapacity;
        material = fmaterial;
    }

    public override void Sound()
    {
        Console.WriteLine("Piiiiiiiiiiip");
    }

    public override void Show()
    {
        Console.WriteLine($"Model Name: {Name}");
    }

    public override void Desc()
    {
        Console.WriteLine("--- Teapot Details ---");
        Console.WriteLine($"Price:      {Price}");
        Console.WriteLine($"Material:   {Material}");
        Console.WriteLine($"Capacity:   {Capacity} Liters");
        Console.WriteLine("----------------------");
    }
}

public class Microwave : Device
{
    private int power;
    private double capacity;

    public int Power
    {
        get { return power; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Power cannot be negative or 0!");
            }
            else
            {
                power = value;
            }
        }
    }

    public double Capacity
    {
        get { return capacity; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Capacity cannot be negative or 0!");
            }
            else
            {
                capacity = value;
            }
        }
    }

    public Microwave(string name, double price, int fpower, double fcapacity) : base(name, price)
    {
        Power = fpower;
        Capacity = fcapacity;
    }

    public override void Sound()
    {
        Console.WriteLine("pip pip pip");
    }

    public override void Show()
    {
        Console.WriteLine($"Model name: {Name}");
    }

    public override void Desc()
    {
        Console.WriteLine("--- Microwave Details ---");
        Console.WriteLine($"Price:      {Price}");
        Console.WriteLine($"Material:   {Power}W");
        Console.WriteLine($"Capacity:   {Capacity} Liters");
        Console.WriteLine("----------------------");
    }
}

public class Car : Device
{
    private double engineVolume;
    private int speed;

    public double EngineVolume
    {
        get { return engineVolume; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Engine volume cannot be negative or 0!");
            }
            else
            {
                engineVolume = value;
            }
        }
    }

    public int Speed
    {
        get { return speed; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Speed cannot be negative or 0!");
            }
            else
            {
                speed = value;
            }
        }
    }

    public Car(string name, double price, double fengineVolume, int fspeed) : base(name, price)
    {
        EngineVolume = fengineVolume;
        Speed = fspeed;
    }

    public override void Sound()
    {
        Console.WriteLine("Vrooom! Beep-beep!");
    }

    public override void Show()
    {
        Console.WriteLine($"Model name: {Name}");
    }

    public override void Desc()
    {
        Console.WriteLine("--- Car Details ---");
        Console.WriteLine($"Price:          {Price}");
        Console.WriteLine($"Engine Volume:  {EngineVolume} L");
        Console.WriteLine($"Max Speed:      {Speed} km/h");
        Console.WriteLine("--------------------");
    }
}

public class Steamship : Device
{
    private double displacement;
    private int yearBuilt;

    public double Displacement
    {
        get { return displacement; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Displacement cannot be negative or 0!");
            }
            else
            {
                displacement = value;
            }
        }
    }

    public int YearBuilt
    {
        get { return yearBuilt; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Year cannot be negative or 0!");
            }
            else
            {
                yearBuilt = value;
            }
        }
    }

    public Steamship(string name, double price, double fdisplacement, int fyearBuilt) : base(name, price)
    {
        Displacement = fdisplacement;
        YearBuilt = fyearBuilt;
    }

    public override void Sound()
    {
        Console.WriteLine("Hooooonk!");
    }

    public override void Show()
    {
        Console.WriteLine($"Model name: {Name}");
    }

    public override void Desc()
    {
        Console.WriteLine("--- Steamship Details ---");
        Console.WriteLine($"Price:         {Price}");
        Console.WriteLine($"Displacement:  {Displacement} tons");
        Console.WriteLine($"Year Built:    {YearBuilt}");
        Console.WriteLine("--------------------------");
    }
}

