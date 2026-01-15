using AuctionSystem;

Console.WriteLine("========================================");
Console.WriteLine("Aukční systém");
Console.WriteLine("========================================\n");

var painting = new AuctionItem("Obraz od Moneta", 50000);
var watch = new AuctionItem("Rolex Submariner", 120000);
var car = new AuctionItem("Porsche 911", 850000);

var bidder1 = new Bidder("Jan Novák");
var bidder2 = new Bidder("Marie Svobodová");
var bidder3 = new Bidder("Petr Horák");
var bidder4 = new Bidder("Eva Malá");

//obraz
Console.WriteLine();
Console.WriteLine("--- Obraz od Moneta ---");
painting.Attach(bidder1);
painting.Attach(bidder2);

painting.CurrentPrice = 55000;  // oba zareaguji

painting.Detach(bidder1);       // Jan se odhlasi

painting.CurrentPrice = 62000;  // pouze marie zareaguje

//rolex
Console.WriteLine("\n--- Rolex Submariner ---");
watch.Attach(bidder2);
watch.Attach(bidder3);
watch.Attach(bidder4);

watch.CurrentPrice = 135000;    // vsichni tri zareaguji

watch.Detach(bidder4);          // eva se odhlasi

watch.CurrentPrice = 142000;    // marie a petr zareaguji

//porsche
Console.WriteLine("\n--- Porsche 911 ---");
car.Attach(bidder1);            // jan se zajima o auto
car.Attach(bidder3);

car.CurrentPrice = 920000;      // jan a petr zareaguji

car.Attach(bidder4);            // eva se pripoji pozdeji

car.CurrentPrice = 985000;      // vsichni tři zareaguji

Console.WriteLine("\n========================================");
Console.WriteLine("KONEC");
Console.WriteLine("========================================");
