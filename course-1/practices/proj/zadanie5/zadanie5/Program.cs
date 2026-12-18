
IOrderItem[] order =
  {
       new Drink { Name = "Кофе", Volume = 200 },
       new Drink { Name = "Чай", Volume = 300 },
       new Food { Name = "Сэндвич", Weight = 250 }
   };

decimal sum = 0;

foreach (var item in order)
{
    item.PrintInfo();
    sum += item.GetPrice();
}

Console.WriteLine($"Сумма заказа: {sum}");

interface IOrderItem
{
    public decimal GetPrice();
    public void PrintInfo();
}
abstract class MenuItem
{
    public string Name { get; set; } = string.Empty;

    abstract public decimal GetPrice();
}

class Drink : MenuItem, IOrderItem
{
    public int Volume { get; set; }
    public override decimal GetPrice()
    {
        return Volume * 0.05m;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо: {Name}, Цена: {GetPrice():F2}");
    }
}

class Food : MenuItem, IOrderItem
{
    public int Weight { get; set; }
    public override decimal GetPrice()
    {
        return Weight * 0.02m;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо: {Name}, Цена: {GetPrice():F2}");
    }
}