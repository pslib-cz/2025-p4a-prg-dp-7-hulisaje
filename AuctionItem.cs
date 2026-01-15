namespace AuctionSystem;

public class AuctionItem : ISubject
{
    private readonly List<IObserver> _observers = new();
    private decimal _currentPrice;

    public string Name { get; }

    public decimal CurrentPrice
    {
        get => _currentPrice;
        set
        {
            if (_currentPrice != value)
            {
                _currentPrice = value;
                Console.WriteLine($"\n[Aukce] Cena předmětu \"{Name}\" změněna na {_currentPrice:C}");
                Notify();
            }
        }
    }

    public AuctionItem(string name, decimal startingPrice)
    {
        Name = name;
        _currentPrice = startingPrice;
        Console.WriteLine($"[Aukce] Vytvořen předmět \"{Name}\" s počáteční cenou {_currentPrice:C}");
    }
    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
        Console.WriteLine($"[Aukce] Nový sledující přihlášen k předmětu \"{Name}\"");
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
        Console.WriteLine($"[Aukce] Sledující odhlášen od předmětu \"{Name}\"");
    }

    public void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(Name, _currentPrice);
        }
    }
}
