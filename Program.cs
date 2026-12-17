using System;
using System.Globalization;
using System.Text;

namespace lab_07_Housing_rent
{
    internal class Program
    {
        // --- 1. ГОЛОВНА СУТНІСТЬ: "Оголошення" (Тема №27) ---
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

        // --- 2. ДРУГА СУТНІСТЬ: Довідник "Райони" ---
        const int DistCapacity = 20;

        static int[] distIds = new int[DistCapacity];
        static string[] distNames = new string[DistCapacity];
        static bool[] distActive = new bool[DistCapacity];

        static int distCount = 0;
        static int nextDistId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== Оренда житла (Лабораторна №12) ===");
                Console.WriteLine("1 - Додати оголошення");
                Console.WriteLine("2 - Показати всі оголошення таблицею");
                Console.WriteLine("3 - Знайти оголошення (адреса / діапазон ціни)");
                Console.WriteLine("4 - Змінити оголошення за номером");
                Console.WriteLine("5 - Видалити оголошення за номером");
                Console.WriteLine("6 - Зведена таблиця (Райони × Місяці, 2D-масив)");
                Console.WriteLine("7 - Довідник районів (перегляд / додати / вимкнути)");
                Console.WriteLine("8 - Заповнити тестовими даними (райони + 6 оголошень)");
                Console.WriteLine("9 - Підсумки (за один прохід, out)");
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
                        ShowPivotTableMenu();
                        Pause();
                        break;
                    case "7":
                        DistrictsMenu();
                        Pause();
                        break;
                    case "8":
                        SeedTestData();
                        Pause();
                        break;
                    case "9":
                        ShowSummary();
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

        // ===================== ДОВІДНИК "РАЙОНИ" =====================
        static string DistrictName(int id)
        {
            for (int i = 0; i < distCount; i++)
            {
                if (distIds[i] == id) return distNames[i];
            }
            return "(невідомий)";
        }

        static int DistrictIndex(int id)
        {
            for (int i = 0; i < distCount; i++)
            {
                if (distIds[i] == id) return i;
            }
            return -1;
        }

