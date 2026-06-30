// Task 1
//Teapot teapot = new Teapot("Bosch", 50.99, 4.5, "alluminium");
//Microwave microwave = new Microwave("Tefal", 300, 2500, 12);
//Car car = new Car("Toyota Camry", 25000, 2.5, 210);
//Steamship steamship = new Steamship("Titanic II", 5000000, 46000, 2026);
//bool programRunning = true;

//while(programRunning)
//{
//    Console.WriteLine("1 - Teapot, 2 - Microwave, 3 - Car, 4 - Steamship, 5 - exit");
//    Console.Write("Input your choice: ");
//    int choice = Convert.ToInt32(Console.ReadLine());

//    switch (choice)
//    {
//        case 1:
//            teapot.Show();
//            teapot.Sound();
//            teapot.Desc();
//            break;

//        case 2:
//            microwave.Show();
//            microwave.Sound();
//            microwave.Desc();
//            break;

//        case 3:
//            car.Show();
//            car.Sound();
//            car.Desc();
//            break;

//        case 4:
//            steamship.Show();
//            steamship.Sound();
//            steamship.Desc();
//            break;

//        case 5:
//            programRunning = false;
//            break;

//        default:
//            Console.WriteLine("Wrong choice!");
//            break;
//    }
//}

// Task 2
//Violin violin = new Violin("Stradivarius", 1500000, 4, "Spruce");
//Trombone trombone = new Trombone("Yamaha YSL", 800, 2.74, "Brass");
//Ukulele ukulele = new Ukulele("Kala KA-15S", 60, 12, "Soprano");
//Cello cello = new Cello("Yamaha VC5", 2500, 120, 4);
//bool programRunning = true;

//while (programRunning)
//{
//    Console.WriteLine("1 - Violin, 2 - Trombone, 3 - Ukulele, 4 - Cello, 5 - exit");
//    Console.Write("Input your choice: ");
//    int choice = Convert.ToInt32(Console.ReadLine());

//    switch (choice)
//    {
//        case 1:
//            violin.Show();
//            violin.Sound();
//            violin.Desc();
//            violin.History();
//            break;

//        case 2:
//            trombone.Show();
//            trombone.Sound();
//            trombone.Desc();
//            trombone.History();
//            break;

//        case 3:
//            ukulele.Show();
//            ukulele.Sound();
//            ukulele.Desc();
//            ukulele.History();
//            break;

//        case 4:
//            cello.Show();
//            cello.Sound();
//            cello.Desc();
//            cello.History();
//            break;

//        case 5:
//            programRunning = false;
//            break;

//        default:
//            Console.WriteLine("Wrong choice!");
//            break;
//    }
//}

// Task 3
President president = new President("Joe Biden", "Democratic", "USA");
Security security = new Security("John Smith", "Alpha-1");
Manager manager = new Manager("Alice Brown", "HR");
Engineer engineer = new Engineer("Bob White", "Software");

bool programRunning = true;

while (programRunning)
{
    Console.WriteLine("1 - President, 2 - Security, 3 - Manager, 4 - Engineer, 5 - exit");
    Console.Write("Input your choice: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            president.Print();
            break;
        case 2:
            security.Print();
            break;
        case 3:
            manager.Print();
            break;
        case 4:
            engineer.Print();
            break;
        case 5:
            programRunning = false;
            break;
        default:
            Console.WriteLine("Wrong choice!");
            break;
    }
}