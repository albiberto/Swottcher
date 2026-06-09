using Swottcher;

// Creazione di alcuni account di test

var provider = new AccountProvider();
var service = new AccountService();

Console.WriteLine("=== AccountService - Applicazione Sconti ===\n");

var accounts = provider.GetAccounts();
var discountedAccounts = accounts.Select(original =>
{
    var updated = original with { Balance = service.ApplyDiscount(original) };
    var discountAmount = original.Balance - updated.Balance;
    var discountRate = original.Balance == 0m ? 0m : discountAmount / original.Balance;

    return (Original: original, Updated: updated, DiscountRate: discountRate, DiscountAmount: discountAmount);
});

Console.WriteLine("=== Saldi aggiornati ===");
foreach (var item in discountedAccounts)
{
    Console.WriteLine($"Account: {item.Original.Owner} | Tipo: {item.Original.Type}");
    Console.WriteLine($"Saldo originale: {item.Original.Balance:C}");
    Console.WriteLine($"Sconto applicato ({item.DiscountRate * 100}%): -{item.DiscountAmount:C}");
    Console.WriteLine($"Nuovo saldo: {item.Updated.Balance:C}");
    Console.WriteLine();
}