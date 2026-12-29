using RAMFactoryTycoon;
using System;
using System.Globalization;

//Balance Formatting
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");

//Name
Console.Write("Enter name: ");
string? name = Console.ReadLine();
if (string.IsNullOrWhiteSpace(name))
{
    name = "Chicken Technologies";
}

//Name and Game
Company player = new Company(name);
Game game = new Game();

while (true) //gameloop
{
    Console.Clear();

    Console.WriteLine($"Date: {game.CurrentDate:MMMM yyyy}");
    Console.WriteLine($"Company: {player.Name}");
    Console.WriteLine($"Balance: {player.Balance:C2}");
    Console.WriteLine($"Inventory: {player.Inventory} modules");
    Console.WriteLine($"Production capacity: {player.ProductionCapacity} modules/month");
    Console.WriteLine($"Remaining capacity: {player.RemainingCapacity} modules");

    Console.WriteLine("\nChoose Action");
    Console.WriteLine("[1]: Manufacture RAM");
    Console.WriteLine("[2]: Advance Month");
    Console.WriteLine("[3]: Sell RAM");
    Console.WriteLine("[4]: Exit Game");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write($"\nEnter quanitity (Max: {player.RemainingCapacity}): ");
            if (int.TryParse(Console.ReadLine(), out int quantity))
            {
                player.Manufacture(quantity);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid input!");
                Console.ResetColor();
            }
            break;

        case "2":
            game.AdvanceMonth();
            player.ResetMonthlyProduction();
            break;

        case "4":
            Console.WriteLine("\nThanks for playing!");
            return;

        case "3":
            Console.Write($"\nEnter quanitity (Max: {player.Inventory}): ");
            if (int.TryParse(Console.ReadLine(), out int Quantity))
            {
                player.Sell(Quantity);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid input!");
                Console.ResetColor();
            }
            break;

        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid input!");
            Console.ResetColor();
            break;
    }
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey(true);
}