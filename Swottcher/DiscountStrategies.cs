namespace Swottcher;

using Abstractions;
using Enums;
using Model;

public abstract class PercentageDiscountStrategy(AccountType supportedType, decimal discountRate) : IDiscountStrategy
{
    public bool CanHandle(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);
        return account.Type == supportedType;
    }

    public DiscountResult Apply(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        var discountAmount = account.Balance * discountRate;
        var newBalance = account.Balance - discountAmount;
        return new(discountRate, discountAmount, newBalance);
    }
}

public sealed class SavingDiscountStrategy() : PercentageDiscountStrategy(AccountType.Saving, 0.05m);

public sealed class CheckingDiscountStrategy() : PercentageDiscountStrategy(AccountType.Checking, 0.10m);

public sealed class BusinessDiscountStrategy() : PercentageDiscountStrategy(AccountType.Business, 0.15m);

public sealed class PremiumDiscountStrategy() : PercentageDiscountStrategy(AccountType.Premium, 0.20m);