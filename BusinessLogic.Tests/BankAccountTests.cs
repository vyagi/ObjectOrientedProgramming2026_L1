using FluentAssertions;

namespace BusinessLogic.Tests;

public class BankAccountTests
{
    [Fact]
    public void New_bank_account_balance_is_zero()
    {
        var bankAccount = new BankAccount();

        bankAccount.Balance.Should().Be(0);
    }

    [Fact]
    public void Bank_account_keeps_deposited_money_as_balance()
    {
        var bankAccount = new BankAccount();

        bankAccount.Deposit(150);
        bankAccount.Deposit(100);

        bankAccount.Balance.Should().Be(250);
    }

    [Fact]
    public void Deposit_negative_amount_is_not_possible()
    {
        var bankAccount = new BankAccount();

        var action = () => bankAccount.Deposit(-100);

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Withdraw_is_possible_if_balance_is_enough()
    {
        var bankAccount = new BankAccount();
        bankAccount.Deposit(150);

        var result = bankAccount.Withdraw(100);

        bankAccount.Balance.Should().Be(50);
        result.Should().Be(100);
    }

    [Fact]
    public void Withdraw_if_balance_is_not_enough_is_limited_to_balance()
    {
        var bankAccount = new BankAccount();
        bankAccount.Deposit(150);

        var result = bankAccount.Withdraw(200);

        bankAccount.Balance.Should().Be(0);
        result.Should().Be(150);
    }

    [Fact]
    public void Withdraw_negative_amount_is_not_possible()
    {
        var bankAccount = new BankAccount();

        var action = () => bankAccount.Withdraw(-100);

        action.Should().Throw<ArgumentException>();
    }
}
