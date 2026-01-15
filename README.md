## Zvolený přístup

### Proč Observer pattern?

1. **Oddělení závislostí** - Předmět (`AuctionItem`) nezná konkrétní třídy sledujících, komunikuje pouze přes rozhraní `IObserver`
2. **Dynamická správa odběratelů** - Metody `Attach()` a `Detach()` umožňují přidávat/odebírat sledující za běhu
3. **Automatické notifikace** - Při změně stavu (ceny) jsou všichni sledující automaticky informováni

### Proč NE Singleton/Multiton?

Zmíněné vzory **Singleton** a **Multiton** řeší jiný problém:
- **Singleton** - zajišťuje jedinou instanci třídy (např. jeden aukční dům)
- **Multiton** - zajišťuje omezený počet pojmenovaných instancí

Pro notifikační mechanismus je Observer správnou volbou.