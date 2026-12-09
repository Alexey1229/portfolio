
/*Shape[] l = [new Circle(10, "Circle"), new Rectangle(12.1, 10.0, "Rectangle")];

foreach (Shape shape in l)
{
    shape.Print();
}*/

/*
Animal[] a = [new Dog("Рекс"), new Cat("Мурка")];
foreach(Animal an in a)
{
    an.MakeSound();
    an.Eat();
}*/






abstract class Animal
{
    public string Name { get; set; }
    public Animal(string name)
    {
        Name = name;
        Console.WriteLine($"Создано животное: {Name}");
    }

    public void Eat()
    {
        Console.WriteLine($"{Name} ест.");
    }

    public abstract void MakeSound();
}

class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public string Name { get; set; } 

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} Гав-гав!");
    }
}

class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public string Name { get; set; }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} Гав-гав!");
    }
}






abstract class Shape
{
    public abstract string Name { get;}

    public abstract double GetArea();

    public void Print()
    {
        Console.WriteLine($"{Name}: площадь {GetArea()}");
    }
}

class Circle : Shape
{
    private double rad;
    public override string Name { get; }
    public Circle(double r, string name)
    {
        rad= r;
        Name = name;
    }
    public override double GetArea()
    {
        return 3.14 * rad * rad;
    }
}

class Rectangle : Shape
{
    private double area;
    public override string Name { get; }
    public Rectangle(double a, double b, string name)
    {
        Name = name;
        area = a * b;
    }
    public override double GetArea()
    {
        return area;
    }
}