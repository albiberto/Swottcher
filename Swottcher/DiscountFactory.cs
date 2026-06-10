namespace Swottcher;

using Abstractions;
using Model;

public class DiscountStrategyFactory(IEnumerable<IDiscountStrategy> strategies) : IDiscountStrategyFactory
{
    public IDiscountStrategy CreateFor(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        var strategy = strategies.FirstOrDefault(s => s.CanHandle(account));
        return strategy ?? throw new InvalidOperationException($"No discount strategy found for account type '{account.Type}'.");
    }
}