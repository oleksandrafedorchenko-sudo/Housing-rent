using System;
using System.Globalization;
using System.Text;

namespace lab_07_Housing_rent
{
    internal class Program
    {
        // 1. Паралельні масиви для головної сутності "Оголошення" (Тема №27)
        const int Capacity = 100;

        static int[] ids = new int[Capacity];
        static string[] addresses = new string[Capacity];
        static int[] rooms = new int[Capacity];
        static double[] areas = new double[Capacity];
        static int[] floors = new int[Capacity];
        static double[] prices = new double[Capacity];
        static DateTime[] publishedDates = new DateTime[Capacity];
        static bool[] isRented = new bool[Capacity];
        static int[] districtIds = new int[Capacity];

        static int count = 0;
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== Оренда житла (Лабораторна №10) ===");
                Console.WriteLine("1 - Додати оголошення");
                Console.WriteLine("2 - Показати всі оголошення таблицею");
                Console.WriteLine("3 - Заповнити тестовими даними (6 записів)");
                Console.WriteLine("4 - Довідка (про програму)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddListing();
                        Pause();
                        break;
                    case "2":
                        ShowAllListings();
                        Pause();
                        break;
                    case "3":
                        SeedTestData();
                        Pause();
                        break;
                    case "4":
                        ShowAbout();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Додавання запису (збір у локальні змінні -> запис у масиви)
        static void AddListing()
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене! Видаліть зайві записи.");
                return;
            }

            Console.WriteLine("=== Додавання нового оголошення ===");
            string address = ReadText("Адреса: ");
            int roomCount = ReadInt("Кількість кімнат (1-10): ", 1, 10);
            double area = ReadDouble("Площа (кв.м, 10-500): ", 10, 500);
            int floor = ReadInt("Поверх (1-30): ", 1, 30);
            double price = ReadDouble("Ціна за місяць (грн, 100-100000): ", 100, 100000);
            DateTime date = ReadDate("Дата публікації (дд.мм.рррр): ");
            bool rented = ReadBool("Чи здано в оренду? (так/ні): ");
            int districtId = ReadInt("Код району (1-5): ", 1, 5);

            // Запис усіх полів під одним індексом count
            ids[count] = nextId;
            addresses[count] = address;
            rooms[count] = roomCount;
            areas[count] = area;
            floors[count] = floor;
            prices[count] = price;
            publishedDates[count] = date;
            isRented[count] = rented;
            districtIds[count] = districtId;

            count++;
            nextId++;

            Console.WriteLine($"\nДодано оголошення №{ids[count - 1]}.");
        }

        // Виведення всіх записів таблицею + підсумкова величина (Рівень Б)
        static void ShowAllListings()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine(
                $"{"№",3} | {"Адреса",-22} | {"Кімн.",5} | {"Площа",7} | {"Пов.",4} | {"Ціна (грн)",10} | {"Дата",10} | {"Здано",5} | {"Район",5}"
            );
            Console.WriteLine(new string('-', 95));

            for (int i = 0; i < count; i++)
            {
                string rentedMark = isRented[i] ? "так" : "ні";
                Console.WriteLine(
                    $"{ids[i],3} | {addresses[i],-22} | {rooms[i],5} | {areas[i],7:F1} | {floors[i],4} | {prices[i],10:F2} | {publishedDates[i]:dd.MM.yyyy} | {rentedMark,5} | {districtIds[i],5}"
                );
            }

            Console.WriteLine(new string('-', 95));
            Console.WriteLine($"Всього записів: {count}.");

            // Рівень Б: підсумкова величина (середня ціна за 1 кв.м)
            double avgPricePerSqm = CalculateAveragePricePerSqm(prices, areas, count);
            Console.WriteLine($"Середня ціна за квадратний метр: {avgPricePerSqm:F2} грн/кв.м");

