using System;
using System.Globalization;
using System.Text;

namespace lab_07_Housing_rent
{
    internal class Program
    {
        // Паралельні масиви для головної сутності "Оголошення" (Тема №27)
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
                Console.WriteLine("=== Оренда житла (Лабораторна №11) ===");
                Console.WriteLine("1 - Додати оголошення");
                Console.WriteLine("2 - Показати всі оголошення таблицею");
                Console.WriteLine("3 - Знайти оголошення (за адресою або діапазоном ціни)");
                Console.WriteLine("4 - Змінити оголошення за номером");
                Console.WriteLine("5 - Видалити оголошення за номером");
                Console.WriteLine("6 - Підсумки (за один прохід, out)");
                Console.WriteLine("7 - Заповнити тестовими даними (6 записів)");
                Console.WriteLine("8 - Довідка (про програму)");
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
                        SearchListingsMenu();
                        Pause();
                        break;
                    case "4":
                        EditListing();
                        Pause();
                        break;
                    case "5":
                        DeleteListing(ref count);
                        Pause();
                        break;
                    case "6":
                        ShowSummary();
                        Pause();
                        break;
                    case "7":
                        SeedTestData();
                        Pause();
                        break;
                    case "8":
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

        // Лінійний пошук індексу за кодом оголошення (повертає -1, якщо не знайдено)
        static int FindIndexById(int[] idArr, int currentCount, int id)
        {
            for (int i = 0; i < currentCount; i++)
            {
                if (idArr[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        // 1. Додавання запису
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

        // 2. Виведення всіх записів таблицею
        static void ShowAllListings()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintRow(i);
            }
            Console.WriteLine(new string('-', 95));
            Console.WriteLine($"Всього записів: {count}.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine(
                $"{"№",3} | {"Адреса",-22} | {"Кімн.",5} | {"Площа",7} | {"Пов.",4} | {"Ціна (грн)",10} | {"Дата",10} | {"Здано",5} | {"Район",5}"
            );
            Console.WriteLine(new string('-', 95));
        }

        static void PrintRow(int i)
        {
            string rentedMark = isRented[i] ? "так" : "ні";
            Console.WriteLine(
                $"{ids[i],3} | {addresses[i],-22} | {rooms[i],5} | {areas[i],7:F1} | {floors[i],4} | {prices[i],10:F2} | {publishedDates[i]:dd.MM.yyyy} | {rentedMark,5} | {districtIds[i],5}"
            );
        }

        // 3. Меню пошуку (Рівень А: за частиною тексту + за діапазоном)
        static void SearchListingsMenu()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Нічого шукати.");
                return;
            }

            Console.WriteLine("=== Пошук оголошень ===");
            Console.WriteLine("1 - За частиною адреси");
            Console.WriteLine("2 - За діапазоном ціни (від / до)");
            Console.Write("Оберіть тип пошуку: ");
            string subChoice = Console.ReadLine() ?? "";
            Console.WriteLine();

            if (subChoice == "1")
            {
                SearchByAddress();
            }
            else if (subChoice == "2")
            {
                SearchByPriceRange();
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }

        static void SearchByAddress()
        {
            string query = ReadText("Введіть частину адреси для пошуку: ");
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (addresses[i].Contains(query))
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintRow(i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"За запитом \"{query}\" нічого не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 95));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void SearchByPriceRange()
        {
            double from = ReadDouble("Мінімальна ціна (від): ", 0, 1000000);
            double to = ReadDouble("Максимальна ціна (до): ", 0, 1000000);

            if (from > to)
            {
                Console.WriteLine("Помилка! Нижня межа не може бути більшою за верхню.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintRow(i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"У діапазоні від {from:F2} до {to:F2} грн нічого не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 95));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        // 4. Зміна запису за номером (порожній Enter залишає без змін)
        static void EditListing()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть номер оголошення для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Оголошення №{id} не знайдено.");
                return;
            }

            Console.WriteLine($"\n=== Редагування оголошення №{ids[index]} (Enter — залишити без змін) ===");

            // Адреса
            Console.Write($"Адреса [{addresses[index]}]: ");
            string input = Console.ReadLine() ?? "";
            if (input.Trim().Length > 0)
            {
                addresses[index] = input.Trim();
            }

            // Кількість кімнат
            Console.Write($"Кількість кімнат [{rooms[index]}]: ");
            input = Console.ReadLine() ?? "";
            if (input.Trim().Length > 0)
            {
                if (int.TryParse(input, out int newRooms) && newRooms >= 1 && newRooms <= 10)
                    rooms[index] = newRooms;
                else
                    Console.WriteLine("Некоректне значення, залишено попереднє.");
            }

            // Площа
            Console.Write($"Площа [{areas[index]:F1}]: ");
            input = Console.ReadLine() ?? "";
            if (input.Trim().Length > 0)
            {
                if (double.TryParse(input.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double newArea)
                    && newArea >= 10 && newArea <= 500)
                    areas[index] = newArea;
                else
                    Console.WriteLine("Некоректне значення, залишено попереднє.");
            }

            // Поверх
            Console.Write($"Поверх [{floors[index]}]: ");
            input = Console.ReadLine() ?? "";
            if (input.Trim().Length > 0)
            {
                if (int.TryParse(input, out int newFloor) && newFloor >= 1 && newFloor <= 30)
                    floors[index] = newFloor;
                else
                    Console.WriteLine("Некоректне значення, залишено попереднє.");
            }

            // Ціна
            Console.Write($"Ціна за місяць [{prices[index]:F2}]: ");
            input = Console.ReadLine() ?? "";
            if (input.Trim().Length > 0)
            {
                if (double.TryParse(input.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double newPrice)
                    && newPrice >= 100 && newPrice <= 100000)
                    prices[index] = newPrice;
                else
                    Console.WriteLine("Некоректне значення, залишено попереднє.");
            }

            // Дата
            Console.Write($"Дата публікації [{publishedDates[index]:dd.MM.yyyy}]: ");
            input = Console.ReadLine() ?? "";
            if (input.Trim().Length > 0)
            {
                if (DateTime.TryParseExact(input.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDate))
                    publishedDates[index] = newDate;
                else
                    Console.WriteLine("Некоректний формат дати, залишено попереднє значення.");
            }

            // Чи здано
            string curRented = isRented[index] ? "так" : "ні";
            Console.Write($"Чи здано в оренду [{curRented}] (так/ні): ");
            input = (Console.ReadLine() ?? "").Trim().ToLower();
            if (input.Length > 0)
            {
                if (input == "так") isRented[index] = true;
                else if (input == "ні") isRented[index] = false;
                else Console.WriteLine("Некоректне значення, залишено попереднє.");
            }

            // Код району
            Console.Write($"Код району [{districtIds[index]}] (1-5): ");
            input = Console.ReadLine() ?? "";
            if (input.Trim().Length > 0)
            {
                if (int.TryParse(input, out int newDist) && newDist >= 1 && newDist <= 5)
                    districtIds[index] = newDist;
                else
                    Console.WriteLine("Некоректне значення, залишено попереднє.");
            }

            Console.WriteLine($"\nОголошення №{ids[index]} оновлено.");
        }

        // 5. Видалення зі зсувом усіх паралельних масивів
        static void DeleteListing(ref int currentCount)
        {
            if (currentCount == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер оголошення для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, currentCount, id);

            if (index == -1)
            {
                Console.WriteLine($"Оголошення №{id} немає.");
                return;
            }

            Console.Write($"Справді видалити оголошення №{id} ({addresses[index]})? (так/ні): ");
            string confirm = (Console.ReadLine() ?? "").Trim().ToLower();
            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            // Зсув усіх 9 паралельних масивів уліво (цикл до currentCount - 1)
            for (int i = index; i < currentCount - 1; i++)
            {
                ids[i] = ids[i + 1];
                addresses[i] = addresses[i + 1];
                rooms[i] = rooms[i + 1];
                areas[i] = areas[i + 1];
                floors[i] = floors[i + 1];
                prices[i] = prices[i + 1];
                publishedDates[i] = publishedDates[i + 1];
                isRented[i] = isRented[i + 1];
                districtIds[i] = districtIds[i + 1];
            }

            currentCount--;
            Console.WriteLine($"Оголошення №{id} видалено. Лишилося записів: {currentCount}.");
        }

        // 6. Рівень Б: виведення підсумків
        static void ShowSummary()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Неможливо обчислити підсумки.");
                return;
            }

            CalculateSummary(
                ids, prices, areas, count,
                out int totalCount,
                out double avgPricePerSqm,
                out double maxPrice, out int maxId,
                out double minPrice, out int minId,
                out double avgPrice
            );

            Console.WriteLine("=== Підсумки по оголошеннях ===");
            Console.WriteLine($"Кількість записів: {totalCount}");
            Console.WriteLine($"Середня ціна за квадратний метр: {avgPricePerSqm:F2} грн/кв.м");
            Console.WriteLine($"Найбільша ціна оренди: {maxPrice:F2} грн (оголошення №{maxId})");
            Console.WriteLine($"Найменша ціна оренди: {minPrice:F2} грн (оголошення №{minId})");
            Console.WriteLine($"Середня ціна оренди: {avgPrice:F2} грн");
        }

