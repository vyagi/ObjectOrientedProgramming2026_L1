namespace BusinessLogic;

public class DebitAccount : BankAccount
{
    private static decimal DebitLimit = 3000;

    public override decimal Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("The amount must be positive");

        if (amount <= _balance + DebitLimit)
        {
            _balance -= amount;
            return amount;
        }
        else
        {
            var moneyToReturn = _balance + DebitLimit;
            _balance = -DebitLimit;
            return moneyToReturn;
        }
    }
}
