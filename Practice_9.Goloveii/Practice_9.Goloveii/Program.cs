using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Practice_9.Goloveii
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string folder = AppContext.BaseDirectory;

            // ---------- Завдання 1 ----------
            Console.WriteLine("=== Завдання 1: TrySplitFields ===");
            TestSplit("Коваль;3;28.10.2026;4", 4);
            TestSplit(" Коваль ; 3 ; 28.10.2026 ; 4 ", 4);
            TestSplit("Коваль;3;28.10.2026", 4);
            TestSplit("Коваль;3;28.10.2026;4;1", 4);
            TestSplit("", 4);
            Console.WriteLine();

            // ---------- Завдання 2 ----------
            Console.WriteLine("=== Завдання 2: TryParseAmount ===");
            TestAmount("1250.00");
            TestAmount("1250,00");
            TestAmount("0");
            TestAmount("-5");
            TestAmount("abc");
            TestAmount("12,5,3");
            Console.WriteLine();

            // ---------- Завдання 3 ----------
            Console.WriteLine("=== Завдання 3: ValidateDate ===");
            TestDate("28.10.2026");
            TestDate("30.02.2026");
            TestDate("12.11.2030");
            TestDate("15.06.2019");
            TestDate("2026-10-28");
            TestDate("");
            Console.WriteLine();

            // ---------- Завдання 4 ----------
            Console.WriteLine("=== Завдання 4: журнал marks.txt ===");
            string marks = Path.Combine(folder, "marks.txt");
            ProcessMarks(marks);
            Console.WriteLine();
            Console.WriteLine("--- Таблиця битих рядків ---");
            ReportErrors(marks);
            Console.WriteLine();

            // ---------- Завдання 5 ----------
            Console.WriteLine("=== Завдання 5: прийом показників лічильників ===");
            ProcessMeters(Path.Combine(folder, "meters.txt"), Path.Combine(folder, "meters_errors.txt"));
            Console.WriteLine();
            Console.WriteLine("--- Файл без жодного коректного запису ---");
            ProcessMeters(Path.Combine(folder, "meters_bad.txt"), Path.Combine(folder, "meters_bad_errors.txt"));
        }

        // ---------- Завдання 1 ----------
        static bool SplitFields(string line, int expected, out string[] fields, out string error)
        {
            fields = new string[0];
            error = "";

            string[] parts = line.Split(';');
            if (parts.Length != expected)
            {
                error = $"очікувалося полів: {expected}, отримано: {parts.Length}";
                return false;
            }

            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            fields = parts;
            return true;
        }

        static bool TrySplitFields(string line, int expected, out string[] fields)
        {
            bool ok = SplitFields(line, expected, out fields, out string error);
            if (!ok) Console.WriteLine("  Помилка: " + error);
            return ok;
        }

        static void TestSplit(string line, int expected)
        {
            Console.WriteLine($"Рядок «{line}»:");
            if (TrySplitFields(line, expected, out string[] fields))
                Console.WriteLine("  поля: " + string.Join(" | ", fields));
            else
                Console.WriteLine("  відхилено");
        }

        // ---------- Завдання 2 ----------
        static bool ParseAmount(string text, out decimal amount, out string error)
        {
            error = "";
            string normalized = text.Trim().Replace(',', '.');

            if (!decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out amount))
            {
                error = $"«{text}» — не число";
                return false;
            }

            if (amount < 0)
            {
                error = $"«{text}» — сума не може бути від'ємною";
                return false;
            }

            return true;
        }

        static bool TryParseAmount(string text, out decimal amount)
        {
            bool ok = ParseAmount(text, out amount, out string error);
            if (!ok) Console.WriteLine("  Помилка: " + error);
            return ok;
        }

        static void TestAmount(string text)
        {
            Console.WriteLine($"Сума «{text}»:");
            if (TryParseAmount(text, out decimal amount))
                Console.WriteLine($"  сума: {amount:F2}");
        }

        // ---------- Завдання 3 ----------
        static bool LooksLikeDate(string text)
        {
            if (text.Length != 10) return false;
            for (int i = 0; i < text.Length; i++)
            {
                if (i == 2 || i == 5)
                {
                    if (text[i] != '.') return false;
                }
                else if (text[i] < '0' || text[i] > '9')
                {
                    return false;
                }
            }
            return true;
        }

        static bool CheckDate(string text, out DateTime date, out string error)
        {
            error = "";

            if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out date))
            {
                if (LooksLikeDate(text)) error = $"дати «{text}» не існує";
                else error = $"«{text}» — не дата у форматі dd.MM.yyyy";
                return false;
            }

            if (date > DateTime.Today)
            {
                error = $"дата {date:dd.MM.yyyy} ще не настала";
                return false;
            }

            if (date.Year < 2020)
            {
                error = $"дата {date:dd.MM.yyyy} раніше 2020 року";
                return false;
            }

            return true;
        }

        static bool ValidateDate(string text, out DateTime date)
        {
            bool ok = CheckDate(text, out date, out string error);
            if (!ok) Console.WriteLine("  Помилка: " + error);
            return ok;
        }

        static void TestDate(string text)
        {
            Console.WriteLine($"Дата «{text}»:");
            if (ValidateDate(text, out DateTime date))
                Console.WriteLine($"  дата: {date:dd.MM.yyyy}");
        }

        // ---------- Журнал marks.txt ----------
        static bool ParseMarkRecord(string line, out string name, out int mark, out string error)
        {
            name = "";
            mark = 0;

            if (!SplitFields(line, 4, out string[] parts, out error)) return false;

            if (parts[0].Length == 0)
            {
                error = "прізвище не вказане";
                return false;
            }

            if (!int.TryParse(parts[1], out int work) || work < 1 || work > 17)
            {
                error = $"«{parts[1]}» — некоректний номер роботи";
                return false;
            }

            if (!CheckDate(parts[2], out DateTime date, out error)) return false;

            if (!int.TryParse(parts[3], out int value))
            {
                error = $"«{parts[3]}» — не число";
                return false;
            }

            if (value < 0 || value > 5)
            {
                error = $"оцінка {value} поза межами 0–5";
                return false;
            }

            name = parts[0];
            mark = value;
            return true;
        }

        static void ProcessMarks(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл " + Path.GetFileName(path) + " не знайдено.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int accepted = 0;
            int rejected = 0;
            int sum = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;

                if (ParseMarkRecord(lines[i], out string name, out int mark, out string error))
                {
                    accepted++;
                    sum += mark;
                    Console.WriteLine($"  {name,-22} {mark}");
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

        // ---------- Завдання 4 ----------
        static string Shorten(string text, int max)
        {
            if (text.Length <= max) return text;
            return text.Substring(0, max - 1) + "…";
        }

        static void ReportErrors(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл " + Path.GetFileName(path) + " не знайдено.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int[] rows = new int[lines.Length];
            string[] texts = new string[lines.Length];
            string[] reasons = new string[lines.Length];
            int bad = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;

                if (!ParseMarkRecord(lines[i], out _, out _, out string error))
                {
                    rows[bad] = i + 1;
                    texts[bad] = lines[i].Trim();
                    reasons[bad] = error;
                    bad++;
                }
            }

            if (bad == 0)
            {
                Console.WriteLine("Биті рядки відсутні.");
                return;
            }

            Console.WriteLine($"{"Рядок",6}  {"Текст",-40}  Причина");
            for (int k = 0; k < bad; k++)
            {
                Console.WriteLine($"{rows[k],6}  {Shorten(texts[k], 40),-40}  {reasons[k]}");
            }
            Console.WriteLine($"\nБитих рядків: {bad}.");
        }

        // ---------- Завдання 5 ----------
        static bool IsEightDigits(string text)
        {
            if (text.Length != 8) return false;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9') return false;
            }
            return true;
        }

        static bool ParseMeterRecord(string line, out string account, out string address,
            out DateTime date, out int previous, out int current, out string error)
        {
            account = "";
            address = "";
            date = default;
            previous = 0;
            current = 0;

            if (!SplitFields(line, 5, out string[] f, out error)) return false;

            if (!IsEightDigits(f[0]))
            {
                error = $"рахунок «{f[0]}» має складатися з восьми цифр";
                return false;
            }

            if (f[1].Length == 0)
            {
                error = "адреса не вказана";
                return false;
            }

            if (!CheckDate(f[2], out date, out error)) return false;

            if (!int.TryParse(f[3], out previous))
            {
                error = $"попередній показник «{f[3]}» — не число";
                return false;
            }

            if (!int.TryParse(f[4], out current))
            {
                error = $"поточний показник «{f[4]}» — не число";
                return false;
            }

            if (previous < 0 || current < 0)
            {
                error = "показники не можуть бути від'ємними";
                return false;
            }

            if (current < previous)
            {
                error = $"поточний показник {current} менший за попередній {previous}";
                return false;
            }

            account = f[0];
            address = f[1];
            return true;
        }

        static void ProcessMeters(string path, string errorsPath)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл " + Path.GetFileName(path) + " не знайдено.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            string[] accounts = new string[lines.Length];
            string[] addresses = new string[lines.Length];
            DateTime[] dates = new DateTime[lines.Length];
            int[] previous = new int[lines.Length];
            int[] current = new int[lines.Length];
            int accepted = 0;
            int rejected = 0;

            using (StreamWriter writer = new StreamWriter(errorsPath, false, Encoding.UTF8))
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;

                    if (ParseMeterRecord(lines[i], out string account, out string address,
                            out DateTime date, out int prev, out int curr, out string error))
                    {
                        accounts[accepted] = account;
                        addresses[accepted] = address;
                        dates[accepted] = date;
                        previous[accepted] = prev;
                        current[accepted] = curr;
                        accepted++;
                    }
                    else
                    {
                        rejected++;
                        writer.WriteLine($"Рядок {i + 1}: {error} | {lines[i].Trim()}");
                        Console.WriteLine($"Рядок {i + 1}: {error}");
                    }
                }
            }

            Console.WriteLine($"\nПрочитано {accepted + rejected}, прийнято {accepted}, відхилено {rejected}.");
            Console.WriteLine("Биті рядки записано у файл " + Path.GetFileName(errorsPath));

            if (accepted == 0)
            {
                Console.WriteLine("Прийнятих записів немає, загальної витрати й адреси з найбільшою витратою немає.");
                return;
            }

            int total = 0;
            int maxIndex = 0;
            int maxUsed = -1;

            Console.WriteLine("\n  Рахунок   Адреса                       Дата        Витрата");
            for (int i = 0; i < accepted; i++)
            {
                int used = current[i] - previous[i];
                total += used;
                if (used > maxUsed)
                {
                    maxUsed = used;
                    maxIndex = i;
                }
                Console.WriteLine($"  {accounts[i]}  {addresses[i],-27}  {dates[i]:dd.MM.yyyy}  {used,7}");
            }

            Console.WriteLine($"\nЗагальна витрата: {total}");
            Console.WriteLine($"Найбільша витрата: {maxUsed} — {addresses[maxIndex]} (рахунок {accounts[maxIndex]})");
        }
    }
}