using System;
using System.Text;

namespace lab_07_Housing_rent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int capacity = 100;
            double[] prices = new double[capacity];
            int count = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": RunRentTabulation(); Pause(); break;
                    case "3": ShowDistrictsTable(); Pause(); break;
                    case "4":
                        double newPrice = ReadDouble("Введіть ціну оренди (від 100 до 100000): ", 100, 100000);
                        AddValue(prices, ref count, newPrice, capacity);
                        Console.WriteLine($"Додано! Поточна кількість записів: {count}");
                        Pause();
                        break;
                    case "5":
                        PrintValues(prices, count);
                        Pause();
                        break;
                    case "6":
                        FindMax(prices, count, out double maxPrice, out int maxIndex);
                        if (count > 0)
                            Console.WriteLine($"Найбільша ціна: {maxPrice:F2} грн (номер у таблиці: {maxIndex + 1})");
                        else
                            Console.WriteLine("Масив порожній, максимум не визначено.");
                        Pause();
                        break;
                    case "7":
                        RunExperiment();
                        Pause();
                        break;
                    case "8":
                        if (count == 0)
                        {
                            Console.WriteLine("Масив порожній, немає чого видаляти.");
                        }
                        else
                        {
                            PrintValues(prices, count);
                            int removeNum = ReadInt($"\nВведіть номер елемента для видалення (від 1 до {count}): ", 1, count);
                            RemoveAt(prices, ref count, removeNum - 1);
                            Console.WriteLine($"Елемент №{removeNum} видалено. Залишилось записів: {count}");
                        }
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Оренда житла (Лабораторна №9) ===");
            Console.WriteLine("1 - Довідка (про програму)");
            Console.WriteLine("2 - Таблиця вартості оренди від площі");
            Console.WriteLine("3 - Таблиця цін по районах і кімнатах");
            Console.WriteLine("4 - Додати ціну оренди в масив (ref)");
            Console.WriteLine("5 - Показати таблицю збережених цін");
            Console.WriteLine("6 - Статистика: максимум і його номер (out)");
            Console.WriteLine("7 - Дослід: int за значенням vs масив за посиланням");
            Console.WriteLine("8 - Видалити ціну за номером (RemoveAt)");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка! Введіть коректне число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка! Значення має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка! Введіть ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка! Значення має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }
            values[count] = newValue;
            count++;
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка! Неправильний номер елемента.");
                return;
            }
            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }
            count--;
        }

        static void PrintValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }
            Console.WriteLine($"{"№",4} | {"Ціна оренди (грн)",18}");
            Console.WriteLine(new string('-', 25));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} | {values[i],18:F2}");
            }
        }

        static void FindMax(double[] values, int count, out double maxVal, out int maxIndex)
        {
            if (count == 0)
            {
                maxVal = 0;
                maxIndex = -1;
                return;
            }
            maxVal = values[0];
            maxIndex = 0;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxVal)
                {
                    maxVal = values[i];
                    maxIndex = i;
                }
            }
        }

        static void ChangeIntWithoutRef(int number)
        {
            number = number + 100;
            Console.WriteLine($"  Усередині ChangeIntWithoutRef: number = {number}");
        }

        static void ChangeArrayElement(int[] arr)
        {
            arr[0] = arr[0] + 100;
            Console.WriteLine($"  Усередині ChangeArrayElement: arr[0] = {arr[0]}");
        }


        static void RunExperiment()
        {
            int price = 50;
            Console.WriteLine("=== Дослід 1: Значимий тип (int без ref) ===");
            Console.WriteLine($"До виклику: price = {price}");
            ChangeIntWithoutRef(price);
            Console.WriteLine($"Після виклику: price = {price} (НЕ змінився, бо передалася копія)\n");

            int[] pricesArr = { 50, 70, 90 };
            Console.WriteLine("=== Дослід 2: Посилальний тип (масив) ===");
            Console.WriteLine($"До виклику: pricesArr[0] = {pricesArr[0]}");
            ChangeArrayElement(pricesArr);
            Console.WriteLine($"Після виклику: pricesArr[0] = {pricesArr[0]} (ЗМІНИВСЯ, бо передалася адреса масиву)");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту №27: Оренда житла");
            Console.WriteLine("Сутності: Користувач, Оголошення, Район (довідник)");
            Console.WriteLine("Головна сутність: Оголошення");
            Console.WriteLine("Поля запису:");
            Console.WriteLine(" - int код");
            Console.WriteLine(" - string адреса");
            Console.WriteLine(" - int кількість кімнат");
            Console.WriteLine(" - double площа");
            Console.WriteLine(" - int поверх");
            Console.WriteLine(" - double ціна за місяць");
            Console.WriteLine(" - DateTime дата публікації");
            Console.WriteLine(" - bool чи здано");
            Console.WriteLine(" - int код району (з довідника)");
            Console.WriteLine("Підсумкова величина: середня ціна за квадратний метр по районах.");
        }

        static double CalculateMonthlyRent(double area, double pricePerSqM)
        {
            return area * pricePerSqM;
        }

        static void RunRentTabulation()
        {
            double from = ReadDouble("Початкова площа (кв.м, від 10 до 200): ", 10.0, 200.0);
            double to = ReadDouble($"Кінцева площа (кв.м, від {from} до 300): ", from, 300.0);
            double step = ReadDouble("Крок (від 1 до 50): ", 1.0, 50.0);
            Console.WriteLine();
            ShowRentTabulation(from, to, step);
        }

        static void ShowRentTabulation(double from, double to, double step)
        {
            Console.WriteLine("=== Розрахунок орієнтовної оренди від площі ===");
            Console.WriteLine($"{"Площа (кв.м)",12} | {"Міс. ціна",12} | {"Річна ціна",14}");
            Console.WriteLine(new string('-', 44));
            double pricePerSqM = 280.0;
            for (double area = from; area <= to + 1e-9; area += step)
            {
                double monthly = CalculateMonthlyRent(area, pricePerSqM);
                double yearly = monthly * 12;
                Console.WriteLine($"{area,12:F2} | {monthly,12:F2} | {yearly,14:F2}");
            }
        }

        static void ShowDistrictsTable()
        {
            int rows = ReadInt("Введіть кількість районів (від 1 до 15): ", 1, 15);
            int cols = ReadInt("Введіть кількість варіантів кімнатності (від 1 до 10): ", 1, 10);
            Console.WriteLine("\n=== Зведена таблиця оголошень (Райони / Кімнати) ===");
            int[] colTotals = new int[cols];
            int grandTotal = 0;

            Console.Write($"{"Район\\Кімн.",12}");
            for (int c = 1; c <= cols; c++)
                Console.Write($"{(c + "-кімн."),9}");
            Console.WriteLine($"{"Всього",10}");

            for (int r = 1; r <= rows; r++)
            {
                int rowTotal = 0;
                Console.Write($"{("Район " + r),12}");
                for (int c = 1; c <= cols; c++)
                {
                    int adsCount = r + c;
                    rowTotal += adsCount;
                    colTotals[c - 1] += adsCount;
                    Console.Write($"{adsCount,9}");
                }
                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,10}");
            }

            Console.Write($"{"Разом",12}");
            for (int c = 0; c < cols; c++)
                Console.Write($"{colTotals[c],9}");
            Console.WriteLine($"{grandTotal,10}");
        }
    }
}