        static void DistrictsMenu()
        {
            Console.WriteLine("=== Довідник районів ===");
            Console.WriteLine("1 - Показати всі райони");
            Console.WriteLine("2 - Додати новий район");
            Console.WriteLine("3 - Вимкнути район (замість видалення)");
            Console.Write("Оберіть дію: ");
            string sub = Console.ReadLine() ?? "";
            Console.WriteLine();

            if (sub == "1")
            {
                ShowDistricts(false);
            }
            else if (sub == "2")
            {
                AddDistrict();
            }
            else if (sub == "3")
            {
                DisableDistrict();
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }

        static void ShowDistricts(bool onlyActive)
        {
            if (distCount == 0)
            {
                Console.WriteLine("Довідник районів порожній.");
                return;
            }

            Console.WriteLine($"{"Код",3} | {"Назва району",-22} | {"Статус",-10}");
            Console.WriteLine(new string('-', 42));

            int shown = 0;
            for (int i = 0; i < distCount; i++)
            {
                if (onlyActive && !distActive[i]) continue;

                string status = distActive[i] ? "активний" : "вимкнений";
                Console.WriteLine($"{distIds[i],3} | {distNames[i],-22} | {status,-10}");
                shown++;
            }

            if (shown == 0)
            {
                Console.WriteLine("Немає активних районів.");
            }
        }

        static void AddDistrict()
        {
            if (distCount == DistCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }

            string name = ReadText("Назва району: ");
            for (int i = 0; i < distCount; i++)
            {
                if (distNames[i].ToLower() == name.ToLower())
                {
                    Console.WriteLine("Помилка! Такий район уже є в довіднику.");
                    return;
                }
            }

            distIds[distCount] = nextDistId;
            distNames[distCount] = name;
            distActive[distCount] = true;
            distCount++;
            nextDistId++;

            Console.WriteLine($"Додано район №{distIds[distCount - 1]}: {name}.");
        }

        static void DisableDistrict()
        {
            if (distCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            ShowDistricts(false);
            int id = ReadInt("\nВведіть код району для вимкнення: ", 1, int.MaxValue);
            int idx = DistrictIndex(id);

            if (idx == -1)
            {
                Console.WriteLine($"Району з кодом {id} не знайдено.");
                return;
            }

            if (!distActive[idx])
            {
                Console.WriteLine("Цей район уже вимкнений.");
                return;
            }

            distActive[idx] = false;
            Console.WriteLine($"Район «{distNames[idx]}» вимкнено (існуючі записи зберегли його назву).");
        }

        static int ChooseActiveDistrict()
        {
            Console.WriteLine("\nДоступні активні райони:");
            ShowDistricts(true);

            while (true)
            {
                int id = ReadInt("Оберіть код району: ", 1, int.MaxValue);
                int idx = DistrictIndex(id);
                if (idx != -1 && distActive[idx])
                {
                    return id;
                }
                Console.WriteLine("Помилка! Оберіть існуючий та активний код району зі списку.");
            }
        }

        // ===================== ЗВЕДЕНА ТАБЛИЦЯ (2D-МАСИВ, РІВЕНЬ Б) =====================
        static void ShowPivotTableMenu()
        {
            if (distCount == 0)
            {
                Console.WriteLine("Довідник районів порожній. Спочатку додайте райони (пункт 7 або 8).");
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("Сховище оголошень порожнє. Спочатку додайте записи.");
                return;
            }

            Console.WriteLine("=== Зведена таблиця (Райони × Місяці) ===");
            Console.WriteLine("1 - Кількість оголошень");
            Console.WriteLine("2 - Сума цін оренди (грн)");
            Console.Write("Оберіть режим: ");
            string modeChoice = Console.ReadLine() ?? "";
            Console.WriteLine();

            bool sumPrices = (modeChoice == "2");
            double[,] grid = BuildGrid(sumPrices);
            PrintPivotTable(grid, sumPrices);
        }

        // Побудова сітки (нічого не виводить — тільки рахує і повертає 2D-масив)
        static double[,] BuildGrid(bool sumPrices)
        {
            double[,] grid = new double[distCount, 12];

            for (int k = 0; k < count; k++)
            {
                int row = DistrictIndex(districtIds[k]);
                int col = publishedDates[k].Month - 1; // місяць 1..12 -> індекс 0..11

                if (row >= 0 && col >= 0 && col < 12)
                {
                    grid[row, col] += sumPrices ? prices[k] : 1;
                }
            }

            return grid;
        }

        // Виведення зведеної таблиці з підсумками по рядках, стовпцях і перевіркою збігу
        static void PrintPivotTable(double[,] grid, bool sumPrices)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            string title = sumPrices ? "Сума цін оренди (грн)" : "Кількість оголошень";
            Console.WriteLine($"=== Зведена таблиця: {title} ===");

            // Заголовок стовпців (місяці 1..12 + Разом)
            Console.Write($"{"Район",-16}");
            for (int m = 1; m <= cols; m++)
            {
                Console.Write($"{m,7}");
            }
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 16 + cols * 7 + 10));

            double[] colTotals = new double[cols];
            double sumOfRowTotals = 0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0; // обов'язково всередині зовнішнього циклу!
                Console.Write($"{distNames[i],-16}");

                for (int j = 0; j < cols; j++)
                {
                    double val = grid[i, j];
                    rowTotal += val;
                    colTotals[j] += val;

                    if (sumPrices)
                        Console.Write($"{val,7:F0}");
                    else
                        Console.Write($"{(int)val,7}");
                }

                sumOfRowTotals += rowTotal;
                if (sumPrices)
                    Console.WriteLine($"{rowTotal,10:F0}");
                else
                    Console.WriteLine($"{(int)rowTotal,10}");
            }

