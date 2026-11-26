using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Practice_7.Goloveii
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string marksFile = Path.Combine(AppContext.BaseDirectory, "marks.txt");
            string metersFile = Path.Combine(AppContext.BaseDirectory, "meters.txt");
            string errorsFile = Path.Combine(AppContext.BaseDirectory, "meters_errors.txt");
            CreateTestFiles(marksFile, metersFile);

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ProcessMarks(marksFile); break;
                    case "2": ReportErrors(marksFile); break;
                    case "3": DemoSplit(); break;
                    case "4": DemoAmount(); break;
                    case "5": DemoDate(); break;
                    case "6": ProcessMeters(metersFile, errorsFile); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту."); break;
                }

                if (running) Pause();
            }
        }

        // Головне меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Практична робота №7 ===");
            Console.WriteLine("1 — розбір marks.txt");
            Console.WriteLine("2 — таблиця битих рядків marks.txt");
            Console.WriteLine("3 — розбити рядок на поля");
            Console.WriteLine("4 — перевірити суму");
            Console.WriteLine("5 — перевірити дату");
            Console.WriteLine("6 — показники лічильників (meters.txt)");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Пауза й очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть Enter...");
            Console.ReadLine();
            Console.Clear();
        }

        // Створює тестові файли marks.txt і meters.txt, якщо їх ще немає
        static void CreateTestFiles(string marksFile, string metersFile)
        {
            if (!File.Exists(marksFile))
            {
                string[] marks =
                {
                    "Коваль Олена;3;28.10.2026;4",
                    "Дідик Роман;3;28.10.2026;5",
                    "Пилипчинець Марта;3;29.10.2026",
                    "Гаврош Іван;3;29.10.2026;відм.",
                    "Левдар Софія;3;29.10.2026;7",
                    ";3;30.10.2026;4",
                    "Мотря Андрій;3;30.10.2026;3",
                    "Бойко Тарас ; 4 ; 02.11.2026 ; 5",
                    "Мельник Оксана;4;31.02.2026;4",
                    "Шевчук Дмитро;4;03.11.2026;4;1",
                    "Ткач Юлія;4;05.11.2026;5",
                    "Романюк Петро;25;06.11.2026;4",
                    ""
                };
                File.WriteAllLines(marksFile, marks, Encoding.UTF8);
            }

            if (!File.Exists(metersFile))
            {
                string[] meters =
                {
                    "12345678;вул. Шевченка, 12;15.11.2026;1200;1275",
                    "23456789;вул. Франка, 5;15.11.2026;800;950",
                    "3456789;вул. Лесі Українки, 7;15.11.2026;500;560",
                    "45678901;;15.11.2026;300;340",
                    "56789012;вул. Грушевського, 20;31.02.2026;100;180",
                    "67890123;вул. Миру, 3;15.11.2026;abc;400",
                    "78901234;вул. Садова, 9;15.11.2026;900;850",
                    "89012345;вул. Лісова, 1;15.11.2026;-20;40",
                    "90123456;вул. Польова, 14;15.11.2026;2000;2210",
                    "11223344;вул. Центральна, 8;31.12.2030;100;150",
                    "22334455;вул. Зелена, 2;15.11.2026;450",
                    "33445566;вул. Нова, 6; 16.11.2026 ;600;690"
                };
                File.WriteAllLines(metersFile, meters, Encoding.UTF8);
            }
        }

        // Завдання 1: розбиває рядок за ';', обрізає пробіли, перевіряє кількість полів
        static bool SplitFields(string line, int expected, out string[] fields, out string error)
        {
            fields = line.Split(';');
            for (int i = 0; i < fields.Length; i++)
            {
                fields[i] = fields[i].Trim();
            }
            error = "";
            if (fields.Length != expected)
            {
                error = $"очікувалося {expected} {FieldsWord(expected)}, отримано {fields.Length}";
                return false;
            }
            return true;
        }

        // Завдання 1: те саме, але виводить повідомлення про помилку
        static bool TrySplitFields(string line, int expected, out string[] fields)
        {
            bool ok = SplitFields(line, expected, out fields, out string error);
            if (!ok)
            {
                Console.WriteLine($"Помилка: {error}");
            }
            return ok;
        }

        // Слово «поле» у потрібній формі
        static string FieldsWord(int n)
        {
            if (n == 1) return "поле";
            if (n >= 2 && n <= 4) return "поля";
            return "полів";
        }

        // Завдання 2: розпізнає суму з крапкою або комою, від'ємні значення відкидає
        static bool TryParseAmount(string text, out decimal amount)
        {
            amount = 0;
            string normalized = (text ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(normalized,
                    NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out decimal value))
            {
                return false;
            }
            if (value < 0) return false;
            amount = value;
            return true;
        }

        // Завдання 3: перевіряє дату, повертає причину помилки або порожній рядок
        static string GetDateError(string text, int minYear, out DateTime date)
        {
            if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out date))
            {
                if (LooksLikeDate(text)) return $"{text} — такої дати не існує";
                return $"«{text}» — не дата у форматі dd.MM.yyyy";
            }
            if (date > DateTime.Today) return $"дата {date:dd.MM.yyyy} ще не настала";
            if (date.Year < minYear) return $"дата {date:dd.MM.yyyy} раніша за {minYear} рік";
            return "";
        }

        // Завдання 3: перевіряє дату й виводить повідомлення, якщо вона некоректна
        static bool ValidateDate(string text, out DateTime date)
        {
            string error = GetDateError(text, 2020, out date);
            if (error.Length > 0)
            {
                Console.WriteLine($"Помилка: {error}");
                return false;
            }
            return true;
        }

        // Чи має текст вигляд dd.MM.yyyy
        static bool LooksLikeDate(string text)
        {
            return text.Length == 10 && text[2] == '.' && text[5] == '.'
                && IsDigits(text, 0, 2) && IsDigits(text, 3, 2) && IsDigits(text, 6, 4);
        }

        // Чи складається частина рядка лише з цифр
        static bool IsDigits(string s, int start, int count)
        {
            for (int i = start; i < start + count; i++)
            {
                if (s[i] < '0' || s[i] > '9') return false;
            }
            return true;
        }

        // Перевіряє рядок із marks.txt, повертає причину відхилення або порожній рядок
        static string GetMarkError(string line, out string name, out int mark)
        {
            name = "";
            mark = 0;

            if (!SplitFields(line, 4, out string[] parts, out string error)) return error;
            if (parts[0].Length == 0) return "прізвище не вказане";
            if (!int.TryParse(parts[1], out int work) || work < 1 || work > 17)
            {
                return $"«{parts[1]}» — некоректний номер роботи";
            }
            error = GetDateError(parts[2], 2020, out DateTime date);
            if (error.Length > 0) return error;
            if (!int.TryParse(parts[3], out int value)) return $"«{parts[3]}» — не число";
            if (value < 0 || value > 5) return $"оцінка {value} поза межами 0–5";

            name = parts[0];
            mark = value;
            return "";
        }

        // Розбір marks.txt: прийняті записи, помилки та підсумки
        static void ProcessMarks(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int accepted = 0;
            int rejected = 0;
            int sum = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;

                string error = GetMarkError(lines[i], out string name, out int mark);
                if (error.Length == 0)
                {
                    accepted++;
                    sum += mark;
                    Console.WriteLine($" {name,-22} {mark}");
                }
                else
                {
                    rejected++;
                    Console.WriteLine($"Рядок {i + 1}: {error}");
                }
            }

            Console.WriteLine($"\nПрочитано {accepted + rejected}, прийнято {accepted}, відкинуто {rejected}.");
            if (accepted > 0)
            {
                Console.WriteLine($"Середній бал: {(double)sum / accepted:F2}");
            }
        }

        // Завдання 4: таблиця битих рядків (номер, текст, причина)
        static void ReportErrors(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int[] numbers = new int[lines.Length];
            string[] texts = new string[lines.Length];
            string[] reasons = new string[lines.Length];
            int bad = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;

                string error = GetMarkError(lines[i], out string name, out int mark);
                if (error.Length > 0)
                {
                    numbers[bad] = i + 1;
                    texts[bad] = lines[i];
                    reasons[bad] = error;
                    bad++;
                }
            }

            if (bad == 0)
            {
                Console.WriteLine("Битих рядків немає.");
                return;
            }

            Console.WriteLine($"{"Рядок",6}  {"Текст",-40}  Причина");
            Console.WriteLine(new string('-', 90));
            for (int k = 0; k < bad; k++)
            {
                Console.WriteLine($"{numbers[k],6}  {Shorten(texts[k], 40),-40}  {reasons[k]}");
            }
            Console.WriteLine($"\nБитих рядків: {bad}");
        }

        // Скорочує текст до max символів
        static string Shorten(string text, int max)
        {
            if (text.Length <= max) return text;
            return text.Substring(0, max - 3) + "...";
        }

        // Перевіряє рядок із meters.txt, повертає причину відхилення або порожній рядок
        static string GetMeterError(string line, out string account, out string address,
                                    out DateTime date, out int previous, out int current)
        {
            account = "";
            address = "";
            date = DateTime.MinValue;
            previous = 0;
            current = 0;

            if (!SplitFields(line, 5, out string[] parts, out string error)) return error;
            if (parts[0].Length != 8 || !IsDigits(parts[0], 0, 8))
            {
                return "особовий рахунок має складатися з 8 цифр";
            }
            if (parts[1].Length == 0) return "адреса не вказана";

            error = GetDateError(parts[2], 1, out DateTime parsedDate);
            if (error.Length > 0) return error;

            if (!int.TryParse(parts[3], out int prev)) return $"«{parts[3]}» — не ціле невід'ємне число";
            if (!int.TryParse(parts[4], out int curr)) return $"«{parts[4]}» — не ціле невід'ємне число";
            if (prev < 0) return $"показник {prev} не може бути від'ємним";
            if (curr < 0) return $"показник {curr} не може бути від'ємним";
            if (curr < prev) return $"поточний показник ({curr}) менший за попередній ({prev})";

            account = parts[0];
            address = parts[1];
            date = parsedDate;
            previous = prev;
            current = curr;
            return "";
        }

        // Завдання 5: прийом показників лічильників
        static void ProcessMeters(string path, string errorsPath)
        {
            const int capacity = 100;
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            string[] accounts = new string[capacity];
            string[] addresses = new string[capacity];
            DateTime[] dates = new DateTime[capacity];
            int[] previous = new int[capacity];
            int[] current = new int[capacity];
            int accepted = 0;

            string[] errorLines = new string[lines.Length];
            int rejected = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;

                string error = GetMeterError(lines[i], out string account, out string address,
                                             out DateTime date, out int prev, out int curr);
                if (error.Length == 0 && accepted == capacity)
                {
                    error = "масив заповнено (100 записів)";
                }

                if (error.Length > 0)
                {
                    errorLines[rejected] = $"Рядок {i + 1}: {lines[i]} — {error}";
                    rejected++;
                    Console.WriteLine($"Рядок {i + 1}: {error}");
                    continue;
                }

                accounts[accepted] = account;
                addresses[accepted] = address;
                dates[accepted] = date;
                previous[accepted] = prev;
                current[accepted] = curr;
                accepted++;
            }

            SaveErrors(errorsPath, errorLines, rejected);

            Console.WriteLine($"\nПрочитано {accepted + rejected}, прийнято {accepted}, відхилено {rejected}.");
            if (accepted == 0)
            {
                Console.WriteLine("Прийнятих записів немає, підсумків немає.");
                return;
            }

            int total = 0;
            int maxUse = -1;
            int maxIndex = 0;
            for (int i = 0; i < accepted; i++)
            {
                int use = current[i] - previous[i];
                total += use;
                if (use > maxUse)
                {
                    maxUse = use;
                    maxIndex = i;
                }
            }

            Console.WriteLine($"Загальна витрата: {total}");
            Console.WriteLine($"Найбільша витрата: {maxUse} ({addresses[maxIndex]}, особовий рахунок {accounts[maxIndex]})");
            Console.WriteLine("Помилки записано у файл meters_errors.txt");
        }

        // Записує биті рядки у файл помилок
        static void SaveErrors(string path, string[] errorLines, int count)
        {
            string[] toWrite = new string[count];
            for (int i = 0; i < count; i++)
            {
                toWrite[i] = errorLines[i];
            }
            File.WriteAllLines(path, toWrite, Encoding.UTF8);
        }

        // Перевірка розбиття рядка на поля
        static void DemoSplit()
        {
            Console.Write("Рядок: ");
            string line = Console.ReadLine() ?? "";
            Console.Write("Очікувана кількість полів: ");
            if (!int.TryParse(Console.ReadLine(), out int expected) || expected < 1)
            {
                Console.WriteLine("Помилка: потрібне натуральне число.");
                return;
            }
            if (TrySplitFields(line, expected, out string[] fields))
            {
                for (int i = 0; i < fields.Length; i++)
                {
                    Console.WriteLine($"Поле {i + 1}: «{fields[i]}»");
                }
            }
        }

        // Перевірка суми
        static void DemoAmount()
        {
            Console.Write("Сума: ");
            string text = Console.ReadLine() ?? "";
            if (TryParseAmount(text, out decimal amount))
            {
                Console.WriteLine($"Суму прийнято: {amount:F2}");
            }
            else
            {
                Console.WriteLine("Суму відхилено: потрібне невід'ємне число.");
            }
        }

        // Перевірка дати
        static void DemoDate()
        {
            Console.Write("Дата (dd.MM.yyyy): ");
            string text = (Console.ReadLine() ?? "").Trim();
            if (ValidateDate(text, out DateTime date))
            {
                Console.WriteLine($"Дату прийнято: {date:dd.MM.yyyy}");
            }
        }
    }
}