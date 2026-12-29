namespace RAMFactoryTycoon;

public class Company
{
    public int MonthlyProduction { get; private set; } = 0;
    public int RemainingCapacity => ProductionCapacity - MonthlyProduction;
    public string Name { get; set; } = "";
    public decimal Balance { get; set; } = 25000m;
    public int Inventory { get; set; } = 0;
    public int ProductionCapacity { get; set; } = 500;
    public decimal ManufacturingCost { get; set; } = 20m;
    public decimal SellingPrice { get; set; } = 30m;
    public Company(string name)
    {
        Name = name;
    }
    public void Manufacture(int quantity)
    {
        if (quantity <= 0 || quantity > RemainingCapacity)
        {
            Console.WriteLine("Invalid input");
            return;
        }
        decimal Cost = quantity * ManufacturingCost;
        if (Balance < Cost)
        {
            Console.WriteLine("Not enough money");
            return;
        }
        else
        {
            Balance -= Cost;
            Inventory += quantity;
            MonthlyProduction += quantity;
        }
    }
    public void Sell(int quantity)
    {
        if (quantity <= 0 || quantity > Inventory)
        {
            Console.WriteLine("Invalid input");
            return;
        }
        decimal Money = SellingPrice * quantity;
        Balance += Money;
        Inventory -= quantity;
    }
    public void ResetMonthlyProduction()
    {
        MonthlyProduction = 0;
    }
}