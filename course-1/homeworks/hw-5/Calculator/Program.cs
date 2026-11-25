


//Calculator.Main();


var phone = new Phone {Model = "Samsung Galaxy"} ;

phone.Charge(30);
Console.WriteLine($"Заряд: {phone.Battery}%");

phone.Use(10);
Console.WriteLine($"Заряд: {phone.Battery}%");


class Calculator
{
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static int Substract(int a, int b)
    {
        return a - b;
    }

    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    public static int Divide(int a, int b)
    {
        return a / b;
    }

    static public void Main()
    {
        while (true) {
            Console.Write("Введите выражение (или exit): ");
            string s = Console.ReadLine().ToString();
            if (s == "exit")
            {
                Console.WriteLine("Программа завершена");
                break;
            }

            string[] arr = s.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            int a = int.Parse(arr[0]);
            int b = int.Parse(arr[2]);

            switch (arr[1])
            {
                case "+":
                    Console.WriteLine($"Результат: {Add(a,b)}");
                    break;
                case "-":
                    Console.WriteLine($"Результат: {Substract(a, b)}");
                    break;
                case "*":
                    Console.WriteLine($"Результат: {Multiply(a, b)}");
                    break;
                case "/":
                    Console.WriteLine($"Результат: {Divide(a, b)}");
                    break;
            }
            Console.WriteLine("Нажмите любую клавишу");
            Console.ReadLine();
            Console.Clear();
        }
    }
}



public class Phone
{
    public string Model { get; set; }

    public int Battery { get; private set; }

    public void Charge(int amount)
    {
        Battery = Math.Min(100, Battery + amount);
    }


    public void Use(int amount)
    {
        Battery = Math.Max(0, Battery - amount);
    }

}




