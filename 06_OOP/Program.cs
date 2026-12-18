namespace _06_OOP
{

    using System;
    using System.Globalization;

    class Worker
    {
        private string surname;
        private int age;
        private double salary;
        private DateTime hireDate;

        public string Surname
        {
            get { return surname; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains(" "))
                    throw new FormatException("Неправильний формат прізвища та ініціалів!");

                surname = value;
            }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 18 || value > 100)
                    throw new ArgumentException("Вік повинен бути від 18 до 100 років!");

                age = value;
            }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Зарплата повинна бути більшою за 0!");

                salary = value;
            }
        }

        public DateTime HireDate
        {
            get { return hireDate; }
            set
            {
                if (value > DateTime.Today || value.Year < 1950)
                    throw new ArgumentException("Неправильна дата прийняття на роботу!");

                hireDate = value;
            }
        }

        public void Show()
        {
            Console.WriteLine($"Прізвище: {Surname}");
            Console.WriteLine($"Вік: {Age}");
            Console.WriteLine($"Зарплата: {Salary:F2}");
            Console.WriteLine($"Дата прийняття: {HireDate:dd.MM.yyyy}");
            Console.WriteLine();
        }

        public int GetExperience()
        {
            int experience = DateTime.Today.Year - HireDate.Year;

            if (HireDate.Date > DateTime.Today.AddYears(-experience))
                experience--;

            return experience;
        }
    }

    class Program
    {
        static void Main()
        {
            Worker[] workers = new Worker[5];

            Console.WriteLine("ВВЕДЕННЯ ДАНИХ ПРАЦІВНИКІВ");
            Console.WriteLine();

            for (int i = 0; i < workers.Length; i++)
            {
                workers[i] = new Worker();

                while (true)
                {
                    try
                    {
                        Console.WriteLine($"Працівник {i + 1}");

                        Console.Write("Прізвище та ініціали: ");
                        workers[i].Surname = Console.ReadLine();

                        Console.Write("Вік: ");
                        workers[i].Age = int.Parse(Console.ReadLine());

                        Console.Write("Зарплата: ");
                        workers[i].Salary = double.Parse(Console.ReadLine());

                        Console.Write("Дата прийняття на роботу (дд.мм.рррр): ");
                        workers[i].HireDate = DateTime.ParseExact(
                            Console.ReadLine(),
                            "dd.MM.yyyy",
                            CultureInfo.InvariantCulture
                        );

                        if (i > 0 && string.Compare(
                            workers[i - 1].Surname,
                            workers[i].Surname,
                            StringComparison.CurrentCultureIgnoreCase) > 0)
                        {
                            throw new ArgumentException(
                                "Працівники повинні бути впорядковані за алфавітом!");
                        }

                        Console.WriteLine();
                        break;
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine("Помилка формату: " + ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine("Помилка: " + ex.Message);
                    }

                    Console.WriteLine("Спробуйте ввести дані ще раз.");
                    Console.WriteLine();
                }
            }

            Console.Write("Введіть мінімальний стаж роботи (років): ");

            int years = int.Parse(Console.ReadLine());

            Console.WriteLine();
            Console.WriteLine($"ПРАЦІВНИКИ ЗІ СТАЖЕМ БІЛЬШЕ {years} РОКІВ:");

            bool found = false;

            foreach (Worker worker in workers)
            {
                if (worker.GetExperience() > years)
                {
                    Console.WriteLine(worker.Surname);
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("Таких працівників не знайдено.");
        }
    }

}
