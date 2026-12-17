
Employee emp = new Employee("John", 100_000);
Developer dev = new Developer("Carl", 100_000);
Manager man = new Manager("Chris", 100_000);

Employee[] workers = { emp, dev, man };

foreach (var worker in workers)
{
    worker.PrintInfo();
}

class Employee
{
    public string Name { get; set; }
    public decimal BaseSalary { get; }

    public Employee(string name, decimal baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    public virtual decimal GetSalary()
    {
        return BaseSalary;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"{Name}, зарплата: {GetSalary()}");
    }
}

class Manager : Employee
{
    public Manager(string name, decimal baseSalary) : base(name, baseSalary)
    {
    }

    public override decimal GetSalary()
    {
        return base.GetSalary()*15/10;
    }
}

class Developer : Employee
{
    public Developer(string name, decimal baseSalary) : base(name, baseSalary)
    {
    }

    public override decimal GetSalary()
    {
        return base.GetSalary() * 12 / 10;
    }
}