            // Середня ціна за кв.м по районах
            Console.WriteLine("\nСередня ціна за кв.м по районах:");
            for (int d = 1; d <= 5; d++)
            {
                double districtAvg = CalculateDistrictAveragePricePerSqm(prices, areas, districtIds, count, d);
                if (districtAvg > 0)
                {
                    Console.WriteLine($"  Район {d}: {districtAvg:F2} грн/кв.м");
                }
            }
        }

        // Рівень Б: окремий метод підрахунку загальної середньої ціни за кв.м (нічого не виводить!)
        static double CalculateAveragePricePerSqm(double[] priceArr, double[] areaArr, int currentCount)
        {
            if (currentCount == 0)
                return 0;

            double sum = 0;
            int validCount = 0;

            for (int i = 0; i < currentCount; i++)
            {
                if (areaArr[i] > 0)
                {
                    sum += priceArr[i] / areaArr[i];
                    validCount++;
                }
            }

            return validCount > 0 ? sum / validCount : 0;
        }

        // Рівень Б: окремий метод підрахунку середньої ціни за кв.м для конкретного району
        static double CalculateDistrictAveragePricePerSqm(double[] priceArr, double[] areaArr, int[] distArr, int currentCount, int districtCode)
        {
            if (currentCount == 0)
                return 0;

            double sum = 0;
            int distCount = 0;

            for (int i = 0; i < currentCount; i++)
            {
                if (distArr[i] == districtCode && areaArr[i] > 0)
                {
                    sum += priceArr[i] / areaArr[i];
                    distCount++;
                }
            }

            return distCount > 0 ? sum / distCount : 0;
        }

        // Заповнення 6 готовими записами без запитань
        static void SeedTestData()
        {
            string[] sampleAddresses = {
                "вул. Свободи, 12",
                "вул. Корзо, 5",
                "вул. Минайська, 34",
                "вул. Капушанська, 78",
                "вул. Заньковецької, 9",
                "вул. Грушевського, 41"
            };
            int[] sampleRooms = { 1, 2, 3, 2, 1, 4 };
            double[] sampleAreas = { 38.5, 56.0, 74.2, 52.0, 35.0, 96.5 };
            int[] sampleFloors = { 3, 2, 5, 4, 1, 7 };
            double[] samplePrices = { 9500, 14000, 18500, 12500, 8800, 24000 };
            DateTime[] sampleDates = {
                new DateTime(2026, 12, 1),
                new DateTime(2026, 12, 3),
                new DateTime(2026, 12, 5),
                new DateTime(2026, 12, 8),
                new DateTime(2026, 12, 10),
                new DateTime(2026, 12, 12)
            };
            bool[] sampleRented = { false, true, false, false, true, false };
            int[] sampleDistricts = { 1, 2, 3, 1, 2, 4 };

            int added = 0;
            for (int i = 0; i < sampleAddresses.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене, додано не всі тестові записи.");
                    break;
                }

                ids[count] = nextId;
                addresses[count] = sampleAddresses[i];
                rooms[count] = sampleRooms[i];
                areas[count] = sampleAreas[i];
                floors[count] = sampleFloors[i];
                prices[count] = samplePrices[i];
                publishedDates[count] = sampleDates[i];
                isRented[count] = sampleRented[i];
                districtIds[count] = sampleDistricts[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього в сховищі: {count}.");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту №27: Оренда житла");
            Console.WriteLine("Сутності: Користувач, Оголошення, Район (довідник)");
            Console.WriteLine("Головна сутність: Оголошення");
            Console.WriteLine("Поля запису:");
            Console.WriteLine("- int код");
            Console.WriteLine("- string адреса");
            Console.WriteLine("- int кількість кімнат");
            Console.WriteLine("- double площа");
            Console.WriteLine("- int поверх");
            Console.WriteLine("- double ціна за місяць");
            Console.WriteLine("- DateTime дата публікації");
            Console.WriteLine("- bool чи здано");
            Console.WriteLine("- int код району (з довідника)");
            Console.WriteLine("Підсумкова величина: середня ціна за квадратний метр по районах.");
        }


        // Методи збирання та перевірки даних
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length > 0)
                    return input;

                Console.WriteLine("Помилка! Рядок не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    return date;

                Console.WriteLine("Помилка! Введіть дату у форматі дд.мм.рррр (наприклад, 18.12.2026).");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLower();
                if (input == "так") return true;
                if (input == "ні") return false;

                Console.WriteLine("Помилка! Введіть 'так' або 'ні'.");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
        }
    }
}