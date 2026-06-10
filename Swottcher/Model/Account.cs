namespace Swottcher.Model;

using Enums;

public record Account(int Id, string Owner, decimal Balance, AccountType Type);