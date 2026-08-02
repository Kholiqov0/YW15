public class PaymentCard
{
    public double balance { get; private set; }

    public PaymentCard(double balance)
    {
        this.balance = balance;
    }

    public void AddMoney(double amount)
    {
        if (amount > 0)
        {
            this.balance += amount;
        }
    }

    public bool TakeMoney(double amount)
    {
        if (this.balance >= amount)
        {
            this.balance -= amount;
            return true;
        }
        return false;
    }
}

public class PaymentTerminal
{
    public double money { get; private set; }
    public int affordableMeals { get; private set; }
    public int heartyMeals { get; private set; }

    public PaymentTerminal()
    {
        this.money = 1000.0;
        this.affordableMeals = 0;
        this.heartyMeals = 0;
    }

    public double EatAffordable(double payment)
    {
        double price = 2.50;
        if (payment >= price)
        {
            this.money += price;
            this.affordableMeals++;
            return payment - price;
        }
        return payment;
    }

    public double EatHeartily(double payment)
    {
        double price = 4.30;
        if (payment >= price)
        {
            this.money += price;
            this.heartyMeals++;
            return payment - price;
        }
        return payment;
    }

    public bool EatAffordable(PaymentCard card)
    {
        double price = 2.50;
        if (card.TakeMoney(price))
        {
            this.affordableMeals++;
            return true;
        }
        return false;
    }

    public bool EatHeartily(PaymentCard card)
    {
        double price = 4.30;
        if (card.TakeMoney(price))
        {
            this.heartyMeals++;
            return true;
        }
        return false;
    }

    public void AddMoneyToCard(PaymentCard card, double sum)
    {
        try
        {
            if (sum <= 0)
            {
                throw new ArgumentException("Amount must be positive");
            }
            card.AddMoney(sum);
            this.money += sum;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Payment Terminal Error: " + ex.Message);
        }
    }
}