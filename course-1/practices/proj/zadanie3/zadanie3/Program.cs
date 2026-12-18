
Product product = new Product("Банан", 100, 10);

Console.WriteLine($"Цена до: {product.Price}");
product.Price = -50;
Console.WriteLine($"Цена после: {product.Price}");

product.Sell(3);

bool result = product.Sell(20);
if (result)
{
    Console.WriteLine("Товар продан");
}
else
{
    Console.WriteLine("Недостаточно товара");
}

product.PrintInfo();

//product.Stock=100 не скомпилируется т.к. мы можем только узнать значение свойства (есть только геттер а не сеттер)ы

class Product
{
    private int _price;
    private int _stock;

    public string Name { get; private set; }
    public int Price
    {
        get { return _price; }
        set
        {
            if (value > 0)
            {
                _price = value;
            }
        }
    }
    public int Stock
    {
        get
        {
            return _stock;
        }
    }

    public Product(string name, int price, int stock)
    {
        Name = name;
        _price = price;
        _stock = stock;
    }

    public bool Sell(int count)
    {
        if (count > 0 && count <= _stock)
        {
            _stock -= count;
            return true;
        }
        else
        {
            return false;
        }
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Товар: {Name}, Цена: {Price}, Остаток: {Stock}");
    }
}