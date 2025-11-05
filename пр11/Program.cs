using System;

namespace AllTasks
{
   

    // АБСТРАКЦИЯ
    public abstract class Animal
    {
        public string Name { get; set; }
        public abstract void MakeSound();
        public void Sleep()
        {
            Console.WriteLine($"{Name} спит");
        }
    }

    // НАСЛЕДОВАНИЕ
    public class Dog : Animal
    {
        public Dog(string name) { Name = name; }
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} гавкает");
        }
    }

    public class Cat : Animal
    {
        public Cat(string name) { Name = name; }
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} мяукает");
        }
    }

    // ИНКАПСУЛЯЦИЯ
    public class BankAccount
    {
        private decimal _balance;
        private string _owner;

        public BankAccount(string owner, decimal initialBalance)
        {
            _owner = owner;
            _balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0) _balance += amount;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= _balance)
            {
                _balance -= amount;
                return true;
            }
            return false;
        }

        public decimal Balance => _balance;
    }

    // ПОЛИМОРФИЗМ
    public class AnimalZoo
    {
        public void MakeAllAnimalsSound(Animal[] animals)
        {
            foreach (var animal in animals)
            {
                animal.MakeSound();
            }
        }
    }

  

    // ПЕРЕГРУЗКА МЕТОДОВ
    public class Calculator
    {
        public int Add(int a, int b) { return a + b; }
        public double Add(double a, double b) { return a + b; }
        public string Add(string a, string b) { return a + b; }
    }

    // ПЕРЕГРУЗКА ОПЕРАТОРОВ
    public class Vector
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Vector(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static Vector operator +(Vector v1, Vector v2)
        {
            return new Vector(v1.X + v2.X, v1.Y + v2.Y);
        }
    }

    // ПРЕОБРАЗОВАНИЕ ТИПОВ
    public class Meter
    {
        public double Value { get; set; }

        public Meter(double value) { Value = value; }

        public static implicit operator Meter(double value)
        {
            return new Meter(value);
        }

        public static explicit operator double(Meter meter)
        {
            return meter.Value;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
          
            BankAccount account = new BankAccount("Иван", 1000);
            account.Deposit(500);
            account.Withdraw(300);
            Console.WriteLine($"Баланс: {account.Balance}");

         
            Animal dog = new Dog("Шарик");
            Animal cat = new Cat("Мурка");
            dog.MakeSound();
            cat.MakeSound();

            Animal[] animals = { new Dog("Бобик"), new Cat("Васька") };
            AnimalZoo zoo = new AnimalZoo();
            Console.WriteLine("Все животные в зоопарке:");
            zoo.MakeAllAnimalsSound(animals);



            Console.WriteLine("ПЕРЕГРУЗКА МЕТОДОВ:");
            Calculator calc = new Calculator();
            Console.WriteLine($"5 + 3 = {calc.Add(5, 3)}");
            Console.WriteLine($"2.5 + 3.7 = {calc.Add(2.5, 3.7)}");
            Console.WriteLine($"Hello + World = {calc.Add("Hello", "World")}");

            Console.WriteLine("\nПЕРЕГРУЗКА ОПЕРАТОРОВ:");
            Vector v1 = new Vector(1, 2);
            Vector v2 = new Vector(3, 4);
            Vector v3 = v1 + v2;
            Console.WriteLine($"({v1.X},{v1.Y}) + ({v2.X},{v2.Y}) = ({v3.X},{v3.Y})");

            Console.WriteLine("\nПРЕОБРАЗОВАНИЕ ТИПОВ:");
            Meter m = 5.5;
            double d = (double)m;
            Console.WriteLine($"Meter: {m.Value}, Double: {d}");

            // РЕШЕНИЕ УРАВНЕНИЯ
          

            Console.Write("Введите a: ");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите b: ");
            double b = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите c: ");
            double c = Convert.ToDouble(Console.ReadLine());

            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0) Console.WriteLine("x - любое число");
                    else Console.WriteLine("Нет решения");
                }
                else
                {
                    double x1 = -c / b;
                    Console.WriteLine($"x = {x1:F2}");
                }
            }
            else
            {
                double D = b * b - 4 * a * c;
                if (D > 0)
                {
                    double x1 = (-b + Math.Sqrt(D)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(D)) / (2 * a);
                    Console.WriteLine($"x1 = {x1:F2}, x2 = {x2:F2}");
                }
                else if (D == 0)
                {
                    double x1 = -b / (2 * a);
                    Console.WriteLine($"x = {x1:F2}");
                }
                else Console.WriteLine("Нет действительных корней");
            }

            Console.ReadLine();
        }
    }
}