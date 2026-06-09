namespace Swottcher;

public class AccountService
{
    /// <summary>
    ///     Applica uno sconto al saldo dell'account in base al tipo di account.
    ///     Restituisce il nuovo saldo scontato.
    /// </summary>
    public decimal ApplyDiscount(Account account)
    {
        var discountRate = account.Type switch
        {
            AccountType.Saving => 0.05m,
            AccountType.Checking => 0.10m,
            AccountType.Business => 0.15m,
            AccountType.Premium => 0.20m,
            _ => 0.0m
        };

        var discountAmount = account.Balance * discountRate;

        var newBalance = account.Balance - discountAmount;

        return newBalance;
    }
}