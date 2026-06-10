namespace Swottcher.Model;

public sealed record DiscountedAccount(Account Original, Account Updated, DiscountResult Discount);