            Console.WriteLine(new string('-', 16 + cols * 7 + 10));

            // Підсумковий рядок по стовпцях
            double sumOfColTotals = 0;
            Console.Write($"{"Разом",-16}");
            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                if (sumPrices)
                    Console.Write($"{colTotals[j],7:F0}");
                else
                    Console.Write($"{(int)colTotals[j],7}");
            }

            if (sumPrices)
                Console.WriteLine($"{sumOfColTotals,10:F0}");
            else
                Console.WriteLine($"{(int)sumOfColTotals,10}");

            // Перевірка збігу сум
            Console.WriteLine($"\nПеревірка: сума рядків = {sumOfRowTotals:F0}, сума стовпців = {sumOfColTotals:F0} " +
                              $"(збіг: {(Math.Abs(sumOfRowTotals - sumOfColTotals) < 0.001 ? "ТАК" : "НІ")}).");
        }

        // ===================== ОСНОВНІ ОПЕРАЦІЇ (CRUD) =====================
        static int FindIndexById(int[] idArr, int currentCount, int id)
        {
            for (int i = 0; i < currentCount; i++)
            {
                if (idArr[i] == id) return i;
            }
            return -1;
        }

        static void AddListing()
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене! Видаліть зайві записи.");
                return;
            }

            bool hasActive = false;
            for (int i = 0; i < distCount; i++)
            {
                if (distActive[i]) { hasActive = true; break; }
            }
            if (!hasActive)
            {
                Console.WriteLine("Немає жодного активного району! Спочатку додайте район у довіднику (пункт 7 або 8).");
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
            int districtId = ChooseActiveDistrict();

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

            Console.WriteLine($"\nДодано оголошення №{ids[count - 1]} (район: {DistrictName(districtId)}).");
        }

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
            Console.WriteLine(new string('-', 104));
            Console.WriteLine($"Всього записів: {count}.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine(
                $"{"№",3} | {"Адреса",-22} | {"Кімн.",5} | {"Площа",7} | {"Пов.",4} | {"Ціна (грн)",10} | {"Дата",10} | {"Здано",5} | {"Район",-14}"
            );
            Console.WriteLine(new string('-', 104));
        }

        static void PrintRow(int i)
        {
            string rentedMark = isRented[i] ? "так" : "ні";
            string dName = DistrictName(districtIds[i]);
            Console.WriteLine(
                $"{ids[i],3} | {addresses[i],-22} | {rooms[i],5} | {areas[i],7:F1} | {floors[i],4} | {prices[i],10:F2} | {publishedDates[i]:dd.MM.yyyy} | {rentedMark,5} | {dName,-14}"
            );
        }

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
            string sub = Console.ReadLine() ?? "";
            Console.WriteLine();

            if (sub == "1") SearchByAddress();
            else if (sub == "2") SearchByPriceRange();
            else Console.WriteLine("Невірний вибір.");
        }

        static void SearchByAddress()
        {
            string query = ReadText("Введіть частину адреси для пошуку: ");
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (addresses[i].Contains(query))
                {
                    if (found == 0) PrintTableHeader();
                    PrintRow(i);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"За запитом \"{query}\" нічого не знайдено.");
            else
            {
                Console.WriteLine(new string('-', 104));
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
                    if (found == 0) PrintTableHeader();
                    PrintRow(i);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"У діапазоні {from:F2}–{to:F2} грн нічого не знайдено.");
            else
            {
                Console.WriteLine(new string('-', 104));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void EditListing()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            int id = ReadInt("Введіть номер оголошення для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Оголошення №{id} не знайдено."); return; }

            Console.WriteLine($"\n=== Редагування оголошення №{ids[index]} (Enter — без змін) ===");

            Console.Write($"Адреса [{addresses[index]}]: ");
            string input = Console.ReadLine() ?? "";
            if (input.Trim().Length > 0) addresses[index] = input.Trim();

            Console.Write($"Ціна за місяць [{prices[index]:F2}]: ");
            input = Console.ReadLine() ?? "";
            if (input.Trim().Length > 0 && double.TryParse(input.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double np) && np >= 100 && np <= 100000)
                prices[index] = np;

            Console.WriteLine($"Оголошення №{ids[index]} оновлено.");
        }

        static void DeleteListing(ref int currentCount)
        {
            if (currentCount == 0) { Console.WriteLine("Сховище порожнє."); return; }

            int id = ReadInt("Номер оголошення для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, currentCount, id);
            if (index == -1) { Console.WriteLine($"Оголошення №{id} немає."); return; }

            Console.Write($"Справді видалити оголошення №{id} ({addresses[index]})? (так/ні): ");
            if ((Console.ReadLine() ?? "").Trim().ToLower() != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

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

        static void ShowSummary()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            double sumPrice = prices[0];
            double sumPerSqm = areas[0] > 0 ? prices[0] / areas[0] : 0;
            int validArea = areas[0] > 0 ? 1 : 0;
            double maxPrice = prices[0], minPrice = prices[0];
            int maxId = ids[0], minId = ids[0];

            for (int i = 1; i < count; i++)
            {
                sumPrice += prices[i];
                if (areas[i] > 0) { sumPerSqm += prices[i] / areas[i]; validArea++; }
                if (prices[i] > maxPrice) { maxPrice = prices[i]; maxId = ids[i]; }
                if (prices[i] < minPrice) { minPrice = prices[i]; minId = ids[i]; }
            }

            Console.WriteLine("=== Підсумки по оголошеннях ===");
            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Середня ціна за кв.м: {(validArea > 0 ? sumPerSqm / validArea : 0):F2} грн/кв.м");
            Console.WriteLine($"Найбільша ціна: {maxPrice:F2} грн (оголошення №{maxId})");
            Console.WriteLine($"Найменша ціна: {minPrice:F2} грн (оголошення №{minId})");
            Console.WriteLine($"Середня ціна оренди: {(sumPrice / count):F2} грн");
        }

        static void SeedTestData()
        {
            // Додаємо 4 тестові райони, якщо довідник порожній
            if (distCount == 0)
            {
                string[] sampleDists = { "Центр", "Новий", "Минай", "БАМ" };
                for (int i = 0; i < sampleDists.Length; i++)
                {
                    distIds[distCount] = nextDistId++;
                    distNames[distCount] = sampleDists[i];
                    distActive[distCount] = true;
                    distCount++;
                }
            }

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
                new DateTime(2026, 1, 12),
                new DateTime(2026, 3, 5),
                new DateTime(2026, 5, 19),
                new DateTime(2026, 5, 28),
                new DateTime(2026, 9, 10),
                new DateTime(2026, 12, 14)
            };
            bool[] sampleRented = { false, true, false, false, true, false };
            int[] sampleDistricts = { 1, 1, 3, 2, 4, 2 };

            int added = 0;
            for (int i = 0; i < sampleAddresses.Length; i++)
            {
                if (count == Capacity) break;
                ids[count] = nextId++;
                addresses[count] = sampleAddresses[i];
                rooms[count] = sampleRooms[i];
                areas[count] = sampleAreas[i];
                floors[count] = sampleFloors[i];
                prices[count] = samplePrices[i];
                publishedDates[count] = sampleDates[i];
                isRented[count] = sampleRented[i];
                districtIds[count] = sampleDistricts[i];
                count++;
                added++;
            }

            Console.WriteLine($"Додано районів у довідник: {distCount}. Додано тестових оголошень: {added}. Усього записів: {count}.");
        }

        // Методи введення з валідацією
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length > 0) return input;
                Console.WriteLine("Помилка! Рядок не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine() ?? "", out int v) && v >= min && v <= max) return v;
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }


        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v;
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact(Console.ReadLine() ?? "", "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d)) return d;
                Console.WriteLine("Помилка! Формат: дд.мм.рррр (наприклад, 18.12.2026).");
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