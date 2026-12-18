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
        const string CsvSeparator = ";";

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
                    Console.WriteLine("=== Оренда житла (Лабораторна №16) — Вхід ===");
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
                Console.WriteLine("=== Оренда житла (Лабораторна №16) ===");
                Console.WriteLine($"Користувач: {fullNames[currentUserIndex]} ({logins[currentUserIndex]}) | Роль: {roles[currentUserIndex]}");
                if (hasUnsavedChanges)
                    Console.WriteLine("[Увага: є незбережені зміни]");
                Console.WriteLine(new string('-', 62));

                if (isAdmin)
                {
                    Console.WriteLine("1 - Додати оголошення");
                    Console.WriteLine("2 - Показати всі оголошення таблицею");
                    Console.WriteLine("3 - Знайти оголошення (адреса / район)");
                    Console.WriteLine("4 - Змінити оголошення за номером");
                    Console.WriteLine("5 - Видалити оголошення за номером");
                    Console.WriteLine("6 - Зведена таблиця (Райони × Місяці, 2D-масив)");
                    Console.WriteLine("7 - Довідник районів (перегляд / додати / вимкнути)");
                    Console.WriteLine("8 - Заповнити тестовими даними (райони + 6 оголошень)");
                    Console.WriteLine("9 - Підсумки (за один прохід)");
                    Console.WriteLine("13 - Зберегти всі дані у файли (.txt)");
                    Console.WriteLine("14 - Завантажити всі дані з файлів (.txt)");
                    Console.WriteLine("15 - Експорт оголошень у CSV (для Excel)");
                    Console.WriteLine("16 - Імпорт оголошень із CSV (зі звітом про помилки)");
                }
                else
                {
                    Console.WriteLine("2 - Показати всі оголошення таблицею");
                    Console.WriteLine("3 - Знайти оголошення (адреса / район)");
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
                    case "1": AddListing(); Pause(); break;
                    case "2": ShowAllListings(); Pause(); break;
                    case "3": SearchListingsMenu(); Pause(); break;
                    case "4": EditListing(); Pause(); break;
                    case "5": DeleteListing(ref count); Pause(); break;
                    case "6": ShowPivotTableMenu(); Pause(); break;
                    case "7": DistrictsMenu(); Pause(); break;
                    case "8": SeedTestData(); Pause(); break;
                    case "9": ShowSummary(); Pause(); break;
                    case "10": InspectTextCodes(); Pause(); break;
                    case "11": ChangePassword(); Pause(); break;
                    case "12":
                        currentUserIndex = -1;
                        Console.WriteLine("Ви вийшли з облікового запису.");
                        Pause();
                        break;
                    case "13": if (RequireAdmin()) SaveAll(); Pause(); break;
                    case "14": if (RequireAdmin()) { LoadAll(); EnsureDefaultAdmin(); } Pause(); break;
                    case "15": if (RequireAdmin()) ExportCsv(); Pause(); break;
                    case "16": if (RequireAdmin()) ImportCsv(); Pause(); break;
                    case "0": AskSaveBeforeExit(); appRunning = false; break;
                    default: Console.WriteLine("Невірний вибір! Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        // ===================== РОБОТА З CSV (ЛАБ. №16) =====================
        // Екранує значення: спершу подвоює внутрішні лапки, потім огортає в лапки
        static string Escape(string value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(CsvSeparator)
                           || value.Contains("\"")
                           || value.Contains("\n");
            if (!needQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static void ExportCsv()
        {
            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];
            lines[0] = string.Join(CsvSeparator,
                "Номер", "Адреса", "Кімнат", "Площа", "Поверх", "Ціна", "Дата", "Здано", "КодРайону");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(),
                    Escape(addresses[i]),
                    rooms[i].ToString(),
                    areas[i].ToString("F2", CultureInfo.InvariantCulture),
                    floors[i].ToString(),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    publishedDates[i].ToString("dd.MM.yyyy"),
                    isRented[i] ? "1" : "0",
                    districtIds[i].ToString());
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку для збереження файлу не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис у цю папку.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel.");
            }
        }

        static void ImportCsv()
        {
            Console.Write("Ім'я CSV-файлу (Enter — records.csv): ");
            string fileName = Normalize(Console.ReadLine() ?? "");
            if (fileName.Length == 0) fileName = "records.csv";
            string path = PathTo(fileName);

            Console.WriteLine("Режим імпорту:");
            Console.WriteLine("1 - Додати до наявних записів");
            Console.WriteLine("2 - Замінити все сховище");
            Console.Write("Ваш вибір: ");
            bool replaceAll = (Normalize(Console.ReadLine() ?? "") == "2");

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Помилка: файл «{fileName}» не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку з файлом не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання файлу.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий іншою програмою.");
                return;
            }

            if (lines.Length == 0)
            {
                Console.WriteLine("Файл порожній.");
                return;
            }

            if (replaceAll)
            {
                count = 0;
                nextId = 1;
            }

            int readCount = 0;
            int accepted = 0;
            int rejected = 0;
            int overflow = 0;
            string[] errors = new string[lines.Length];
            int errCount = 0;

            int startLine = 0;
            // Пропуск заголовка: якщо перше поле першого рядка не є числом
            string[] firstParts = lines[0].Split(CsvSeparator[0]);
            if (firstParts.Length > 0 && !int.TryParse(firstParts[0].Trim(), out _))
            {
                startLine = 1;
            }

            for (int i = startLine; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.Trim().Length == 0) continue;

                readCount++;
                int lineNumber = i + 1;

                if (count == Capacity)
                {
                    overflow++;
                    rejected++;
                    errors[errCount++] = $"рядок {lineNumber}: переповнення сховища (ліміт {Capacity})";
                    continue;
                }

                string[] parts = line.Split(CsvSeparator[0]);
                if (parts.Length != 9)
                {
                    rejected++;
                    errors[errCount++] = $"рядок {lineNumber}: полів {parts.Length} замість 9";
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id))
                {
                    rejected++;
                    errors[errCount++] = $"рядок {lineNumber}: «{parts[0]}» не є числом";
                    continue;
                }
                if (!int.TryParse(parts[2].Trim(), out int rm))
                {
                    rejected++;
                    errors[errCount++] = $"рядок {lineNumber}: кількість кімнат «{parts[2]}» не є числом";
                    continue;
                }
                if (!double.TryParse(parts[3].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double ar))
                {
                    rejected++;
                    errors[errCount++] = $"рядок {lineNumber}: площа «{parts[3]}» не є числом";
                    continue;
                }
                if (!int.TryParse(parts[4].Trim(), out int fl))
                {
                    rejected++;
                    errors[errCount++] = $"рядок {lineNumber}: поверх «{parts[4]}» не є числом";
                    continue;
                }
                if (!double.TryParse(parts[5].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double pr))
                {
                    rejected++;
                    errors[errCount++] = $"рядок {lineNumber}: ціна «{parts[5]}» не є числом";
                    continue;
                }
                if (!DateTime.TryParseExact(parts[6].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    rejected++;
                    errors[errCount++] = $"рядок {lineNumber}: дата «{parts[6]}» не існує або невірний формат";
                    continue;
                }
                if (!int.TryParse(parts[8].Trim(), out int dId))
                {
                    rejected++;
                    errors[errCount++] = $"рядок {lineNumber}: код району «{parts[8]}» не є числом";
                    continue;
                }

                ids[count] = id;
                addresses[count] = parts[1].Trim().Trim('"').Replace("\"\"", "\"");
                rooms[count] = rm;
                areas[count] = ar;
                floors[count] = fl;
                prices[count] = pr;
                publishedDates[count] = dt;
                isRented[count] = (parts[7].Trim() == "1");
                districtIds[count] = dId;
                count++;
                accepted++;
                if (id >= nextId) nextId = id + 1;
            }

            if (accepted > 0) hasUnsavedChanges = true;

            Console.WriteLine("\n=== Звіт про імпорт CSV ===");
            Console.WriteLine($"Прочитано рядків: {readCount}");
            Console.WriteLine($"Прийнято: {accepted}");
            Console.WriteLine($"Відкинуто: {rejected}");
            if (overflow > 0)
                Console.WriteLine($"Поза межами сховища залишилося: {overflow}");

            for (int i = 0; i < errCount; i++)
            {
                Console.WriteLine("  - " + errors[i]);
            }
        }

        // ===================== РОБОТА З ФАЙЛАМИ (.TXT) =====================
        static string PathTo(string name) => Path.Combine(AppContext.BaseDirectory, name);

        static void AskSaveBeforeExit()
        {
            if (!hasUnsavedChanges) return;
            Console.Write("Є незбережені зміни. Зберегти дані у файли перед виходом? (так/ні): ");
            if (Normalize(Console.ReadLine() ?? "").ToLower() == "так") SaveAll();
        }

        static void SaveAll()
        {
            SaveDistricts();
            SaveUsers();
            SaveRecords();
            hasUnsavedChanges = false;
            Console.WriteLine($"Файли збережено у: {AppContext.BaseDirectory}");
        }

        static void LoadAll()
        {
            LoadDistricts();
            LoadUsers();
            LoadRecords();
            hasUnsavedChanges = false;
        }

        static void SaveDistricts()
        {
            string[] lines = new string[distCount];
            for (int i = 0; i < distCount; i++)
                lines[i] = distIds[i] + ";" + distNames[i] + ";" + (distActive[i] ? "1" : "0");
            try { File.WriteAllLines(PathTo("districts.txt"), lines, Encoding.UTF8); Console.WriteLine($"Збережено районів: {distCount}."); }
            catch (IOException e) { Console.WriteLine($"Не вдалося зберегти райони: {e.Message}"); }
        }

        static void LoadDistricts()
        {
            string path = PathTo("districts.txt");
            if (!File.Exists(path)) { Console.WriteLine("Файл districts.txt не знайдено."); return; }
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            distCount = 0; int maxId = 0;
            for (int i = 0; i < lines.Length && distCount < DistCapacity; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] parts = lines[i].Split(';');
                if (parts.Length != 3 || !int.TryParse(parts[0], out int id)) continue;
                distIds[distCount] = id; distNames[distCount] = parts[1]; distActive[distCount] = (parts[2] == "1");
                distCount++; if (id > maxId) maxId = id;
            }
            nextDistId = maxId + 1;
            Console.WriteLine($"Завантажено районів: {distCount}.");
        }

        static void SaveUsers()
        {
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
                lines[i] = userIds[i] + ";" + logins[i] + ";" + hashes[i] + ";" + fullNames[i] + ";" + roles[i] + ";" + (userActive[i] ? "1" : "0");
            try { File.WriteAllLines(PathTo("users.txt"), lines, Encoding.UTF8); Console.WriteLine($"Збережено користувачів: {userCount}."); }
            catch (IOException e) { Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}"); }
        }

        static void LoadUsers()
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path)) { Console.WriteLine("Файл users.txt не знайдено."); return; }
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            userCount = 0; int maxId = 0;
            for (int i = 0; i < lines.Length && userCount < UserCapacity; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] parts = lines[i].Split(';');
                if (parts.Length != 6 || !int.TryParse(parts[0], out int id) || !int.TryParse(parts[2], out int h)) continue;
                userIds[userCount] = id; logins[userCount] = parts[1]; hashes[userCount] = h;
                fullNames[userCount] = parts[3]; roles[userCount] = parts[4]; userActive[userCount] = (parts[5] == "1");
                userCount++; if (id > maxId) maxId = id;
            }
            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
        }

        static void SaveRecords()
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
                lines[i] = ids[i] + ";" + addresses[i] + ";" + rooms[i] + ";"
                         + areas[i].ToString(CultureInfo.InvariantCulture) + ";" + floors[i] + ";"
                         + prices[i].ToString(CultureInfo.InvariantCulture) + ";"
                         + publishedDates[i].ToString("dd.MM.yyyy") + ";"
                         + (isRented[i] ? "1" : "0") + ";" + districtIds[i];
            try { File.WriteAllLines(PathTo("records.txt"), lines, Encoding.UTF8); Console.WriteLine($"Збережено оголошень: {count}."); }
            catch (IOException e) { Console.WriteLine($"Не вдалося зберегти оголошення: {e.Message}"); }
        }

        static void LoadRecords()
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path)) { Console.WriteLine("Файл records.txt не знайдено."); return; }
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0; int maxId = 0;
            for (int i = 0; i < lines.Length && count < Capacity; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] parts = lines[i].Split(';');
                if (parts.Length != 9) continue;
                if (!int.TryParse(parts[0], out int id) || !int.TryParse(parts[2], out int rm)) continue;
                if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double ar)) continue;
                if (!int.TryParse(parts[4], out int fl)) continue;
                if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double pr)) continue;
                if (!DateTime.TryParseExact(parts[6], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt)) continue;
                if (!int.TryParse(parts[8], out int dId)) continue;
                ids[count] = id; addresses[count] = parts[1]; rooms[count] = rm; areas[count] = ar;
                floors[count] = fl; prices[count] = pr; publishedDates[count] = dt;
                isRented[count] = (parts[7] == "1"); districtIds[count] = dId;
                count++; if (id > maxId) maxId = id;
            }
            nextId = maxId + 1;
            Console.WriteLine($"Завантажено оголошень: {count}.");
        }

        // ===================== АВТОРИЗАЦІЯ ТА ДОСЛІД КОДІВ =====================
        static void EnsureDefaultAdmin()
        {
            if (userCount == 0)
            {
                userIds[0] = nextUserId++; logins[0] = "admin"; hashes[0] = PasswordHash("admin123");
                fullNames[0] = "Адміністратор системи"; roles[0] = "адміністратор"; userActive[0] = true;
                userCount = 1;
            }
        }

        static bool RequireAdmin()
        {
            if (currentUserIndex == -1 || roles[currentUserIndex] != "адміністратор")
            { Console.WriteLine("Доступ заборонено!"); return false; }
            return true;
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++) hash = hash * 31 + (int)password[i];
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
                    if (password.Length > 0) { password = password.Substring(0, password.Length - 1); Console.Write("\b \b"); }
                    continue;
                }
                if (!char.IsControl(key.KeyChar)) { password += key.KeyChar; Console.Write("*"); }
            }
        }

        static bool Register()
        {
            if (userCount == UserCapacity) { Console.WriteLine("Ліміт користувачів."); return false; }
            string login = ReadText("Логін (3-20): ", 3, 20);
            for (int i = 0; i < userCount; i++)
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("Логін зайнятий."); return false; }
            string password = ReadPassword("Пароль (від 4 символів): ");
            if (password.Length < 4) { Console.WriteLine("Пароль закороткий."); return false; }
            userIds[userCount] = nextUserId++; logins[userCount] = login; hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = ReadText("Прізвище та ім'я: ", 2, 40); roles[userCount] = "користувач"; userActive[userCount] = true;
            userCount++; hasUnsavedChanges = true;
            Console.WriteLine($"Користувача {login} створено.");
            return true;
        }

        static int Login()
        {
            string login = ReadText("Логін: ", 1, 20);
            int hash = PasswordHash(ReadPassword("Пароль: "));
            for (int i = 0; i < userCount; i++)
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase) && hashes[i] == hash && userActive[i]) return i;
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword()
        {
            if (PasswordHash(ReadPassword("Поточний пароль: ")) != hashes[currentUserIndex]) { Console.WriteLine("Неправильний пароль."); return; }
            string p1 = ReadPassword("Новий пароль (від 4): ");
            if (p1.Length < 4 || p1 != ReadPassword("Повторіть новий пароль: ")) { Console.WriteLine("Помилка введення нового пароля."); return; }
            hashes[currentUserIndex] = PasswordHash(p1); hasUnsavedChanges = true;
            Console.WriteLine("Пароль змінено!");
        }

        static void InspectTextCodes()
        {
            Console.Write("Введіть рядок для досліду: ");
            string text = Console.ReadLine() ?? "";
            Console.WriteLine($"\n{"Символ",-10} | {"Код Unicode",12} | {"Байтів (UTF-8)",15}");
            for (int i = 0; i < text.Length; i++)
                Console.WriteLine($"{text[i],-10} | {(int)text[i],12} | {Encoding.UTF8.GetByteCount(text[i].ToString()),15}");
            Console.WriteLine($"Length: {text.Length}, UTF-8 bytes: {Encoding.UTF8.GetByteCount(text)}");
        }

        // ===================== ДОПОМІЖНІ МЕТОДИ ТА CRUD =====================
        static string Normalize(string input)
        {
            if (input == null) return "";
            string r = input.Trim();
            while (r.Contains("  ")) r = r.Replace("  ", " ");
            return r;
        }

        static string Fit(string v, int w) => (v ?? "").Length <= w ? (v ?? "").PadRight(w) : v.Substring(0, w - 1) + "…";
        static string DistrictName(int id) { for (int i = 0; i < distCount; i++) if (distIds[i] == id) return distNames[i]; return "(невідомий)"; }
        static int DistrictIndex(int id) { for (int i = 0; i < distCount; i++) if (distIds[i] == id) return i; return -1; }
        static int FindIndexById(int[] arr, int n, int id) { for (int i = 0; i < n; i++) if (arr[i] == id) return i; return -1; }

        static void DistrictsMenu()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("1 - Показати | 2 - Додати | 3 - Вимкнути");
            string sub = Normalize(Console.ReadLine() ?? "");
            if (sub == "1") ShowDistricts(false);
            else if (sub == "2" && distCount < DistCapacity)
            {
                string name = ReadText("Назва району: ", 2, 40);
                distIds[distCount] = nextDistId++; distNames[distCount] = name; distActive[distCount] = true; distCount++; hasUnsavedChanges = true;
                Console.WriteLine("Район додано.");
            }
            else if (sub == "3")
            {
                ShowDistricts(false);
                int idx = DistrictIndex(ReadInt("Код для вимкнення: ", 1, int.MaxValue));
                if (idx != -1) { distActive[idx] = false; hasUnsavedChanges = true; Console.WriteLine("Вимкнено."); }
            }
        }

        static void ShowDistricts(bool onlyActive)
        {
            for (int i = 0; i < distCount; i++)
                if (!onlyActive || distActive[i]) Console.WriteLine($"{distIds[i],3} | {Fit(distNames[i], 20)} | {(distActive[i] ? "активний" : "вимкнений")}");
        }

        static void ShowPivotTableMenu()
        {
            if (distCount == 0 || count == 0) { Console.WriteLine("Недостатньо даних."); return; }
            double[,] grid = new double[distCount, 12];
            for (int k = 0; k < count; k++) { int r = DistrictIndex(districtIds[k]), c = publishedDates[k].Month - 1; if (r >= 0) grid[r, c] += prices[k]; }
            for (int i = 0; i < distCount; i++)
            {
                double t = 0; Console.Write($"{Fit(distNames[i], 14)} ");
                for (int j = 0; j < 12; j++) { t += grid[i, j]; Console.Write($"{grid[i, j],6:F0}"); }
                Console.WriteLine($" | {t:F0}");
            }
        }

        static void AddListing()
        {
            if (!RequireAdmin() || count == Capacity) return;
            ids[count] = nextId++; addresses[count] = ReadText("Адреса: ", 3, 60); rooms[count] = ReadInt("Кімнат: ", 1, 10);
            areas[count] = ReadDouble("Площа: ", 10, 500); floors[count] = ReadInt("Поверх: ", 1, 30);
            prices[count] = ReadDouble("Ціна: ", 100, 100000); publishedDates[count] = ReadDate("Дата (дд.мм.рррр): ");
            isRented[count] = ReadBool("Здано (так/ні): "); ShowDistricts(true); districtIds[count] = ReadInt("Код району: ", 1, int.MaxValue);
            count++; hasUnsavedChanges = true;
            Console.WriteLine($"Додано оголошення №{ids[count - 1]}.");
        }

        static void ShowAllListings()
        {
            if (count == 0) { Console.WriteLine("Записів немає."); return; }
            Console.WriteLine($"{"№",3} | {"Адреса",-22} | {"Кімн.",5} | {"Площа",7} | {"Пов.",4} | {"Ціна",9} | {"Дата",10} | {"Здано",5} | {"Район",-12}");
            for (int i = 0; i < count; i++)
                Console.WriteLine($"{ids[i],3} | {Fit(addresses[i], 22)} | {rooms[i],5} | {areas[i],7:F1} | {floors[i],4} | {prices[i],9:F2} | {publishedDates[i]:dd.MM.yyyy} | {(isRented[i] ? "так" : "ні"),5} | {Fit(DistrictName(districtIds[i]), 12)}");
        }

        static void SearchListingsMenu()
        {
            string q = Normalize(Console.ReadLine() ?? "");
            for (int i = 0; i < count; i++)
                if (addresses[i].IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) Console.WriteLine($"{ids[i]} | {addresses[i]} | {prices[i]:F2}");
        }

        static void EditListing()
        {
            if (!RequireAdmin()) return;
            int idx = FindIndexById(ids, count, ReadInt("Номер: ", 1, int.MaxValue));
            if (idx != -1) { addresses[idx] = ReadText("Нова адреса: ", 3, 60); hasUnsavedChanges = true; }
        }

        static void DeleteListing(ref int n)
        {
            if (!RequireAdmin()) return;
            int idx = FindIndexById(ids, n, ReadInt("Номер для видалення: ", 1, int.MaxValue));
            if (idx == -1) return;
            for (int i = idx; i < n - 1; i++)
            {
                ids[i] = ids[i + 1]; addresses[i] = addresses[i + 1]; rooms[i] = rooms[i + 1]; areas[i] = areas[i + 1];
                floors[i] = floors[i + 1]; prices[i] = prices[i + 1]; publishedDates[i] = publishedDates[i + 1];
                isRented[i] = isRented[i + 1]; districtIds[i] = districtIds[i + 1];
            }
            n--; hasUnsavedChanges = true; Console.WriteLine("Видалено.");
        }

        static void ShowSummary()
        {
            if (!RequireAdmin() || count == 0) return;
            double s = 0; for (int i = 0; i < count; i++) s += prices[i];
            Console.WriteLine($"Записів: {count}, Середня ціна: {s / count:F2} грн");
        }

        static void SeedTestData()
        {
            if (!RequireAdmin()) return;
            if (distCount == 0)
            {
                string[] sd = { "Центр", "Новий", "Минай", "БАМ" };
                for (int i = 0; i < sd.Length; i++) { distIds[distCount] = nextDistId++; distNames[distCount] = sd[i]; distActive[distCount] = true; distCount++; }
            }
            // В адресі є роздільник ";" щоб перевірити Escape()!
            string[] sa = { "вул. Свободи, 12", "вул. Корзо; 5 (центр)", "вул. Минайська, 34", "вул. Капушанська, 78", "вул. Заньковецької, 9", "вул. Грушевського, 41" };
            int[] sr = { 1, 2, 3, 2, 1, 4 };
            double[] sar = { 38.5, 56.0, 74.2, 52.0, 35.0, 96.5 };
            int[] sf = { 3, 2, 5, 4, 1, 7 };
            double[] sp = { 9500, 14000, 18500, 12500, 8800, 24000 };
            DateTime[] sdt = { new DateTime(2026, 1, 12), new DateTime(2026, 3, 5), new DateTime(2026, 5, 19), new DateTime(2026, 5, 28), new DateTime(2026, 9, 10), new DateTime(2026, 12, 14) };
            bool[] sre = { false, true, false, false, true, false };
            int[] sdi = { 1, 1, 3, 2, 4, 2 };
            for (int i = 0; i < sa.Length && count < Capacity; i++)
            {
                ids[count] = nextId++; addresses[count] = sa[i]; rooms[count] = sr[i]; areas[count] = sar[i];
                floors[count] = sf[i]; prices[count] = sp[i]; publishedDates[count] = sdt[i]; isRented[count] = sre[i]; districtIds[count] = sdi[i]; count++;
            }
            hasUnsavedChanges = true;
            Console.WriteLine($"Додано тестові дані (разом із адресою з роздільником «;»). Усього оголошень: {count}.");
        }

        static string ReadText(string p, int min, int max) { while (true) { Console.Write(p); string v = Normalize(Console.ReadLine() ?? ""); if (v.Length >= min && v.Length <= max) return v; } }
        static int ReadInt(string p, int min, int max) { while (true) { Console.Write(p); if (int.TryParse(Normalize(Console.ReadLine() ?? ""), out int v) && v >= min && v <= max) return v; } }
        static double ReadDouble(string p, double min, double max) { while (true) { Console.Write(p); if (double.TryParse(Normalize(Console.ReadLine() ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v; } }
        static DateTime ReadDate(string p) { while (true) { Console.Write(p); if (DateTime.TryParseExact(Normalize(Console.ReadLine() ?? ""), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d)) return d; } }
        static bool ReadBool(string p) { while (true) { Console.Write(p); string s = Normalize(Console.ReadLine() ?? "").ToLower(); if (s == "так") return true; if (s == "ні") return false; } }
        static void Pause() { Console.WriteLine("\nНатисніть будь-яку клавішу..."); Console.ReadKey(true); }
    }
}
