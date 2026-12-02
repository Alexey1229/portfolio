var car = new Car("Audi");
car.Accelerate(100);
car.ShowInfo();
car.Move();

var bike = new Bicycle("Cube");
bike.Pedal();
bike.ShowInfo();
bike.Move();


Character[] team =
{
    new Warrior { Name = "Алекс" },
    new Mage { Name = "Лия" },
    new Archer { Name = "Робин" }
};

foreach (var c in team)
{
    Console.Write($"{c.Name}: ");
    c.Attack();
}


public class Transport
{
    public string Model { get; set; }

    public Transport(string model)
    {
        Model = model;
    }

    protected int Speed = 0;

    public void ShowInfo()
    {
        Console.WriteLine($"Модель: {Model}, скорость: {Speed} км/ч");
    }

    public virtual void Move()
    {
        Console.WriteLine("Транспорт движется");
    }
}

public class Car : Transport
{
    public Car(string model) : base(model)
    {
    }

    public void Accelerate(int value)
    {
        if (Speed + value > 200)
        {
            Speed = 200;
            Console.WriteLine("Слишком большая скорость!");
        }
        else
        {
            Speed += value;
        }
    }

    public override void Move()
    {
        Console.WriteLine("Машина едет по дороге");
    }
}

public class Bicycle : Transport
{
    public Bicycle(string model) : base(model)
    {
    }

    public void Pedal()
    {
        Speed += 5;
    }

    public override void Move()
    {
        Console.WriteLine("Велосипед крутит педали");
    }
}


public abstract class Character
{
    public string Name { get; set; } = "";

    public abstract void Attack();
}

public class Warrior : Character
{
    public override void Attack()
    {
        Console.WriteLine("Воин атакует мечом!");
    }
}

public class Mage : Character
{
    public override void Attack()
    {
        Console.WriteLine("Маг выпускает огненный шар!");
    }
}

public class Archer : Character
{
    public override void Attack()
    {
        Console.WriteLine("Лучник стреляет из лука!");
    }
}