Worker[] workers = { new Manager { Name = "Анна" }, new Developer { Name = "Иван" } };
foreach (var w in workers)
{
    w.ShowInfo();
    w.Work();
}



abstract class CookingProcess
{
    public void Cook()
    {
        Prepare();
        CookDish();
        Serve();
    }

    public void Prepare()
    {
        Console.WriteLine("Подготавливаю ингредиенты");
    }

    public abstract void CookDish();

    public void Serve()
    {
        Console.WriteLine("Готовое блюдо подаётся");
    }
}

class Soup : CookingProcess
{
    public override void CookDish()
    {
        Console.WriteLine("Суп варится");
    }
}

class Steak : CookingProcess
{
    public override void CookDish()
    {
        Console.WriteLine("Стейк жарится");
    }
}

abstract class Worker
{
    public string Name { get; set; }

    public Worker(string name)
    {
        Name = name;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Работник {Name}");
    }

    public abstract void Work();
}

class Manager : Worker
{
    public Manager() : base("")
    {
    }
    public Manager(string name) : base(name)
    {
    }

    public override void Work()
    {
        Console.WriteLine("Планирует задачи");
    }
}

class Developer : Worker
{
    public Developer() : base("")
    {
    }

    public Developer(string name) : base(name)
    {
    }

    public override void Work()
    {
        Console.WriteLine("Пишет код");
    }
}