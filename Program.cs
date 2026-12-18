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

        // --- 3. ТРЕТЯ СУТНІСТЬ: "Користувачі" (ЛАБ. №14) ---
        const int UserCapacity = 20;

        static int[] userIds = new int[UserCapacity];
        static string[] logins = new string[UserCapacity];
        static int[] hashes = new int[UserCapacity];
        static string[] fullNames = new string[UserCapacity];
        static string[] roles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];

        static int userCount = 0;
        static int nextUserId = 1;
        static int currentUserIndex = -1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            EnsureDefaultAdmin();

            bool appRunning = true;
            while (appRunning)
            {
                // Екран входу (до входу жодна дія меню недоступна)
                while (currentUserIndex == -1)
                {
                    Console.Clear();
                    Console.WriteLine("=== Оренда житла (Лабораторна №14) — Вхід ===");
                    Console.WriteLine("1 - Увійти");
                    Console.WriteLine("2 - Зареєструватися");
                    Console.WriteLine("0 - Вихід із програми");
                    Console.Write("Ваш вибір: ");
                    string authChoice = Normalize(Console.ReadLine() ?? "");
                    Console.WriteLine();

                    if (authChoice == "1")
                    {
                        currentUserIndex = Login();
                        if (currentUserIndex == -1) Pause();
                    }
                    else if (authChoice == "2")
                    {
                        Register();
                        Pause();
                    }
                    else if (authChoice == "0")
                    {
                        appRunning = false;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Невірний вибір.");
                        Pause();
                    }
                }

                if (!appRunning) break;

                // Головне меню (залежить від ролі)
                bool isAdmin = roles[currentUserIndex] == "адміністратор";
                Console.Clear();
                Console.WriteLine($"=== Оренда житла (Лабораторна №14) ===");
                Console.WriteLine($"Користувач: {fullNames[currentUserIndex]} ({logins[currentUserIndex]}) | Роль: {roles[currentUserIndex]}");
                Console.WriteLine(new string('-', 60));

                if (isAdmin)
                {
                    Console.WriteLine("1 - Додати оголошення");
                    Console.WriteLine("2 - Показати всі оголошення таблицею");
                    Console.WriteLine("3 - Знайти оголошення (адреса / район / діапазон ціни)");
                    Console.WriteLine("4 - Змінити оголошення за номером");
                    Console.WriteLine("5 - Видалити оголошення за номером");
                    Console.WriteLine("6 - Зведена таблиця (Райони × Місяці, 2D-масив)");
                    Console.WriteLine("7 - Довідник районів (перегляд / додати / вимкнути)");
                    Console.WriteLine("8 - Заповнити тестовими даними (райони + 6 оголошень)");
                    Console.WriteLine("9 - Підсумки (за один прохід)");
                }
                else
                {
                    Console.WriteLine("2 - Показати всі оголошення таблицею");
                    Console.WriteLine("3 - Знайти оголошення (адреса / район / діапазон ціни)");
                    Console.WriteLine("6 - Зведена таблиця (Райони × Місяці, 2D-масив)");
                }

                Console.WriteLine("10 - Дослід кодів символів та UTF-8");
                Console.WriteLine("11 - Змінити пароль");
                Console.WriteLine("12 - Вийти з облікового запису");
                Console.WriteLine("0 - Завершити роботу");
                Console.Write("Ваш вибір: ");

                string choice = Normalize(Console.ReadLine() ?? "");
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
                    case "10":
                        InspectTextCodes();
                        Pause();
                        break;
                    case "11":
                        ChangePassword();
                        Pause();
                        break;
                    case "12":
                        currentUserIndex = -1;
                        Console.WriteLine("Ви вийшли з облікового запису.");
                        Pause();
                        break;
                    case "0":
                        appRunning = false;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // ===================== АВТОРИЗАЦІЯ ТА ДОСЛІД КОДІВ (ЛАБ. №14) =====================
        static void EnsureDefaultAdmin()
        {
            if (userCount == 0)
            {
                userIds[0] = nextUserId++;
                logins[0] = "admin";
                hashes[0] = PasswordHash("admin123");
                fullNames[0] = "Адміністратор системи";
                roles[0] = "адміністратор";
                userActive[0] = true;
                userCount = 1;
            }
        }

        static bool RequireAdmin()
        {
            if (currentUserIndex == -1 || roles[currentUserIndex] != "адміністратор")
            {
                Console.WriteLine("Доступ заборонено! Ця дія доступна лише адміністратору.");
                return false;
            }
            return true;
        }

        // Навчальний відбиток пароля (не зберігаємо сам пароль, тільки число-відбиток)
        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        // Приховане введення пароля зірочками з підтримкою Backspace
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static bool Register()
        {
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadText("Логін (3-20 символів): ", 3, 20);
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (не коротший за 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return false;
            }

            string fullName = ReadText("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач"; // роль при реєстрації завжди "користувач"
            userActive[userCount] = true;
            userCount++;

            Console.WriteLine($"Користувача {login} створено (роль: користувач).");
            return true;
        }

        static int Login()
        {
            string login = ReadText("Логін: ", 1, 20);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
                    && hashes[i] == hash
                    && userActive[i])
                {
                    return i;
                }
            }

            // Навмисно одне повідомлення на обидві помилки
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword()
        {
            string oldPass = ReadPassword("Поточний пароль: ");
            if (PasswordHash(oldPass) != hashes[currentUserIndex])
            {
                Console.WriteLine("Поточний пароль введено неправильно.");
                return;
            }

            string newPass1 = ReadPassword("Новий пароль (від 4 символів): ");
            if (newPass1.Length < 4)
            {
                Console.WriteLine("Новий пароль закороткий.");
                return;
            }

            string newPass2 = ReadPassword("Повторіть новий пароль: ");
            if (newPass1 != newPass2)
            {
                Console.WriteLine("Паролі не збігаються.");
                return;
            }

            hashes[currentUserIndex] = PasswordHash(newPass1);
            Console.WriteLine("Пароль успішно змінено!");
        }

        // Дослід із кодами символів та байтами в UTF-8
        static void InspectTextCodes()
        {
            Console.Write("Введіть рядок для досліду (латиниця, кирилиця, цифри, емодзі): ");
            string text = Console.ReadLine() ?? "";
            if (text.Length == 0)
            {
                Console.WriteLine("Порожній рядок.");
                return;
            }

            Console.WriteLine($"\n{"Символ",-10} | {"Код Unicode",12} | {"Байтів (UTF-8)",15}");
            Console.WriteLine(new string('-', 44));

            int i = 0;
            while (i < text.Length)
            {
                string ch;
                int codePoint;
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    ch = text.Substring(i, 2);
                    codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                    i += 2;
                }
                else
                {
                    ch = text[i].ToString();
                    codePoint = (int)text[i];
                    i += 1;
                }

                int bytesCount = Encoding.UTF8.GetByteCount(ch);
                string display = ch == " " ? "(пробіл)" : ch;
                Console.WriteLine($"{display,-10} | {codePoint,12} | {bytesCount,15}");
            }

            Console.WriteLine(new string('-', 44));
            Console.WriteLine($"Довжина в char (Length): {text.Length}");
            Console.WriteLine($"Обсяг у байтах (UTF-8):  {Encoding.UTF8.GetByteCount(text)}");
        }

        // ===================== РОБОТА З РЯДКАМИ (ЛАБ. №13) =====================
        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        static string Fit(string value, int width)
        {
            if (value == null) value = "";
            if (value.Length <= width) return value.PadRight(width);
            return value.Substring(0, width - 1) + "…";
        }

        static bool LooksLikeName(string value)
        {
            if (value == null || value.Length < 2) return false;
            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c)) letterCount++;
                else if (c != ' ' && c != '-' && c != '\'' && c != '’') return false;
            }
            return letterCount >= 2;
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
            if (!RequireAdmin()) return;

            Console.WriteLine("=== Довідник районів ===");
            Console.WriteLine("1 - Показати всі райони");
            Console.WriteLine("2 - Додати новий район");
            Console.WriteLine("3 - Вимкнути район (замість видалення)");
            Console.Write("Оберіть дію: ");
            string sub = Normalize(Console.ReadLine() ?? "");
            Console.WriteLine();

            if (sub == "1") ShowDistricts(false);
            else if (sub == "2") AddDistrict();
            else if (sub == "3") DisableDistrict();
            else Console.WriteLine("Невірний вибір.");
        }

        static void ShowDistricts(bool onlyActive)
        {
            if (distCount == 0) { Console.WriteLine("Довідник районів порожній."); return; }

            Console.WriteLine($"{"Код",3} | {"Назва району",-22} | {"Статус",-10}");
            Console.WriteLine(new string('-', 42));

            int shown = 0;
            for (int i = 0; i < distCount; i++)
            {
                if (onlyActive && !distActive[i]) continue;
                string status = distActive[i] ? "активний" : "вимкнений";
                Console.WriteLine($"{distIds[i],3} | {Fit(distNames[i], 22)} | {status,-10}");
                shown++;
            }
            if (shown == 0) Console.WriteLine("Немає активних районів.");
        }

        static void AddDistrict()
        {
            if (!RequireAdmin()) return;
            if (distCount == DistCapacity) { Console.WriteLine("Довідник заповнений."); return; }

            string name = ReadName("Назва району (тільки літери, дефіс, апостроф): ", 2, 40);
            for (int i = 0; i < distCount; i++)
            {
                if (string.Equals(distNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Помилка! Такий район уже є в довіднику.");
                    return;
                }
            }

            distIds[distCount] = nextDistId++;
            distNames[distCount] = name;
            distActive[distCount] = true;
            distCount++;
            Console.WriteLine($"Додано район №{distIds[distCount - 1]}: {name}.");
        }

        static void DisableDistrict()
        {
            if (!RequireAdmin()) return;
            if (distCount == 0) { Console.WriteLine("Довідник порожній."); return; }

            ShowDistricts(false);
            int id = ReadInt("\nВведіть код району для вимкнення: ", 1, int.MaxValue);
            int idx = DistrictIndex(id);
            if (idx == -1) { Console.WriteLine($"Району з кодом {id} не знайдено."); return; }
            if (!distActive[idx]) { Console.WriteLine("Цей район уже вимкнений."); return; }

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
                if (idx != -1 && distActive[idx]) return id;
                Console.WriteLine("Помилка! Оберіть існуючий та активний код району зі списку.");
            }
        }

        // ===================== ЗВЕДЕНА ТАБЛИЦЯ (2D-МАСИВ) =====================
        static void ShowPivotTableMenu()
        {
            if (distCount == 0) { Console.WriteLine("Довідник районів порожній."); return; }
            if (count == 0) { Console.WriteLine("Сховище оголошень порожнє."); return; }

            Console.WriteLine("=== Зведена таблиця (Райони × Місяці) ===");
            Console.WriteLine("1 - Кількість оголошень");
            Console.WriteLine("2 - Сума цін оренди (грн)");
            Console.Write("Оберіть режим: ");
            string modeChoice = Normalize(Console.ReadLine() ?? "");
            Console.WriteLine();

            bool sumPrices = (modeChoice == "2");
            double[,] grid = BuildGrid(sumPrices);
            PrintPivotTable(grid, sumPrices);
        }

        static double[,] BuildGrid(bool sumPrices)
        {
            double[,] grid = new double[distCount, 12];
            for (int k = 0; k < count; k++)
            {
                int row = DistrictIndex(districtIds[k]);
                int col = publishedDates[k].Month - 1;
                if (row >= 0 && col >= 0 && col < 12)
                {
                    grid[row, col] += sumPrices ? prices[k] : 1;
                }
            }
            return grid;
        }

        static void PrintPivotTable(double[,] grid, bool sumPrices)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            string title = sumPrices ? "Сума цін оренди (грн)" : "Кількість оголошень";
            Console.WriteLine($"=== Зведена таблиця: {title} ===");

            Console.Write($"{"Район",-16}");
            for (int m = 1; m <= cols; m++) Console.Write($"{m,7}");
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 16 + cols * 7 + 10));

            double[] colTotals = new double[cols];
            double sumOfRowTotals = 0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                Console.Write($"{Fit(distNames[i], 15)} ");
                for (int j = 0; j < cols; j++)
                {
                    double val = grid[i, j];
                    rowTotal += val;
                    colTotals[j] += val;
                    Console.Write(sumPrices ? $"{val,7:F0}" : $"{(int)val,7}");
                }
                sumOfRowTotals += rowTotal;
                Console.WriteLine(sumPrices ? $"{rowTotal,10:F0}" : $"{(int)rowTotal,10}");
            }

            Console.WriteLine(new string('-', 16 + cols * 7 + 10));
            double sumOfColTotals = 0;
            Console.Write($"{"Разом",-16}");
            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                Console.Write(sumPrices ? $"{colTotals[j],7:F0}" : $"{(int)colTotals[j],7}");
            }
            Console.WriteLine(sumPrices ? $"{sumOfColTotals,10:F0}" : $"{(int)sumOfColTotals,10}");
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
            if (!RequireAdmin()) return;
            if (count == Capacity) { Console.WriteLine("Сховище заповнене!"); return; }

            bool hasActive = false;
            for (int i = 0; i < distCount; i++)
            {
                if (distActive[i]) { hasActive = true; break; }
            }
            if (!hasActive)
            {
                Console.WriteLine("Немає жодного активного району! Спочатку додайте район (пункт 7 або 8).");
                return;
            }

            Console.WriteLine("=== Додавання нового оголошення ===");
            string address = ReadText("Адреса (від 3 до 60 символів): ", 3, 60);
            int roomCount = ReadInt("Кількість кімнат (1-10): ", 1, 10);
            double area = ReadDouble("Площа (кв.м, 10-500): ", 10, 500);
            int floor = ReadInt("Поверх (1-30): ", 1, 30);
            double price = ReadDouble("Ціна за місяць (грн, 100-100000): ", 100, 100000);
            DateTime date = ReadDate("Дата публікації (дд.мм.рррр): ");
            bool rented = ReadBool("Чи здано в оренду? (так/ні): ");
            int districtId = ChooseActiveDistrict();

            ids[count] = nextId++;
            addresses[count] = address;
            rooms[count] = roomCount;
            areas[count] = area;
            floors[count] = floor;
            prices[count] = price;
            publishedDates[count] = date;
            isRented[count] = rented;
            districtIds[count] = districtId;
            count++;

            Console.WriteLine($"\nДодано оголошення №{ids[count - 1]} (район: {DistrictName(districtId)}).");
        }

        static void ShowAllListings()

        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }

            PrintTableHeader();
            for (int i = 0; i < count; i++) PrintRow(i);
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
                $"{ids[i],3} | {Fit(addresses[i], 22)} | {rooms[i],5} | {areas[i],7:F1} | {floors[i],4} | {prices[i],10:F2} | {publishedDates[i]:dd.MM.yyyy} | {rentedMark,5} | {Fit(dName, 14)}"
            );
        }

        static void SearchListingsMenu()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє. Нічого шукати."); return; }

            Console.WriteLine("=== Пошук оголошень ===");
            Console.WriteLine("1 - За текстом (у всіх текстових полях: адреса + район, без регістру)");
            Console.WriteLine("2 - За діапазоном ціни (від / до)");
            Console.Write("Оберіть тип пошуку: ");
            string sub = Normalize(Console.ReadLine() ?? "");
            Console.WriteLine();

            if (sub == "1") SearchAcrossAllTextFields();
            else if (sub == "2") SearchByPriceRange();
            else Console.WriteLine("Невірний вибір.");
        }

        static void SearchAcrossAllTextFields()
        {
            Console.WriteLine("Режим пошуку:");
            Console.WriteLine("1 - Будь-де в рядку (IndexOf)");
            Console.WriteLine("2 - Тільки з початку значення (StartsWith)");
            Console.Write("Оберіть режим: ");
            bool fromStart = (Normalize(Console.ReadLine() ?? "") == "2");

            Console.Write("Введіть пошуковий запит: ");
            string query = Normalize(Console.ReadLine() ?? "");
            if (query.Length == 0) { Console.WriteLine("Порожній запит — нічого шукати."); return; }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string dName = DistrictName(districtIds[i]);
                bool matchAddress = fromStart
                    ? addresses[i].StartsWith(query, StringComparison.OrdinalIgnoreCase)
                    : addresses[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;

                bool matchDistrict = fromStart
                    ? dName.StartsWith(query, StringComparison.OrdinalIgnoreCase)
                    : dName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;

                if (matchAddress || matchDistrict)
                {
                    if (found == 0) PrintTableHeader();
                    PrintRow(i);
                    string where = (matchAddress && matchDistrict) ? "адреса, район"
                                 : matchAddress ? "адреса" : "район";
                    Console.WriteLine($"    -> збіг у полі: {where}");
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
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
            if (from > to) { Console.WriteLine("Помилка! Нижня межа не може бути більшою за верхню."); return; }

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
            if (!RequireAdmin()) return;
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            int id = ReadInt("Введіть номер оголошення для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Оголошення №{id} не знайдено."); return; }

            Console.WriteLine($"\n=== Редагування оголошення №{ids[index]} (Enter — без змін) ===");
            Console.Write($"Адреса [{addresses[index]}]: ");
            string input = Normalize(Console.ReadLine() ?? "");
            if (input.Length > 0 && input.Length >= 3 && input.Length <= 60)
                addresses[index] = input;

            Console.Write($"Ціна за місяць [{prices[index]:F2}]: ");
            string priceInput = Normalize(Console.ReadLine() ?? "");
            if (priceInput.Length > 0 && double.TryParse(priceInput.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double np) && np >= 100 && np <= 100000)
                prices[index] = np;

            Console.WriteLine($"Оголошення №{ids[index]} оновлено.");
        }

        static void DeleteListing(ref int currentCount)
        {
            if (!RequireAdmin()) return;
            if (currentCount == 0) { Console.WriteLine("Сховище порожнє."); return; }

            int id = ReadInt("Номер оголошення для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, currentCount, id);
            if (index == -1) { Console.WriteLine($"Оголошення №{id} немає."); return; }

            Console.Write($"Справді видалити оголошення №{id} ({addresses[index]})? (так/ні): ");
            if (Normalize(Console.ReadLine() ?? "").ToLower() != "так")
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
            if (!RequireAdmin()) return;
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
            if (!RequireAdmin()) return;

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
                "вул. Минайська, 34, квартира з великим балконом і ремонтом",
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

            Console.WriteLine($"Додано районів: {distCount}. Додано тестових оголошень: {added}. Усього записів: {count}.");
        }

        // Методи введення
        static string ReadText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine() ?? "");
                if (value.Length < minLength) { Console.WriteLine($"Треба щонайменше {minLength} символи."); continue; }
                if (value.Length > maxLength) { Console.WriteLine($"Не більше {maxLength} символів."); continue; }
                return value;
            }
        }

        static string ReadName(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength, maxLength);
                if (LooksLikeName(value)) return value;
                Console.WriteLine("Помилка! Дозволені лише літери, пробіли, дефіси та апострофи (щонайменше 2 літери).");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Normalize(Console.ReadLine() ?? ""), out int v) && v >= min && v <= max) return v;
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v;
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact(Normalize(Console.ReadLine() ?? ""), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d)) return d;
                Console.WriteLine("Помилка! Формат: дд.мм.рррр (наприклад, 18.12.2026).");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine() ?? "").ToLower();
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