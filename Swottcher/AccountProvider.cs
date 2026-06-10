namespace Swottcher;

using Abstractions;
using Enums;
using Model;

public class AccountProvider : IAccountProvider
{
    private readonly List<Account> _accounts =
    [
        new(1, "Mario Rossi", 1000.00m, AccountType.Saving),
        new(2, "Giulia Bianchi", 2500.00m, AccountType.Checking),
        new(3, "Acme S.r.l.", 10000.00m, AccountType.Business),
        new(4, "Laura Verdi", 5000.00m, AccountType.Premium)
    ];

    public IReadOnlyList<Account> GetAccounts() => _accounts;
}