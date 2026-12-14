using System;
using System.Globalization;
using System.Text;

namespace Labka_12.Goloveii
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;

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

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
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
                    case "6":
                    case "7":
                    case "8":
                    case "9":
                        ShowNotReady(); Pause(); break;
                    case "10": FillDemo(); Pause(); break;
                    case "11": ShowSummary(); Pause(); break;
                    case "12": CategoryMenu(); Pause(); break;
                    case "0": running = false; ShowGoodbye(); break;
                    default: ShowUnknownChoice(); Pause(); break;
                }
            }
        }

        // ---------- Меню ----------
        static void ShowMenu()
        {
            Console.WriteLine("=== Піцерія: меню ===");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — знайти за умовою");
            Console.WriteLine("4 — змінити запис");
            Console.WriteLine("5 — видалити запис");
            Console.WriteLine("6 — зведена таблиця");
            Console.WriteLine("7 — зберегти у файл");
            Console.WriteLine("8 — завантажити з файлу");
            Console.WriteLine("9 — експорт у CSV");
            Console.WriteLine("10 — заповнити тестовими даними");
            Console.WriteLine("11 — підсумки");
            Console.WriteLine("12 — довідник розмірів");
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

            string name = ReadText("Назва: ", 2);
            int sizeId = ChooseCategory(0); // Перелік активних розмірів і вибір коду
            double price = ReadDouble("Ціна, грн (0–10000): ", 0, 10000);
            int prepTime = ReadInt("Час приготування, хв (1–180): ", 1, 180);
            string composition = ReadText("Склад: ", 1);
            bool isVegetarian = ReadYesNo("Вегетаріанська? (так/ні): ");

            Store(name, sizeId, price, prepTime, composition, isVegetarian);
            Console.WriteLine($"Додано позицію №{ids[count - 1]}. Зайнято {count} з {Capacity}.");
        }

        // Готові записи без запитань; розміри беруться з довідника за назвою
        static void FillDemo()
        {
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
                if (catNames[i].ToLower() == name.ToLower()) return i;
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
            if (catCount == CatCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }

            string name = ReadText("Назва розміру: ", 2);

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
                Console.WriteLine($"{catIds[i],4}  {catNames[i],-14}{(catActive[i] ? "активний" : "вимкнений"),-10}");
            }
        }

        // Вимкнення й повернення розміру: позиція не видаляється, а лише змінює прапорець
        static void SetCategoryActive(bool active)
        {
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

        // ---------- Введення з перевіркою ----------
        static string ReadText(string prompt, int minLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text.Length >= minLength) return text;
                Console.WriteLine($"Помилка: потрібно щонайменше {minLength} симв.");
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

        // Варіанти для зміни запису: порожній Enter лишає поточне значення
        static string ReadTextOrKeep(string prompt, string current, int minLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text.Length == 0) return current;
                if (text.Length >= minLength) return text;
                Console.WriteLine($"Помилка: потрібно щонайменше {minLength} симв.");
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

            Console.WriteLine("1 — за частиною назви");
            Console.WriteLine("2 — за діапазоном ціни");
            int mode = ReadInt("Ваш вибір: ", 1, 2);
            if (mode == 1) SearchByName();
            else SearchByPrice();
        }

        // Поки що чутливий до регістру
        static void SearchByName()
        {
            string query = ReadText("Частина назви: ", 1);
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (names[i].Contains(query))
                {
                    if (found == 0) PrintHeader(); // Шапка лише коли є що показати
                    PrintRow(i);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine("Нічого не знайдено.");
            else Console.WriteLine($"\nЗнайдено: {found}.");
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
            names[index] = ReadTextOrKeep($"Назва [{names[index]}]: ", names[index], 2);
            sizeIds[index] = ChooseCategory(sizeIds[index]);
            prices[index] = ReadDoubleOrKeep($"Ціна [{prices[index]:F2}]: ", prices[index], 0, 10000);
            prepTimes[index] = ReadIntOrKeep($"Час, хв [{prepTimes[index]}]: ", prepTimes[index], 1, 180);
            compositions[index] = ReadTextOrKeep($"Склад [{compositions[index]}]: ", compositions[index], 1);
            vegetarian[index] = ReadYesNoOrKeep($"Вегетаріанська [{(vegetarian[index] ? "так" : "ні")}]: ", vegetarian[index]);
            Console.WriteLine($"Позицію №{id} змінено.");
        }

        // ---------- Видалення зі зсувом ----------
        static void DeleteItem()
        {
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
            Console.WriteLine($"{ids[i],4}{names[i],-18}{CategoryName(sizeIds[i]),-10}{prices[i],10:F2}{prepTimes[i],5}  {compositions[i],-40}{mark,8}");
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