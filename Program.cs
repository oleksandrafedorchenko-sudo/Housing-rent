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

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Оренда житла ===");
                Console.WriteLine("1 - Довідка (про програму)");
                Console.WriteLine("2 - Таблиця вартості оренди від площі (табулювання)");
                Console.WriteLine("3 - Таблиця цін по районах і кімнатах (вкладені цикли)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowRentTabulation();
                        Pause();
                        break;
                    case "3":
                        ShowDistrictsTable();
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

        // Пауза перед поверненням у меню
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Пункт 1: Довідка (Рівень А)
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

        // Пункт 2: Табулювання функції (Рівень А)
        // Залежність місячної вартості оренди від площі квартири
        static void ShowRentTabulation()
        {
            Console.WriteLine("=== Розрахунок орієнтовної оренди від площі ===");
            Console.WriteLine($"{"Площа (кв.м)",12} | {"Міс. ціна",12} | {"Річна ціна",14}");
            Console.WriteLine(new string('-', 44));

            double from = 30.0;
            double to = 70.0;
            double step = 5.0; // 9 рядків (від 30 до 70 кв.м)
            double pricePerSqM = 280.0; // умовна ціна за 1 кв.м (грн)

            for (double area = from; area <= to + 1e-9; area += step)
            {
                double monthly = area * pricePerSqM;
                double yearly = monthly * 12;
                Console.WriteLine($"{area,12:F2} | {monthly,12:F2} | {yearly,14:F2}");
            }
        }

        // Пункт 3: Таблиця з двома входами (Рівень А + Б)
        // Кількість оголошень за районами (рядки) та кількістю кімнат (стовпці)
        static void ShowDistrictsTable()
        {
            Console.Write("Введіть кількість районів (рядків): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка! Кількість районів має бути додатним цілим числом.");
                return;
            }

            Console.Write("Введіть кількість варіантів кімнатності (стовпців): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка! Кількість стовпців має бути додатним цілим числом.");
                return;
            }

            Console.WriteLine("\n=== Зведена таблиця оголошень (Райони / Кімнати) ===");

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            // Шапка таблиці
            Console.Write($"{"Район\\Кімн.",12}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{(c + "-кімн."),9}");
            }
            Console.WriteLine($"{"Всього",10}");

            // Тіло таблиці (вкладені цикли)
            for (int r = 1; r <= rows; r++)
            {
                int rowTotal = 0;
                Console.Write($"{("Район " + r),12}");

                for (int c = 1; c <= cols; c++)
                {
                    int adsCount = r + c; // умовна кількість оголошень
                    rowTotal += adsCount;
                    colTotals[c - 1] += adsCount;
                    Console.Write($"{adsCount,9}");
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,10}");
            }

            // Рядок підсумків по стовпцях (Рівень Б)
            Console.Write($"{"Разом",12}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colTotals[c],9}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }
    }
}