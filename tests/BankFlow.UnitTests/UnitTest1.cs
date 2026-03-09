using BankFlow.Domain.Entities;
using BankFlow.Domain.Enums;

namespace BankFlow.UnitTests;

public class UnitTest1
{
    [Fact]
    public void Debit_WhenBalanceIsInsufficient_ThrowsInvalidOperationException()
    {
        var account = new BankAccount
        {
            Balance = 25m,
            Status = AccountStatus.Active
        };

        var exception = Assert.Throws<InvalidOperationException>(() => account.Debit(50m));
        Assert.Equal("Insufficient funds.", exception.Message);
    }

    [Fact]
    public void Credit_WhenDestinationAccountIsNotActive_ThrowsInvalidOperationException()
    {
        var account = new BankAccount
        {
            Balance = 10m,
            Status = AccountStatus.Frozen
        };

        var exception = Assert.Throws<InvalidOperationException>(() => account.Credit(5m));
        Assert.Equal("Destination account is not active.", exception.Message);
    }

    [Fact]
    public void Debit_WhenInputIsValid_UpdatesBalance()
    {
        var account = new BankAccount
        {
            Balance = 100m,
            Status = AccountStatus.Active
        };

        account.Debit(30m);

        Assert.Equal(70m, account.Balance);
    }
}
