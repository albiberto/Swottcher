namespace Swottcher;

using Abstractions;
using Model;

public class AccountService(DiscountStrategyFactory factory) : IAccountService
{
    public DiscountedAccount ApplyDiscount(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        var strategy = factory.CreateFor(account);
        var discount = strategy.Apply(account);
        var updatedAccount = account with { Balance = discount.NewBalance };

        return new(account, updatedAccount, discount);
    }
}