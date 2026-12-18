
Character[] characters = { new Archer("Mike", 70), new Warrior("Alex", 90), new Mage("Ken", 60) };
Character boss = new Boss("TUMBA", 100);

int rounds = 0;

while (boss.Health > 0)
{
    foreach (var character in characters)
    {
        if (boss.Health <= 0) break;
        int damage = character.Attack();
        Console.WriteLine($"Герой {character.Name} атакует!");
        boss.Health -= damage;
        Console.WriteLine($"Герой нанёс {damage} единиц урона {boss.Name}!");
        Console.WriteLine($"У {boss.Name} осталось {boss.Health} единиц здоровья");
        Console.WriteLine();
    }
    rounds++;
}

Console.WriteLine($"{boss.Name} побеждён!!!");
Console.WriteLine($"Потребовалось {rounds} раундов");

class Character
{

    public int Health { get; set; }
    public string Name { get; set; }

    public Character(string name, int health)
    {
        Name = name;
        Health = health;
    }

    public virtual int Attack()
    {
        return 10;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {Name}, Здоровье: {Health}");
    }
}

class Warrior : Character
{
    public Warrior(string name, int health) : base(name, health)
    {
    }

    public override int Attack()
    {
        return 15;
    }
}

class Mage : Character
{
    public Mage(string name, int health) : base(name, health)
    {
    }

    public override int Attack()
    {
        return 20;
    }
}

class Archer : Character
{
    public Archer(string name, int health) : base(name, health)
    {
    }

    public override int Attack()
    {
        return 12;
    }
}

class Boss : Character
{
    public Boss(string name, int health) : base(name, health)
    { }
}
