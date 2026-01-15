namespace AuctionSystem;

public class Bidder : IObserver
{
    public string Name { get; }

    public Bidder(string name)
    {
        Name = name;
        Console.WriteLine($"[Dražitel] Vytvořen dražitel: {Name}");
    }

    public void Update(string itemName, decimal newPrice)
    {
        Console.WriteLine($"  → {Name}: Zaznamenal jsem novou cenu předmětu \"{itemName}\": {newPrice:C}");
    }
}
