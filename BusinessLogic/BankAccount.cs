namespace BusinessLogic;

public abstract class BankAccount
{
    protected decimal _balance;

    public decimal Balance => _balance;

    public virtual void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("The amount must be positive");

        _balance += amount;
    }

    public virtual decimal Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("The amount must be positive");

        if (amount <= _balance)
        {
            _balance -= amount;
            return amount;
        }
        else
        {
            var moneyToWithdraw = _balance;
            _balance = 0;
            return moneyToWithdraw;
        }
    }
}
