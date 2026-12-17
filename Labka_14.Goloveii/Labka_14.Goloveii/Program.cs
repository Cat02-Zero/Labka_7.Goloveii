using System;
using System.Globalization;
using System.Text;

namespace Labka_14.Goloveii
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;

        // Межі довжини текстових полів
        const int NameMax = 60;
        const int CompositionMax = 120;
        const int CatNameMax = 20;

        // Вид перевірки тексту за змістом
        const int KindAny = 0;         // без перевірки змісту
        const int KindName = 1;        // літери, пробіли, дефіси, апострофи
        const int KindComposition = 2; // те саме, плюс коми й крапки
        const int KindLogin = 3;       // літери, цифри, підкреслення

        // Користувачі
        const int UserCapacity = 20;
        const int MinPasswordLength = 4;
        const string RoleAdmin = "адміністратор";
        const string RoleUser = "користувач";

        // Сім паралельних масивів: однаковий індекс = один запис
        static int[] ids = new int[Capacity];                // Код (призначає програма)
        static string[] names = new string[Capacity];        // Назва
        static int[] sizeIds = new int[Capacity];            // Код розміру (посилання на довідник)
        static double[] prices = new double[Capacity];       // Ціна, грн
        static int[] prepTimes = new int[Capacity];          // Час приготування, хв
        static string[] compositions = new string[Capacity]; // Склад
        static bool[] vegetarian = new bool[Capacity];       // Чи вегетаріанська

        static int count = 0;  // Скільки комірок зайнято
        static int nextId = 1; // Наступний код

        // Довідник розмірів: три паралельні масиви
        static int[] catIds = new int[CatCapacity];          // Код розміру
        static string[] catNames = new string[CatCapacity];  // Назва розміру
        static bool[] catActive = new bool[CatCapacity];     // Чи активний (вимкнений не пропонується)

        static int catCount = 0;  // Скільки комірок довідника зайнято
        static int nextCatId = 1; // Наступний код розміру

        // Стовпці зведеної таблиці: проміжки часу приготування
        static string[] pivotColNames = { "до 16 хв", "17–19 хв", "від 20 хв" };

        // Користувачі: шість паралельних масивів
        static int[] userIds = new int[UserCapacity];            // Код користувача
        static string[] logins = new string[UserCapacity];       // Логін
        static int[] hashes = new int[UserCapacity];             // Відбиток пароля (самого пароля ніде немає)
        static string[] fullNames = new string[UserCapacity];    // Прізвище та ім'я
        static string[] roles = new string[UserCapacity];        // Роль
        static bool[] userActive = new bool[UserCapacity];       // Чи активний

        static int userCount = 0;  // Скільки комірок користувачів зайнято
        static int nextUserId = 1; // Наступний код користувача
        static int currentUser = -1; // Індекс того, хто увійшов; -1 — ніхто

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            CreateFirstAdmin(); // Порожнє сховище користувачів: програма сама створює адміністратора

            bool running = true;
            while (running)
            {
                if (currentUser < 0) // До входу доступні лише вхід і реєстрація
                {
                    running = StartScreen();
                    continue;
                }

                ShowMenu();
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAll(); Pause(); break;
                    case "2": AddItem(); Pause(); break;
                    case "3": SearchMenu(); Pause(); break;
                    case "4": EditItem(); Pause(); break;
                    case "5": DeleteItem(); Pause(); break;
                    case "6": ShowPivot(); Pause(); break;
                    case "7":
                    case "8":
                    case "9":
                        if (RequireAdmin()) ShowNotReady();
                        Pause(); break;
                    case "10": FillDemo(); Pause(); break;
                    case "11": ShowSummary(); Pause(); break;
                    case "12": CategoryMenu(); Pause(); break;
                    case "13": CodesMenu(); Pause(); break;
                    case "14": ChangePassword(); Pause(); break;
                    case "15": Logout(); Pause(); break;
                    case "0": running = false; ShowGoodbye(); break;
                    default: ShowUnknownChoice(); Pause(); break;
                }
            }
        }

        // Меню залежить від ролі: звичайний користувач бачить лише перегляд, пошук і звіти
        static void ShowMenu()
        {
            bool admin = IsAdmin();

            Console.WriteLine($"=== Піцерія: меню === ({logins[currentUser]}, {roles[currentUser]})");
            Console.WriteLine("1 — показати всі записи");
            if (admin) Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — знайти за умовою");
            if (admin)
            {
                Console.WriteLine("4 — змінити запис");
                Console.WriteLine("5 — видалити запис");
            }
            Console.WriteLine("6 — зведена таблиця");
            if (admin)
            {
                Console.WriteLine("7 — зберегти у файл");
                Console.WriteLine("8 — завантажити з файлу");
                Console.WriteLine("9 — експорт у CSV");
                Console.WriteLine("10 — заповнити тестовими даними");
            }
            Console.WriteLine("11 — підсумки");
            if (admin) Console.WriteLine("12 — довідник розмірів");
            Console.WriteLine("13 — дослід: коди символів");
            Console.WriteLine("14 — змінити пароль");
            Console.WriteLine("15 — вийти з облікового запису");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void ShowGoodbye() => Console.WriteLine("До побачення.");

        static void ShowUnknownChoice() => Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");

        static void ShowNotReady() => Console.WriteLine("Поки не зроблено.");

        // Пауза й очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // ---------- Коди символів ----------
        static void CodesMenu()
        {
            Console.WriteLine("Введіть рядок для дослідження (латиниця, кирилиця, цифри, емодзі).");
            string text = ReadText("Рядок: ", 1, 40);
            Console.WriteLine();
            ExploreCodes(text);
        }

        // Для кожного символа: код у Unicode і кількість байтів у UTF-8; підсумок у символах і байтах
        static void ExploreCodes(string text)
        {
            Console.WriteLine($"{"Символ",-10}{"Код",10}{"Байтів",8}");

            int symbols = 0;
            int i = 0;
            while (i < text.Length)
            {
                string symbol;
                int code;

                // Емодзі в string — це дві частини (сурогатна пара), а не один char
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    symbol = text.Substring(i, 2);
                    code = char.ConvertToUtf32(text[i], text[i + 1]);
                    i += 2;
                }
                else
                {
                    symbol = text[i].ToString();
                    code = (int)text[i]; // char — це номер у таблиці Unicode
                    i++;
                }

                int bytes = Encoding.UTF8.GetByteCount(symbol);
                string shown = symbol == " " ? "(пробіл)" : symbol;
                Console.WriteLine($"{shown,-10}{code,10}{bytes,8}");
                symbols++;
            }

            Console.WriteLine($"\nСимволів: {symbols} (Length: {text.Length}), байтів у UTF-8: {Encoding.UTF8.GetByteCount(text)}");
        }

        // ---------- Користувачі ----------
        // Навчальний відбиток пароля: множення на 31 робить «абв» і «вба» різними.
        // Переповнення int тут допустиме: число просто «обертається».
        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        // Пароль без показу: замість символів — зірочки; Backspace стирає останній символ
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true); // true — не показувати клавішу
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
                        Console.Write("\b \b"); // крок назад, пробіл поверх зірочки, ще крок назад
                    }
                    continue;
                }

                if (char.IsControl(key.KeyChar)) continue; // Tab, Esc та інші службові клавіші

                password += key.KeyChar;
                Console.Write("*");
            }
        }

        // Пошук користувача за логіном без урахування регістру; -1, якщо немає
        static int FindUserByLogin(string login)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)) return i;
            }
            return -1;
        }

        // Єдине місце, де заповнюються шість масивів користувачів
        static bool StoreUser(string login, int hash, string fullName, string role)
        {
            if (userCount == UserCapacity) return false;

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            hashes[userCount] = hash;
            fullNames[userCount] = fullName;
            roles[userCount] = role;
            userActive[userCount] = true;

            userCount++;
            nextUserId++;
            return true;
        }

        // Порожнє сховище: програма створює першого адміністратора; пароль він придумує сам
        static void CreateFirstAdmin()
        {
            if (userCount > 0) return;

            Console.WriteLine("Сховище користувачів порожнє: створюється адміністратор (логін admin).");
            string password;
            while (true)
            {
                password = ReadPassword("Придумайте пароль адміністратора: ");
                if (password.Length >= MinPasswordLength) break;
                Console.WriteLine("Пароль закороткий.");
            }

            StoreUser("admin", PasswordHash(password), "Адміністратор", RoleAdmin);
            Console.WriteLine("Адміністратора створено.");
            Pause();
        }

        // Початковий екран; false — вийти з програми
        static bool StartScreen()
        {
            Console.WriteLine("=== Вхід у застосунок ===");
            Console.WriteLine("1 — увійти");
            Console.WriteLine("2 — зареєструватися");
            Console.WriteLine("0 — вихід");
            int choice = ReadInt("Ваш вибір: ", 0, 2);
            Console.WriteLine();

            if (choice == 0)
            {
                ShowGoodbye();
                return false;
            }

            if (choice == 1)
            {
                int index = Login();
                if (index >= 0)
                {
                    currentUser = index;
                    Console.WriteLine($"Вітаємо, {fullNames[index]} ({roles[index]}).");
                }
            }
            else
            {
                Register();
            }

            Pause();
            return true;
        }

        // Реєстрація: роль завжди «користувач», обирати її не можна
        static bool Register()
        {
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadText("Логін: ", 3, 20, KindLogin);
            if (FindUserByLogin(login) >= 0) // Логін унікальний без урахування регістру
            {
                Console.WriteLine("Такий логін уже зайнятий.");
                return false;
            }

            string password = ReadPassword("Пароль: ");
            if (password.Length < MinPasswordLength)
            {
                Console.WriteLine("Пароль закороткий.");
                return false;
            }

            string fullName = ReadText("Прізвище та ім'я: ", 2, 40, KindName);
            StoreUser(login, PasswordHash(password), fullName, RoleUser);
            Console.WriteLine($"Користувача {login} створено.");
            return true;
        }

        // Вхід: повертає індекс користувача або -1; одне повідомлення на обидві помилки,
        // щоб сторонній не міг з'ясувати, які логіни існують
        static int Login()
        {
            string login = ReadText("Логін: ", 1, 20);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password); // Порівнюємо відбитки, а не паролі

            int index = FindUserByLogin(login);
            if (index >= 0 && hashes[index] == hash && userActive[index]) return index;

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void Logout()
        {
            currentUser = -1;
            Console.WriteLine("Ви вийшли з облікового запису.");
        }

        // ---------- Ролі ----------
        static bool IsAdmin()
        {
            return currentUser >= 0 && roles[currentUser] == RoleAdmin;
        }

        // Перевірка прав усередині методів: сховати пункт меню — не те саме, що заборонити дію
        static bool RequireAdmin()
        {
            if (IsAdmin()) return true;
            Console.WriteLine("Недостатньо прав: дія доступна лише адміністратору.");
            return false;
        }

        // Зміна пароля: поточний, потім двічі новий
        static void ChangePassword()
        {
            if (currentUser < 0)
            {
                Console.WriteLine("Спершу потрібно увійти.");
                return;
            }

            string old = ReadPassword("Поточний пароль: ");
            if (PasswordHash(old) != hashes[currentUser])
            {
                Console.WriteLine("Неправильний поточний пароль.");
                return;
            }

            string first = ReadPassword("Новий пароль: ");
            if (first.Length < MinPasswordLength)
            {
                Console.WriteLine("Пароль закороткий.");
                return;
            }

            string second = ReadPassword("Повторіть новий пароль: ");
            if (first != second)
            {
                Console.WriteLine("Паролі не збігаються, пароль не змінено.");
                return;
            }

            hashes[currentUser] = PasswordHash(first);
            Console.WriteLine("Пароль змінено.");
        }

        // ---------- Запис у сховище ----------
        // Єдине місце, де заповнюються всі сім масивів
        static bool Store(string name, int sizeId, double price, int prepTime, string composition, bool isVegetarian)
        {
            if (count == Capacity) return false; // Перевірка до запису

            ids[count] = nextId;
            names[count] = name;
            sizeIds[count] = sizeId;
            prices[count] = price;
            prepTimes[count] = prepTime;
            compositions[count] = composition;
            vegetarian[count] = isVegetarian;

            count++;  // Після присвоєнь
            nextId++;
            return true;
        }

        static void AddItem()
        {
            if (!RequireAdmin()) return; // Захист у самому методі, а не лише прихований пункт меню
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене, місця немає.");
                return;
            }

            // Без активних розмірів запис не можна створити: нічого обирати
            if (CountActive() == 0)
            {
                Console.WriteLine("Немає активних розмірів. Спершу додайте їх у довіднику (пункт 12).");
                return;
            }

            string name = ReadText("Назва: ", 2, NameMax, KindName);
            int sizeId = ChooseCategory(0); // Перелік активних розмірів і вибір коду
            double price = ReadDouble("Ціна, грн (0–10000): ", 0, 10000);
            int prepTime = ReadInt("Час приготування, хв (1–180): ", 1, 180);
            string composition = ReadText("Склад: ", 3, CompositionMax, KindComposition);
            bool isVegetarian = ReadYesNo("Вегетаріанська? (так/ні): ");

            Store(name, sizeId, price, prepTime, composition, isVegetarian);
            Console.WriteLine($"Додано позицію №{ids[count - 1]}. Зайнято {count} з {Capacity}.");
        }

        // Готові записи без запитань; розміри беруться з довідника за назвою
        static void FillDemo()
        {
            if (!RequireAdmin()) return; // Захист у самому методі, а не лише прихований пункт меню
            int small = EnsureCategory("Мала");
            int medium = EnsureCategory("Середня");
            int large = EnsureCategory("Велика");
            int family = EnsureCategory("Сімейна");

            if (small < 0 || medium < 0 || large < 0 || family < 0)
            {
                Console.WriteLine("Довідник заповнений, тестові дані не додано.");
                return;
            }

            Store("Маргарита", medium, 189, 15, "Томатний соус, моцарела, базилік", true);
            Store("Пепероні", large, 249, 18, "Томатний соус, моцарела, пепероні", false);
            Store("Чотири сири", medium, 279.5, 20, "Моцарела, горгонзола, пармезан, чеддер", true);
            Store("Гавайська", large, 259, 18, "Томатний соус, моцарела, шинка, ананас", false);
            Store("Диявола", family, 299, 22, "Томатний соус, салямі, перець чилі", false);
            Store("Вегетаріанська", medium, 219, 16, "Томатний соус, гриби, перець, оливки", true);
            Console.WriteLine($"Тестові дані додано. Зайнято {count} з {Capacity}.");
        }

        // ---------- Довідник розмірів ----------
        // Пошук позиції довідника за назвою без урахування регістру; -1, якщо немає
        static int FindCategoryByName(string name)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase)) return i;
            }
            return -1;
        }

        // Єдине місце, де заповнюються три масиви довідника; повертає код або -1, якщо місця немає
        static int StoreCategory(string name)
        {
            if (catCount == CatCapacity) return -1;

            int id = nextCatId;
            catIds[catCount] = id;
            catNames[catCount] = name;
            catActive[catCount] = true;

            catCount++;
            nextCatId++;
            return id;
        }

        // Код існуючого розміру за назвою; якщо такого ще немає, розмір додається
        static int EnsureCategory(string name)
        {
            int index = FindCategoryByName(name);
            if (index >= 0) return catIds[index];
            return StoreCategory(name);
        }

        // Позиція розміру в довіднику за кодом; -1, якщо коду немає
        static int CategoryIndex(int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id) return i;
            }
            return -1;
        }

        // Код у назву; вимкнений розмір теж має назву
        static string CategoryName(int id)
        {
            int index = CategoryIndex(id);
            if (index >= 0) return catNames[index];
            return "(невідома)"; // Код вказує на неіснуючу позицію
        }

        static int CountActive()
        {
            int active = 0;
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i]) active++;
            }
            return active;
        }

        static void CategoryMenu()
        {
            if (!RequireAdmin()) return; // Захист у самому методі, а не лише прихований пункт меню
            Console.WriteLine("=== Довідник розмірів ===");
            Console.WriteLine("1 — показати всі");
            Console.WriteLine("2 — додати розмір");
            Console.WriteLine("3 — вимкнути розмір");
            Console.WriteLine("4 — увімкнути розмір");
            Console.WriteLine("0 — назад");
            int mode = ReadInt("Ваш вибір: ", 0, 4);

            switch (mode)
            {
                case 1: ShowCategories(); break;
                case 2: AddCategory(); break;
                case 3: SetCategoryActive(false); break;
                case 4: SetCategoryActive(true); break;
            }
        }

        static void AddCategory()
        {
            if (!RequireAdmin()) return; // Захист у самому методі, а не лише прихований пункт меню
            if (catCount == CatCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }

            string name = ReadText("Назва розміру: ", 2, CatNameMax, KindName);

            if (FindCategoryByName(name) >= 0) // Назва унікальна
            {
                Console.WriteLine("Такий розмір уже є.");
                return;
            }

            int id = StoreCategory(name);
            Console.WriteLine($"Додано розмір №{id}: {name}.");
        }

        static void ShowCategories()
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            Console.WriteLine($"{"Код",4}  {"Назва",-14}{"Стан",-10}");
            for (int i = 0; i < catCount; i++)
            {
                Console.WriteLine($"{catIds[i],4}  {Fit(catNames[i], 13)} {(catActive[i] ? "активний" : "вимкнений"),-10}");
            }
        }

        // Вимкнення й повернення розміру: позиція не видаляється, а лише змінює прапорець
        static void SetCategoryActive(bool active)
        {
            if (!RequireAdmin()) return; // Захист у самому методі, а не лише прихований пункт меню
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            ShowCategories();
            int id = ReadInt("Код розміру: ", 1, 1000000);
            int index = CategoryIndex(id);

            if (index == -1)
            {
                Console.WriteLine($"Розміру №{id} немає.");
                return;
            }

            if (catActive[index] == active)
            {
                Console.WriteLine(active ? "Розмір уже активний." : "Розмір уже вимкнений.");
                return;
            }

            catActive[index] = active;
            Console.WriteLine(active
                ? $"Розмір №{id} ({catNames[index]}) увімкнено."
                : $"Розмір №{id} ({catNames[index]}) вимкнено.");
        }

        // Показує активні розміри й питає код. Якщо current > 0, порожній Enter лишає поточний код.
        // Код приймається, лише якщо такий розмір існує й не вимкнений.
        static int ChooseCategory(int current)
        {
            if (CountActive() == 0)
            {
                Console.WriteLine("Активних розмірів немає, код розміру лишається без змін.");
                return current;
            }

            Console.WriteLine("Доступні розміри:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i]) Console.WriteLine($"  {catIds[i]} — {catNames[i]}");
            }

            while (true)
            {
                if (current > 0) Console.Write($"Код розміру [{current} — {CategoryName(current)}]: ");
                else Console.Write("Код розміру: ");

                string text = (Console.ReadLine() ?? "").Trim();
                if (current > 0 && text.Length == 0) return current;

                if (int.TryParse(text, out int id))
                {
                    int index = CategoryIndex(id);
                    if (index >= 0 && catActive[index]) return id;
                }
                Console.WriteLine("Помилка: оберіть код зі списку.");
            }
        }

        // ---------- Рядки: нормалізація й перевірка ----------
        // Прибирає пробіли по краях і стискає подвійні пробіли всередині
        static string Normalize(string? input)
        {
            if (input == null) return "";

            string result = input.Trim(); // Trim повертає новий рядок, тому присвоюємо
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " "); // За один прохід «а   б» стає «а  б», тому while
            }
            return result;
        }

        // Усі символи — літери або з extraChars, літер не менше minLetters
        static bool IsTextOk(string value, string extraChars, int minLetters)
        {
            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i]; // Символ, тому порівнюємо з одинарними лапками
                if (char.IsLetter(c)) letters++;
                else if (extraChars.IndexOf(c) < 0) return false; // Цифра чи службовий символ
            }
            return letters >= minLetters;
        }

        // Назва або прізвище: літери, пробіли, дефіси, апострофи; щонайменше дві літери
        static bool LooksLikeName(string value)
        {
            return IsTextOk(value, " -'’", 2);
        }

        // Склад: те саме, плюс коми й крапки
        static bool LooksLikeComposition(string value)
        {
            return IsTextOk(value, " ,.-'’", 2);
        }

        // Порожній рядок, якщо значення прийнятне; інакше текст помилки
        static string CheckText(string value, int kind)
        {
            if (kind == KindName && !LooksLikeName(value))
                return "Помилка: лише літери, пробіли, дефіси й апострофи, щонайменше дві літери.";
            if (kind == KindComposition && !LooksLikeComposition(value))
                return "Помилка: лише літери, пробіли, коми, крапки, дефіси й апострофи.";
            if (kind == KindLogin && !LooksLikeLogin(value))
                return "Помилка: логін — лише літери, цифри й підкреслення.";
            return "";
        }

        // Логін: літери, цифри, підкреслення
        static bool LooksLikeLogin(string value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!char.IsLetterOrDigit(c) && c != '_') return false;
            }
            return true;
        }

        // Обрізає задовге значення з «…» і доповнює закоротке пробілами до width
        static string Fit(string value, int width)
        {
            if (value.Length <= width) return value.PadRight(width); // Перевірка до Substring
            return value.Substring(0, width - 1) + "…";
        }

        // ---------- Введення з перевіркою ----------
        // Нормалізує введення, перевіряє довжину й (за kind) зміст
        static string ReadText(string prompt, int minLength, int maxLength, int kind = KindAny)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} симв.");
                    continue;
                }
                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }

                string error = CheckText(value, kind);
                if (error.Length > 0)
                {
                    Console.WriteLine(error);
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
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Помилка: потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim().Replace(',', '.'); // Кома або крапка
                if (double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Помилка: потрібне число від {min} до {max}.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (answer == "так") return true;
                if (answer == "ні") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        // Те саме для зміни запису: порожній Enter (або самі пробіли) лишає поточне значення
        static string ReadTextOrKeep(string prompt, string current, int minLength, int maxLength, int kind = KindAny)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (value.Length == 0) return current;

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} симв.");
                    continue;
                }
                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }

                string error = CheckText(value, kind);
                if (error.Length > 0)
                {
                    Console.WriteLine(error);
                    continue;
                }
                return value;
            }
        }

        static int ReadIntOrKeep(string prompt, int current, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text.Length == 0) return current;
                if (int.TryParse(text, out int value) && value >= min && value <= max) return value;
                Console.WriteLine($"Помилка: потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDoubleOrKeep(string prompt, double current, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (text.Length == 0) return current;
                if (double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Помилка: потрібне число від {min} до {max}.");
            }
        }

        static bool ReadYesNoOrKeep(string prompt, bool current)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (answer.Length == 0) return current;
                if (answer == "так") return true;
                if (answer == "ні") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        // ---------- Пошук ----------
        // Повертає індекс за номером запису або -1
        static int FindIndexById(int[] codes, int itemCount, int id)
        {
            for (int i = 0; i < itemCount; i++)
            {
                if (codes[i] == id) return i; // Знайшли — виходить одразу
            }
            return -1;
        }

        static void SearchMenu()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            Console.WriteLine("1 — за текстом (назва, склад, розмір)");
            Console.WriteLine("2 — за діапазоном ціни");
            int mode = ReadInt("Ваш вибір: ", 1, 2);
            if (mode == 1) SearchByText();
            else SearchByPrice();
        }

        // Пошук в усіх текстових полях (назва, склад, розмір) без урахування регістру.
        // Поруч із результатом показується, у яких полях знайшлося.
        static void SearchByText()
        {
            Console.Write("Запит: ");
            string query = Normalize(Console.ReadLine());
            if (query.Length == 0)
            {
                Console.WriteLine("Нічого шукати.");
                return;
            }

            Console.WriteLine("1 — шукати будь-де в значенні");
            Console.WriteLine("2 — шукати з початку значення");
            bool fromStart = ReadInt("Режим: ", 1, 2) == 2;

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string fields = MatchedFields(i, query, fromStart);
                if (fields.Length > 0)
                {
                    if (found == 0) PrintHeader();
                    PrintRow(i);
                    Console.WriteLine($"      збіг: {fields}");
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            else Console.WriteLine($"\nЗнайдено записів: {found}.");
        }

        // Назви полів запису i, у яких є збіг із запитом
        static string MatchedFields(int i, string query, bool fromStart)
        {
            string fields = "";
            if (TextMatches(names[i], query, fromStart)) fields = "назва";
            if (TextMatches(compositions[i], query, fromStart)) fields = AppendField(fields, "склад");
            if (TextMatches(CategoryName(sizeIds[i]), query, fromStart)) fields = AppendField(fields, "розмір");
            return fields;
        }

        // Режим «з початку» — StartsWith, режим «будь-де» — IndexOf; регістр не враховується
        static bool TextMatches(string field, string query, bool fromStart)
        {
            if (fromStart) return field.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            return field.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static string AppendField(string list, string field)
        {
            if (list.Length == 0) return field;
            return list + ", " + field;
        }

        static void SearchByPrice()
        {
            double from = ReadDouble("Ціна від, грн (0–10000): ", 0, 10000);
            double to = ReadDouble("Ціна до, грн (0–10000): ", 0, 10000);

            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа більша за верхню.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (found == 0) PrintHeader();
                    PrintRow(i);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine("Нічого не знайдено.");
            else Console.WriteLine($"\nЗнайдено: {found}.");
        }

        // ---------- Зміна запису ----------
        static void EditItem()
        {
            if (!RequireAdmin()) return; // Захист у самому методі, а не лише прихований пункт меню
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер позиції: ", 1, 1000000);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Позиції №{id} немає.");
                return;
            }

            Console.WriteLine("Порожній Enter лишає поле без змін. Номер не редагується.");
            names[index] = ReadTextOrKeep($"Назва [{names[index]}]: ", names[index], 2, NameMax, KindName);
            sizeIds[index] = ChooseCategory(sizeIds[index]);
            prices[index] = ReadDoubleOrKeep($"Ціна [{prices[index]:F2}]: ", prices[index], 0, 10000);
            prepTimes[index] = ReadIntOrKeep($"Час, хв [{prepTimes[index]}]: ", prepTimes[index], 1, 180);
            compositions[index] = ReadTextOrKeep($"Склад [{compositions[index]}]: ", compositions[index], 3, CompositionMax, KindComposition);
            vegetarian[index] = ReadYesNoOrKeep($"Вегетаріанська [{(vegetarian[index] ? "так" : "ні")}]: ", vegetarian[index]);
            Console.WriteLine($"Позицію №{id} змінено.");
        }

        // ---------- Видалення зі зсувом ----------
        static void DeleteItem()
        {
            if (!RequireAdmin()) return; // Захист у самому методі, а не лише прихований пункт меню
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер позиції: ", 1, 1000000);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Позиції №{id} немає.");
                return;
            }

            if (!ReadYesNo($"Видалити позицію №{id} ({names[index]})? (так/ні): "))
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            // Зсув уліво в усіх сімох масивах; цикл до count - 1, бо береться i + 1
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                names[i] = names[i + 1];
                sizeIds[i] = sizeIds[i + 1];
                prices[i] = prices[i + 1];
                prepTimes[i] = prepTimes[i + 1];
                compositions[i] = compositions[i + 1];
                vegetarian[i] = vegetarian[i + 1];
            }

            count--; // Остання комірка тепер поза count
            Console.WriteLine($"Позицію №{id} видалено. Лишилося записів: {count}.");
        }

        // ---------- Підсумки за один прохід ----------
        // Усе рахується в одному циклі, результати віддаються через out
        static void CalculateSummary(double[] values, int[] codes, bool[] flags, int itemCount,
            out double min, out int minId, out double max, out int maxId, out double average, out int flagCount)
        {
            min = max = average = 0;
            minId = maxId = 0;
            flagCount = 0;
            if (itemCount == 0) return; // Порожнє сховище: нулі, без NaN

            min = max = values[0]; // Початок з першого елемента, а не з нуля
            minId = maxId = codes[0];
            double sum = 0;

            for (int i = 0; i < itemCount; i++)
            {
                sum += values[i];
                if (values[i] < min) { min = values[i]; minId = codes[i]; }
                if (values[i] > max) { max = values[i]; maxId = codes[i]; }
                if (flags[i]) flagCount++;
            }

            average = sum / itemCount; // itemCount > 0
        }

        static void ShowSummary()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, підсумків немає.");
                return;
            }

            CalculateSummary(prices, ids, vegetarian, count,
                out double min, out int minId, out double max, out int maxId, out double average, out int vegCount);

            Console.WriteLine($"Записів: {count}");
            Console.WriteLine($"Середній чек (середня ціна): {average:F2} грн");
            Console.WriteLine($"Найдешевша позиція: №{minId}, {min:F2} грн");
            Console.WriteLine($"Найдорожча позиція: №{maxId}, {max:F2} грн");
            Console.WriteLine($"Вегетаріанських позицій: {vegCount}");
        }

        // ---------- Зведена таблиця ----------
        // Рядки — розміри з довідника, стовпці — проміжки часу приготування.
        // Режим 1 — кількість записів, режим 2 — сума цін. Один метод, режим — параметр.
        // Нічого не виводить: тільки рахує й повертає сітку.
        static double[,] BuildGrid(int mode)
        {
            double[,] grid = new double[catCount, pivotColNames.Length];

            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(sizeIds[k]); // Позиція розміру в довіднику
                int col = PrepColumn(prepTimes[k]);  // Індекс проміжку часу

                if (row >= 0) // Код неіснуючого розміру пропускаємо
                {
                    grid[row, col] += mode == 1 ? 1 : prices[k];
                }
            }

            return grid;
        }

        // Час приготування -> індекс стовпця (0, 1 або 2)
        static int PrepColumn(int minutes)
        {
            if (minutes <= 16) return 0;
            if (minutes <= 19) return 1;
            return 2;
        }

        static void ShowPivot()
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній, зведену таблицю будувати нема з чого.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Записів поки немає, зведена таблиця порожня.");
                return;
            }

            Console.WriteLine("1 — кількість записів");
            Console.WriteLine("2 — сума цін, грн");
            int mode = ReadInt("Що показувати: ", 1, 2);
            Console.WriteLine();

            PrintPivot(BuildGrid(mode), mode);

            // Записи з кодом, якого немає в довіднику, у таблицю не потрапляють
            int skipped = 0;
            for (int k = 0; k < count; k++)
            {
                if (CategoryIndex(sizeIds[k]) < 0) skipped++;
            }
            if (skipped > 0)
                Console.WriteLine($"Записів без розміру в довіднику: {skipped} (у таблицю не входять).");
        }

        // Виведення сітки з підсумками: стовпець праворуч, рядок знизу, загальний підсумок у куті
        static void PrintPivot(double[,] grid, int mode)
        {
            int rows = grid.GetLength(0); // Кількість рядків, а не grid.Length
            int cols = grid.GetLength(1);
            string format = mode == 1 ? "F0" : "F2";

            Console.WriteLine(mode == 1
                ? "Кількість записів: розмір і час приготування"
                : "Сума цін, грн: розмір і час приготування");

            Console.Write($"{"Розмір",-14}");
            for (int j = 0; j < cols; j++) Console.Write($"{pivotColNames[j],11}");
            Console.WriteLine($"{"Разом",11}");

            double[] colTotals = new double[cols]; // Накопичуються через усю таблицю
            double grandTotal = 0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0; // Свій для кожного рядка
                Console.Write(Fit(catNames[i], 13) + " ");

                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{grid[i, j].ToString(format),11}");
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                }

                Console.WriteLine($"{rowTotal.ToString(format),11}"); // Після внутрішнього циклу
                grandTotal += rowTotal; // Сума підсумків рядків
            }

            double colSum = 0; // Сума підсумків стовпців
            Console.Write($"{"Разом",-14}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{colTotals[j].ToString(format),11}");
                colSum += colTotals[j];
            }
            Console.WriteLine($"{grandTotal.ToString(format),11}");

            Console.WriteLine();
            Console.WriteLine($"Перевірка: сума підсумків рядків = {grandTotal.ToString(format)}, сума підсумків стовпців = {colSum.ToString(format)}.");
            Console.WriteLine(Math.Abs(grandTotal - colSum) < 0.005 ? "Суми збіглися." : "Помилка: суми не збіглися.");
        }

        // ---------- Виведення таблицею ----------
        // Повертає середній чек (середню ціну позиції); нічого не виводить
        static double CalculateAverageCheck(double[] values, int itemCount)
        {
            if (itemCount == 0) return 0; // Без ділення на нуль

            double sum = 0;
            for (int i = 0; i < itemCount; i++)
                sum += values[i];
            return sum / itemCount;
        }

        static void PrintHeader()
        {
            Console.WriteLine($"{"№",4}{"Назва",-18}{"Розмір",-10}{"Ціна",10}{"Хв",5}  {"Склад",-40}{"Вегет.",8}");
        }

        static void PrintRow(int i)
        {
            string mark = vegetarian[i] ? "так" : "ні";
            string name = Fit(names[i], 17) + " ";                  // Назва не розсуває стовпці
            string size = Fit(CategoryName(sizeIds[i]), 9) + " ";
            string composition = Fit(compositions[i], 40);
            Console.WriteLine($"{ids[i],4}{name}{size}{prices[i],10:F2}{prepTimes[i],5}  {composition}{mark,8}");
        }

        static void ShowAll()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintHeader();
            for (int i = 0; i < count; i++) PrintRow(i); // До count, а не до Capacity
            Console.WriteLine($"\nЗаписів: {count}.");
            Console.WriteLine($"Середній чек: {CalculateAverageCheck(prices, count):F2} грн.");
        }
    }
} 