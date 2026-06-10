namespace Swottcher.Abstractions;

using Model;

public interface IAccountService
{
    DiscountedAccount ApplyDiscount(Account account);
}