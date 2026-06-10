namespace Swottcher.Abstractions;

using Model;

public interface IDiscountStrategyFactory
{
    IDiscountStrategy CreateFor(Account account);
}