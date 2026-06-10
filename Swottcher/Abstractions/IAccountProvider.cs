namespace Swottcher.Abstractions;

using Model;

public interface IAccountProvider
{
    IReadOnlyList<Account> GetAccounts();
}