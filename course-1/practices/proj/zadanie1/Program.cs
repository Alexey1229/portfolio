

BankAccount[] accounts = { new BankAccount("Василий", 14_100), new BankAccount("Кирилл", 1_345_010) };

foreach (BankAccount account in accounts)
{
    account.PrintInfo();
}

accounts[0].Deposit(400);
accounts[1].Withdraw(1000);

int amount = 1_000_000;
bool result = accounts[0].Withdraw(amount);

if (result)
{
    Console.WriteLine($"Владелец {accounts[0].Owner} снял {amount} рублей");
}
else
{
    Console.WriteLine($"Недостаточно средств у {accounts[0].Owner}");
}

foreach (BankAccount account in accounts)
{
    account.PrintInfo();
}

class BankAccount
{
    public string Owner { get; set; }
    public decimal Balance { get; private set; }

    public BankAccount(string owner, decimal balance)
    {
        Owner = owner;
        Balance = balance;
    }

    public void Deposit(decimal sum)
    {
        if (sum > 0)
        {
            Balance += sum;
        }
    }

    public bool Withdraw(decimal sum)
    {
        if (sum <= Balance)
        {
            if (sum > 0)
            {
                Balance -= sum;
                return true;
            }
            else
            {
                Console.WriteLine("Неправильная сумма");
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Владелец: {Owner}, Баланс: {Balance}");
    }
}

