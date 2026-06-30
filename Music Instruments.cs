//public class MusicalInstrument
//{
//    private string name;
//    private double price;

//    public string Name
//    {
//        get { return name; }
//        set
//        {
//            if (string.IsNullOrEmpty(value))
//                throw new ArgumentException("Name cannot be empty!");
//            else
//                name = value;
//        }
//    }

//    public double Price
//    {
//        get { return price; }
//        set
//        {
//            if (value < 0)
//                Console.WriteLine("Price cannot be negative!");
//            else
//                price = value;
//        }
//    }

//    public MusicalInstrument(string fname, double fprice)
//    {
//        Name = fname;
//        Price = fprice;
//    }

//    public virtual void Sound()
//    {
//        Console.WriteLine("Instrument Sound!");
//    }

//    public virtual void Show()
//    {
//        Console.WriteLine("Instrument Show!");
//    }

//    public virtual void Desc()
//    {
//        Console.WriteLine("Instrument Description!");
//    }

//    public virtual void History()
//    {
//        Console.WriteLine("Instrument History!");
//    }
//}

//public class Violin : MusicalInstrument
//{
//    private int strings;
//    private string wood;

//    public int Strings
//    {
//        get { return strings; }
//        set
//        {
//            if (value <= 0)
//                Console.WriteLine("Strings cannot be negative or 0!");
//            else
//                strings = value;
//        }
//    }

//    public string Wood
//    {
//        get { return wood; }
//        set
//        {
//            if (string.IsNullOrEmpty(value))
//                throw new ArgumentException("Wood name cannot be empty!");
//            else
//                wood = value;
//        }
//    }

//    public Violin(string name, double price, int fstrings, string fwood) : base(name, price)
//    {
//        Strings = fstrings;
//        Wood = fwood;
//    }

//    public override void Sound()
//    {
//        Console.WriteLine("Vveee-vveee-vveee!");
//    }

//    public override void Show()
//    {
//        Console.WriteLine($"Model name: {Name}");
//    }

//    public override void Desc()
//    {
//        Console.WriteLine("--- Violin Details ---");
//        Console.WriteLine($"Price:    {Price}");
//        Console.WriteLine($"Strings:  {Strings}");
//        Console.WriteLine($"Wood:     {Wood}");
//        Console.WriteLine("-----------------------");
//    }

//    public override void History()
//    {
//        Console.WriteLine("The violin originated in 16th century Italy.");
//    }
//}

//public class Trombone : MusicalInstrument
//{
//    private double length;
//    private string material;

//    public double Length
//    {
//        get { return length; }
//        set
//        {
//            if (value <= 0)
//                Console.WriteLine("Length cannot be negative or 0!");
//            else
//                length = value;
//        }
//    }

//    public string Material
//    {
//        get { return material; }
//        set
//        {
//            if (string.IsNullOrEmpty(value))
//                throw new ArgumentException("Material name cannot be empty!");
//            else
//                material = value;
//        }
//    }

//    public Trombone(string name, double price, double flength, string fmaterial) : base(name, price)
//    {
//        Length = flength;
//        Material = fmaterial;
//    }

//    public override void Sound()
//    {
//        Console.WriteLine("Braaaaap!");
//    }

//    public override void Show()
//    {
//        Console.WriteLine($"Model name: {Name}");
//    }

//    public override void Desc()
//    {
//        Console.WriteLine("--- Trombone Details ---");
//        Console.WriteLine($"Price:     {Price}");
//        Console.WriteLine($"Length:    {Length} m");
//        Console.WriteLine($"Material:  {Material}");
//        Console.WriteLine("--------------------------");
//    }

//    public override void History()
//    {
//        Console.WriteLine("The trombone emerged in the 15th century, evolving from the trumpet.");
//    }
//}

//public class Ukulele : MusicalInstrument
//{
//    private int frets;
//    private string size;

//    public int Frets
//    {
//        get { return frets; }
//        set
//        {
//            if (value <= 0)
//                Console.WriteLine("Frets cannot be negative or 0!");
//            else
//                frets = value;
//        }
//    }

//    public string Size
//    {
//        get { return size; }
//        set
//        {
//            if (string.IsNullOrEmpty(value))
//                throw new ArgumentException("Size cannot be empty!");
//            else
//                size = value;
//        }
//    }

//    public Ukulele(string name, double price, int ffrets, string fsize) : base(name, price)
//    {
//        Frets = ffrets;
//        Size = fsize;
//    }

//    public override void Sound()
//    {
//        Console.WriteLine("Plink-plonk-plink!");
//    }

//    public override void Show()
//    {
//        Console.WriteLine($"Model name: {Name}");
//    }

//    public override void Desc()
//    {
//        Console.WriteLine("--- Ukulele Details ---");
//        Console.WriteLine($"Price:  {Price}");
//        Console.WriteLine($"Frets:  {Frets}");
//        Console.WriteLine($"Size:   {Size}");
//        Console.WriteLine("-------------------------");
//    }

//    public override void History()
//    {
//        Console.WriteLine("The ukulele was developed in the 1880s in Hawaii, based on Portuguese instruments.");
//    }
//}

//public class Cello : MusicalInstrument
//{
//    private double height;
//    private int strings;

//    public double Height
//    {
//        get { return height; }
//        set
//        {
//            if (value <= 0)
//                Console.WriteLine("Height cannot be negative or 0!");
//            else
//                height = value;
//        }
//    }

//    public int Strings
//    {
//        get { return strings; }
//        set
//        {
//            if (value <= 0)
//                Console.WriteLine("Strings cannot be negative or 0!");
//            else
//                strings = value;
//        }
//    }

//    public Cello(string name, double price, double fheight, int fstrings) : base(name, price)
//    {
//        Height = fheight;
//        Strings = fstrings;
//    }

//    public override void Sound()
//    {
//        Console.WriteLine("Deeeep, rich hum...");
//    }

//    public override void Show()
//    {
//        Console.WriteLine($"Model name: {Name}");
//    }

//    public override void Desc()
//    {
//        Console.WriteLine("--- Cello Details ---");
//        Console.WriteLine($"Price:    {Price}");
//        Console.WriteLine($"Height:   {Height} cm");
//        Console.WriteLine($"Strings:  {Strings}");
//        Console.WriteLine("-----------------------");
//    }

//    public override void History()
//    {
//        Console.WriteLine("The cello was developed in the early 16th century in Italy.");
//    }
//}