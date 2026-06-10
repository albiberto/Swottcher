using Swottcher;
using Swottcher.Abstractions;

IEnumerable<IDiscountStrategy> strategies =
[
    new SavingDiscountStrategy(),
    new CheckingDiscountStrategy(),
    new BusinessDiscountStrategy(),
    new PremiumDiscountStrategy()
];

var factory = new DiscountStrategyFactory(strategies);
var service = new AccountService(factory);
var provider = new AccountProvider();

Run(provider, service);
return;

void Run(AccountProvider accountProvider, AccountService accountService)
{
    Console.WriteLine("=== AccountService - Applicazione Sconti ===\n");

    var accounts = accountProvider.GetAccounts();
    var discountedAccounts = accounts.Select(accountService.ApplyDiscount);

    Console.WriteLine("=== Saldi aggiornati ===");
    foreach (var item in discountedAccounts)
    {
        Console.WriteLine($"Account: {item.Original.Owner} | Tipo: {item.Original.Type}");
        Console.WriteLine($"Saldo originale: {item.Original.Balance:C}");
        Console.WriteLine($"Sconto applicato ({item.Discount.DiscountRate * 100}%): -{item.Discount.DiscountAmount:C}");
        Console.WriteLine($"Nuovo saldo: {item.Updated.Balance:C}");
        Console.WriteLine();
    }
}