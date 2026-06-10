namespace Swottcher.Abstractions;

using Model;

public interface IDiscountStrategy
{
    bool CanHandle(Account account);
    DiscountResult Apply(Account account);
}