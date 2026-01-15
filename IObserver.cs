namespace AuctionSystem;

public interface IObserver
{
    void Update(string itemName, decimal newPrice);
}