        // Рівень Б: усе рахується за ОДИН прохід циклу і повертається через out-параметри
        static void CalculateSummary(
            int[] idArr, double[] priceArr, double[] areaArr, int currentCount,
            out int totalCount,
            out double avgPricePerSqm,
            out double maxPrice, out int maxId,
            out double minPrice, out int minId,
            out double avgPrice)
        {
            totalCount = currentCount;
            if (currentCount == 0)
            {
                avgPricePerSqm = 0;
                maxPrice = 0;
                maxId = -1;
                minPrice = 0;
                minId = -1;
                avgPrice = 0;
                return;
            }

            double sumPrice = priceArr[0];
            double sumPerSqm = areaArr[0] > 0 ? priceArr[0] / areaArr[0] : 0;
            int validAreaCount = areaArr[0] > 0 ? 1 : 0;

            maxPrice = priceArr[0];
            maxId = idArr[0];
            minPrice = priceArr[0];
            minId = idArr[0];

            for (int i = 1; i < currentCount; i++)
            {
                sumPrice += priceArr[i];

                if (areaArr[i] > 0)
                {
                    sumPerSqm += priceArr[i] / areaArr[i];
                    validAreaCount++;
                }

                if (priceArr[i] > maxPrice)
                {
                    maxPrice = priceArr[i];
                    maxId = idArr[i];
                }

                if (priceArr[i] < minPrice)
                {
                    minPrice = priceArr[i];
                    minId = idArr[i];
                }
            }

            avgPrice = sumPrice / currentCount;
            avgPricePerSqm = validAreaCount > 0 ? sumPerSqm / validAreaCount : 0;
        }

        // 7. Заповнення 6 готовими записами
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

        // 8. Довідка
        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту №27: Оренда житла");
            Console.WriteLine("Сутності: Користувач, Оголошення, Район (довідник)");
            Console.WriteLine("Головна сутність: Оголошення");
            Console.WriteLine("Поля запису: код, адреса, кімнати, площа, поверх, ціна, дата, чи здано, код району.");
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