using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("MENU");
        Console.WriteLine("1.Café");
        Console.WriteLine("2.Té");
        Console.WriteLine("3.Chocolate");
        Console.WriteLine("4.Capuchino");
        Console.WriteLine("Elija una opción (1-4): ");
        string rol = Console.ReadLine();


        switch (rol)
        {
            case "1":
                Console.WriteLine("Café: 8$");
                break;

            case "2":
                Console.WriteLine("Té: 10$");
                break;

            case "3":
                Console.WriteLine("Chocolate: 11$");
                break;

            case "4":
                Console.WriteLine("Capuchino: 15$");
                break;

            default:
                Console.WriteLine("La opción no está disponible");
                break;
        }

        Console.ReadKey();
    }
}
