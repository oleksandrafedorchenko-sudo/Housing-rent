using System;
using System.Globalization;
using System.IO;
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

        // --- 3. ТРЕТЯ СУТНІСТЬ: "Користувачі" ---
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

        // --- ОЗНАКА НЕЗБЕРЕЖЕНИХ ЗМІН (ЛАБ. №15, РІВЕНЬ Б) ---
        static bool hasUnsavedChanges = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine($"Папка даних: {AppContext.BaseDirectory}");
            LoadAll();
            EnsureDefaultAdmin();
            Console.WriteLine("Натисніть будь-яку клавішу для переходу до входу...");
            Console.ReadKey(true);

            bool appRunning = true;
            while (appRunning)
            {
                while (currentUserIndex == -1)
                {
                    Console.Clear();
                    Console.WriteLine("=== Оренда житла (Лабораторна №15) — Вхід ===");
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
                        AskSaveBeforeExit();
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

                bool isAdmin = roles[currentUserIndex] == "адміністратор";
                Console.Clear();
                Console.WriteLine("=== Оренда житла (Лабораторна №15) ===");
                Console.WriteLine($"Користувач: {fullNames[currentUserIndex]} ({logins[currentUserIndex]}) | Роль: {roles[currentUserIndex]}");
                if (hasUnsavedChanges)
                    Console.WriteLine("[Увага: є незбережені зміни]");
                Console.WriteLine(new string('-', 62));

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
                    Console.WriteLine("13 - Зберегти всі дані у файли");
                    Console.WriteLine("14 - Завантажити всі дані з файлів");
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
                    case "13":
                        if (RequireAdmin()) SaveAll();
                        Pause();
                        break;
                    case "14":
                        if (RequireAdmin())
                        {
                            LoadAll();
                            EnsureDefaultAdmin();
                        }
                        Pause();
                        break;
                    case "0":
                        AskSaveBeforeExit();
                        appRunning = false;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // ===================== РОБОТА З ФАЙЛАМИ (ЛАБ. №15) =====================
        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static void AskSaveBeforeExit()
        {
            if (!hasUnsavedChanges) return;
            Console.Write("Є незбережені зміни. Зберегти дані у файли перед виходом? (так/ні): ");
            string ans = Normalize(Console.ReadLine() ?? "").ToLower();
            if (ans == "так")
            {
                SaveAll();
            }
        }

        static void SaveAll()
        {
            SaveDistricts();
            SaveUsers();
            SaveRecords();
            hasUnsavedChanges = false;
            Console.WriteLine($"Файли збережено у: {AppContext.BaseDirectory}");
        }

        // Порядок завантаження має значення: спершу довідник, потім користувачі, потім записи
        static void LoadAll()
        {
            LoadDistricts();
            LoadUsers();
            LoadRecords();
            hasUnsavedChanges = false;
        }

        static void SaveDistricts()
        {
            string path = PathTo("districts.txt");
            string[] lines = new string[distCount];
            for (int i = 0; i < distCount; i++)
            {
                lines[i] = distIds[i] + ";" + distNames[i] + ";" + (distActive[i] ? "1" : "0");
            }
            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено районів: {distCount}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти райони: {e.Message}");
            }
        }

        static void LoadDistricts()
        {
            string path = PathTo("districts.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл districts.txt не знайдено, довідник районів порожній.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            distCount = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (distCount == DistCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3) continue;
                if (!int.TryParse(parts[0], out int id)) continue;

                distIds[distCount] = id;
                distNames[distCount] = parts[1];
                distActive[distCount] = (parts[2] == "1");
                distCount++;
                if (id > maxId) maxId = id;
            }
            nextDistId = maxId + 1;
            Console.WriteLine($"Завантажено районів: {distCount}.");
        }

        static void SaveUsers()
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i] + ";" + logins[i] + ";" + hashes[i] + ";"
                         + fullNames[i] + ";" + roles[i] + ";" + (userActive[i] ? "1" : "0");
            }
            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
            }
        }

        static void LoadUsers()
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл users.txt не знайдено, буде створено адміністратора за замовчуванням.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            userCount = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount == UserCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6) continue;
                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[2], out int hash)) continue;

                userIds[userCount] = id;
                logins[userCount] = parts[1];
                hashes[userCount] = hash;
                fullNames[userCount] = parts[3];
                roles[userCount] = parts[4];
                userActive[userCount] = (parts[5] == "1");
                userCount++;
                if (id > maxId) maxId = id;
            }
            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
        }


        static void SaveRecords()
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";"
                         + addresses[i] + ";"
                         + rooms[i] + ";"
                         + areas[i].ToString(CultureInfo.InvariantCulture) + ";"
                         + floors[i] + ";"
                         + prices[i].ToString(CultureInfo.InvariantCulture) + ";"
                         + publishedDates[i].ToString("dd.MM.yyyy") + ";"
                         + (isRented[i] ? "1" : "0") + ";"
                         + districtIds[i];
            }
            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено оголошень: {count}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти оголошення: {e.Message}");
            }
        }

        static void LoadRecords()
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл records.txt не знайдено, починаємо з порожнього сховища.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count == Capacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 9) continue;

                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[2], out int rm)) continue;
                if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double ar)) continue;
                if (!int.TryParse(parts[4], out int fl)) continue;
                if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double pr)) continue;
                if (!DateTime.TryParseExact(parts[6], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt)) continue;
                if (!int.TryParse(parts[8], out int dId)) continue;

                ids[count] = id;
                addresses[count] = parts[1];
                rooms[count] = rm;
                areas[count] = ar;
                floors[count] = fl;
                prices[count] = pr;
                publishedDates[count] = dt;
                isRented[count] = (parts[7] == "1");
                districtIds[count] = dId;
                count++;
                if (id > maxId) maxId = id;
            }
            nextId = maxId + 1;
            Console.WriteLine($"Завантажено оголошень: {count}.");
        }

        // ===================== АВТОРИЗАЦІЯ ТА ДОСЛІД КОДІВ =====================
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

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return password; }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (!char.IsControl(key.KeyChar)) { password += key.KeyChar; Console.Write("*"); }
            }
        }

        static bool Register()
        {
            if (userCount == UserCapacity) { Console.WriteLine("Більше користувачів додати не можна."); return false; }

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
            if (password.Length < 4) { Console.WriteLine("Пароль закороткий."); return false; }

            string fullName = ReadText("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            hasUnsavedChanges = true;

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
                    && hashes[i] == hash && userActive[i]) return i;
            }
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword()
        {
            string oldPass = ReadPassword("Поточний пароль: ");
            if (PasswordHash(oldPass) != hashes[currentUserIndex]) { Console.WriteLine("Поточний пароль введено неправильно."); return; }

            string newPass1 = ReadPassword("Новий пароль (від 4 символів): ");
            if (newPass1.Length < 4) { Console.WriteLine("Новий пароль закороткий."); return; }

            string newPass2 = ReadPassword("Повторіть новий пароль: ");
            if (newPass1 != newPass2) { Console.WriteLine("Паролі не збігаються."); return; }

            hashes[currentUserIndex] = PasswordHash(newPass1);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено!");
        }

        static void InspectTextCodes()
        {
            Console.Write("Введіть рядок для досліду: ");
            string text = Console.ReadLine() ?? "";
            if (text.Length == 0) { Console.WriteLine("Порожній рядок."); return; }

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
                Console.WriteLine($"{(ch == " " ? "(пробіл)" : ch),-10} | {codePoint,12} | {bytesCount,15}");
            }
            Console.WriteLine(new string('-', 44));
            Console.WriteLine($"Довжина в char (Length): {text.Length}");
            Console.WriteLine($"Обсяг у байтах (UTF-8):  {Encoding.UTF8.GetByteCount(text)}");
        }

        // ===================== РОБОТА З РЯДКАМИ =====================
        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  ")) result = result.Replace("  ", " ");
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
            for (int i = 0; i < distCount; i++) if (distIds[i] == id) return distNames[i];
            return "(невідомий)";
        }

        static int DistrictIndex(int id)
        {
            for (int i = 0; i < distCount; i++) if (distIds[i] == id) return i;
            return -1;
        }

        static void DistrictsMenu()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("=== Довідник районів ===");
            Console.WriteLine("1 - Показати всі райони");
            Console.WriteLine("2 - Додати новий район");
            Console.WriteLine("3 - Вимкнути район");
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
            for (int i = 0; i < distCount; i++)
            {
                if (onlyActive && !distActive[i]) continue;
                Console.WriteLine($"{distIds[i],3} | {Fit(distNames[i], 22)} | {(distActive[i] ? "активний" : "вимкнений"),-10}");
            }
        }

        static void AddDistrict()
        {
            if (!RequireAdmin()) return;
            if (distCount == DistCapacity) { Console.WriteLine("Довідник заповнений."); return; }
            string name = ReadName("Назва району: ", 2, 40);
            for (int i = 0; i < distCount; i++)
                if (string.Equals(distNames[i], name, StringComparison.OrdinalIgnoreCase))
                { Console.WriteLine("Помилка! Такий район уже є."); return; }

            distIds[distCount] = nextDistId++;
            distNames[distCount] = name;
            distActive[distCount] = true;
            distCount++;
            hasUnsavedChanges = true;
            Console.WriteLine($"Додано район №{distIds[distCount - 1]}: {name}.");
        }

        static void DisableDistrict()
        {
            if (!RequireAdmin()) return;
            if (distCount == 0) { Console.WriteLine("Довідник порожній."); return; }
            ShowDistricts(false);
            int id = ReadInt("\nКод району для вимкнення: ", 1, int.MaxValue);
            int idx = DistrictIndex(id);
            if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
            distActive[idx] = false;
            hasUnsavedChanges = true;
            Console.WriteLine($"Район «{distNames[idx]}» вимкнено.");
        }

        static int ChooseActiveDistrict()
        {
            ShowDistricts(true);
            while (true)
            {
                int id = ReadInt("Оберіть код району: ", 1, int.MaxValue);
                int idx = DistrictIndex(id);
                if (idx != -1 && distActive[idx]) return id;
                Console.WriteLine("Оберіть активний код зі списку.");
            }
        }

        // ===================== ЗВЕДЕНА ТАБЛИЦЯ =====================
        static void ShowPivotTableMenu()
        {
            if (distCount == 0 || count == 0) { Console.WriteLine("Недостатньо даних для зведеної таблиці."); return; }
            Console.WriteLine("1 - Кількість оголошень\n2 - Сума цін оренди (грн)");
            Console.Write("Оберіть режим: ");
            bool sumPrices = (Normalize(Console.ReadLine() ?? "") == "2");
            double[,] grid = new double[distCount, 12];
            for (int k = 0; k < count; k++)
            {
                int row = DistrictIndex(districtIds[k]);
                int col = publishedDates[k].Month - 1;
                if (row >= 0 && col >= 0 && col < 12) grid[row, col] += sumPrices ? prices[k] : 1;
            }
            Console.Write($"{"Район",-16}");
            for (int m = 1; m <= 12; m++) Console.Write($"{m,7}");
            Console.WriteLine($"{"Разом",10}\n" + new string('-', 110));
            for (int i = 0; i < distCount; i++)
            {
                double rowTotal = 0;
                Console.Write($"{Fit(distNames[i], 15)} ");
                for (int j = 0; j < 12; j++)
                {
                    rowTotal += grid[i, j];
                    Console.Write(sumPrices ? $"{grid[i, j],7:F0}" : $"{(int)grid[i, j],7}");
                }
                Console.WriteLine(sumPrices ? $"{rowTotal,10:F0}" : $"{(int)rowTotal,10}");
            }
        }

        // ===================== ОСНОВНІ ОПЕРАЦІЇ (CRUD) =====================
        static int FindIndexById(int[] idArr, int currentCount, int id)
        {
            for (int i = 0; i < currentCount; i++) if (idArr[i] == id) return i;
            return -1;
        }

        static void AddListing()
        {
            if (!RequireAdmin()) return;
            if (count == Capacity) { Console.WriteLine("Сховище заповнене!"); return; }
            if (distCount == 0) { Console.WriteLine("Спочатку додайте район (7 або 8)."); return; }

            ids[count] = nextId++;
            addresses[count] = ReadText("Адреса (3-60 символів): ", 3, 60);
            rooms[count] = ReadInt("Кімнат (1-10): ", 1, 10);
            areas[count] = ReadDouble("Площа (кв.м): ", 10, 500);
            floors[count] = ReadInt("Поверх (1-30): ", 1, 30);
            prices[count] = ReadDouble("Ціна за місяць (грн): ", 100, 100000);
            publishedDates[count] = ReadDate("Дата публікації (дд.мм.рррр): ");
            isRented[count] = ReadBool("Чи здано? (так/ні): ");
            districtIds[count] = ChooseActiveDistrict();
            count++;
            hasUnsavedChanges = true;
            Console.WriteLine($"Додано оголошення №{ids[count - 1]}.");
        }

        static void ShowAllListings()
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            PrintTableHeader();
            for (int i = 0; i < count; i++) PrintRow(i);
            Console.WriteLine(new string('-', 104) + $"\nВсього записів: {count}.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",3} | {"Адреса",-22} | {"Кімн.",5} | {"Площа",7} | {"Пов.",4} | {"Ціна (грн)",10} | {"Дата",10} | {"Здано",5} | {"Район",-14}");
            Console.WriteLine(new string('-', 104));
        }

        static void PrintRow(int i)
        {
            Console.WriteLine($"{ids[i],3} | {Fit(addresses[i], 22)} | {rooms[i],5} | {areas[i],7:F1} | {floors[i],4} | {prices[i],10:F2} | {publishedDates[i]:dd.MM.yyyy} | {(isRented[i] ? "так" : "ні"),5} | {Fit(DistrictName(districtIds[i]), 14)}");
        }

        static void SearchListingsMenu()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Console.Write("Введіть текст для пошуку (адреса / район): ");
            string query = Normalize(Console.ReadLine() ?? "");
            if (query.Length == 0) return;

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string dName = DistrictName(districtIds[i]);
                if (addresses[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    dName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (found == 0) PrintTableHeader();
                    PrintRow(i);
                    found++;
                }
            }
            Console.WriteLine(found == 0 ? "Нічого не знайдено." : $"Знайдено записів: {found}.");
        }

        static void EditListing()
        {
            if (!RequireAdmin() || count == 0) return;
            int id = ReadInt("Номер оголошення: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
            Console.Write($"Нова адреса [{addresses[idx]}]: ");
            string a = Normalize(Console.ReadLine() ?? "");
            if (a.Length >= 3) { addresses[idx] = a; hasUnsavedChanges = true; }
            Console.WriteLine("Оновлено.");
        }

        static void DeleteListing(ref int currentCount)
        {
            if (!RequireAdmin() || currentCount == 0) return;
            int id = ReadInt("Номер для видалення: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, currentCount, id);
            if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
            for (int i = idx; i < currentCount - 1; i++)
            {
                ids[i] = ids[i + 1]; addresses[i] = addresses[i + 1]; rooms[i] = rooms[i + 1];
                areas[i] = areas[i + 1]; floors[i] = floors[i + 1]; prices[i] = prices[i + 1];
                publishedDates[i] = publishedDates[i + 1]; isRented[i] = isRented[i + 1];
                districtIds[i] = districtIds[i + 1];
            }
            currentCount--;
            hasUnsavedChanges = true;
            Console.WriteLine("Видалено.");
        }

        static void ShowSummary()
        {
            if (!RequireAdmin() || count == 0) return;
            double sum = 0, maxP = prices[0], minP = prices[0];
            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
                if (prices[i] > maxP) maxP = prices[i];
                if (prices[i] < minP) minP = prices[i];
            }
            Console.WriteLine($"Записів: {count}, Середня ціна: {sum / count:F2} грн, Мін: {minP:F2}, Макс: {maxP:F2}");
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
                "вул. Свободи, 12", "вул. Корзо, 5", "вул. Минайська, 34",
                "вул. Капушанська, 78", "вул. Заньковецької, 9", "вул. Грушевського, 41"
            };
            int[] sampleRooms = { 1, 2, 3, 2, 1, 4 };
            double[] sampleAreas = { 38.5, 56.0, 74.2, 52.0, 35.0, 96.5 };
            int[] sampleFloors = { 3, 2, 5, 4, 1, 7 };
            double[] samplePrices = { 9500, 14000, 18500, 12500, 8800, 24000 };
            DateTime[] sampleDates = {
                new DateTime(2026, 1, 12), new DateTime(2026, 3, 5), new DateTime(2026, 5, 19),
                new DateTime(2026, 5, 28), new DateTime(2026, 9, 10), new DateTime(2026, 12, 14)
            };
            bool[] sampleRented = { false, true, false, false, true, false };
            int[] sampleDistricts = { 1, 1, 3, 2, 4, 2 };

            for (int i = 0; i < sampleAddresses.Length && count < Capacity; i++)
            {
                ids[count] = nextId++; addresses[count] = sampleAddresses[i]; rooms[count] = sampleRooms[i];
                areas[count] = sampleAreas[i]; floors[count] = sampleFloors[i]; prices[count] = samplePrices[i];
                publishedDates[count] = sampleDates[i]; isRented[count] = sampleRented[i]; districtIds[count] = sampleDistricts[i];
                count++;
            }
            hasUnsavedChanges = true;
            Console.WriteLine($"Додано тестові дані. Районів: {distCount}, оголошень: {count}.");
        }

        // Методи введення
        static string ReadText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine() ?? "");
                if (value.Length >= minLength && value.Length <= maxLength) return value;
                Console.WriteLine($"Довжина від {minLength} до {maxLength} символів.");
            }
        }

        static string ReadName(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength, maxLength);
                if (LooksLikeName(value)) return value;
                Console.WriteLine("Лише літери, пробіли, дефіси та апострофи.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Normalize(Console.ReadLine() ?? ""), out int v) && v >= min && v <= max) return v;
                Console.WriteLine($"Ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Normalize(Console.ReadLine() ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v;
                Console.WriteLine($"Число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact(Normalize(Console.ReadLine() ?? ""), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d)) return d;
                Console.WriteLine("Формат: дд.мм.рррр");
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
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
        }
    }
}