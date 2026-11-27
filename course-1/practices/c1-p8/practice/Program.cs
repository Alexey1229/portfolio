using static System.Console;


class Animal
{
    public string Name { get; set; }

    public Animal(string name) {
        Name = name;
        WriteLine($"Создано животное: {name}");
    }

    public void Eat()
    {
        WriteLine("Животное ест.");
    }

    public virtual void Speak() {

        WriteLine("Животное издаёт звук");
    }

    public virtual void Move()
    {
        WriteLine("Животное двигается.");
    }
}

class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public void Bark()
    {
        WriteLine("Собака лает.");
    }

    public override void Speak()
    {
        WriteLine("Собака говорит: Гав-гав!");
    }

    public override void Move()
    {
        base.Move();
        WriteLine("Собака бежит по дороге.");
    }
}

class Cat : Animal
{
    public Cat(string name) : base(name)
    {
        WriteLine($"Создана кошка по имени: {name}");
    }

    public void Meow()
    {
        WriteLine("Кошка Мяукает.");
    }
    public override void Speak()
    {
        WriteLine("Кошка говорит: Мяу!");
    }
}

class Transport
{
    public virtual void Drive()
    {
        WriteLine("Транспорт движется");
    }
}

class Car : Transport
{
    public override void Drive()
    {
        WriteLine("Машина едет по дороге");
    }
}