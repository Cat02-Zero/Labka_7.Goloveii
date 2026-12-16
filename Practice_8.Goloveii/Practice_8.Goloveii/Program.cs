using System;
using System.Linq;

namespace Practice_8.Goloveii
{
    internal class Program
    {
        static int comparisons;
        static int swaps;
        static int shifts;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; 
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // ---------- Завдання 1 ----------
            Console.WriteLine("=== Завдання 1: пошук артикулу ===");
            string[] articles = { "KB-4471", "MS-0912", "HD-2203", "KB-0058", "CB-1180", "MS-3307", "SSD-512" };
            Console.WriteLine("Індекс: " + FindArticle(articles, "KB-4471"));
            Console.WriteLine("Індекс: " + FindArticle(articles, "SSD-512"));
            Console.WriteLine("Індекс: " + FindArticle(articles, "XX-0000"));
            Console.WriteLine();

            // ---------- Завдання 2 ----------
            Console.WriteLine("=== Завдання 2: бульбашка з прапорцем ===");
            double[] a = { 349.90, 87.50, 1249.00, 15.75, 612.30, 199.99 };
            double[] b = { 15.75, 87.50, 199.99, 349.90, 612.30, 1249.00 };
            double[] c = { 1249.00, 612.30, 349.90, 199.99, 87.50, 15.75 };
            Console.WriteLine("Набір a:");
            BubbleSortPrices(a);
            Console.WriteLine("Набір b:");
            BubbleSortPrices(b);
            Console.WriteLine("Набір c:");
            BubbleSortPrices(c);
            Console.WriteLine();

            // ---------- Завдання 3 ----------
            Console.WriteLine("=== Завдання 3: вставки ===");
            InsertionSortWeights(new int[] { 1840, 320, 2575, 960, 4100, 455, 1230 });
            Console.WriteLine();

            // ---------- Завдання 4 ----------
            Console.WriteLine("=== Завдання 4: за спаданням ===");
            SortDescending(new int[] { 72, 91, 64, 88, 55, 91, 78 });
            Console.WriteLine();

            // ---------- Завдання 5 ----------
            Console.WriteLine("=== Завдання 5: реєстр пасажирів ===");
            int[] tickets = { 4192, 1087, 3350, 2016, 1204, 4871, 2290 };
            string[] names = { "Коваль", "Марчук", "Бойко", "Гуменюк", "Шевчук", "Ткач", "Лозан" };
            Console.WriteLine("До сортування:");
            PrintRegistry(tickets, names);
            SortRegistry(tickets, names);
            Console.WriteLine("Після сортування:");
            PrintRegistry(tickets, names);
            FindPassenger(tickets, names, 2016);
            FindPassenger(tickets, names, 9999);

            Console.WriteLine("Один пасажир:");
            int[] t1 = { 5000 };
            string[] n1 = { "Іваненко" };
            SortRegistry(t1, n1);
            PrintRegistry(t1, n1);

            Console.WriteLine("Однакові номери квитків:");
            int[] t2 = { 3000, 1500, 3000, 2000 };
            string[] n2 = { "Іваненко", "Петренко", "Сидоренко", "Мельник" };
            SortRegistry(t2, n2);
            PrintRegistry(t2, n2);
            Console.WriteLine();

            // ---------- Самостійна робота ----------
            Console.WriteLine("=== Самостійна 1: бульбашка без прапорця ===");
            foreach (int n in new int[] { 6, 10 })
            {
                int[] arr = new int[n];
                for (int i = 0; i < n; i++) arr[i] = n - i;
                Console.WriteLine($"n = {n}: за формулою {n * (n - 1) / 2}, лічильник {BubbleNoFlagComparisons(arr)}");
            }
            Console.WriteLine($"n = 100: за формулою {100 * 99 / 2}");
            Console.WriteLine();

            Console.WriteLine("=== Самостійна 2: FindAll ===");
            FindAll(new int[] { 14, 3, 27, 9, 21, 3, 18, 6 }, 3);
            Console.WriteLine();

            Console.WriteLine("=== Самостійна 3: медіана ===");
            int[] salaries = { 14200, 15800, 13900, 16500, 87000 };
            Console.WriteLine($"Медіана: {Median(salaries)}, середнє: {salaries.Average()}");
        }

        // ---------- Завдання 1 ----------
        static int FindArticle(string[] articles, string key)
        {
            comparisons = 0;
            for (int i = 0; i < articles.Length; i++)
            {
                comparisons++;
                if (articles[i] == key)
                {
                    Console.WriteLine($"Порівнянь: {comparisons}");
                    return i;
                }
            }
            Console.WriteLine($"Порівнянь: {comparisons}");
            return -1;
        }

        // ---------- Завдання 2 ----------
        static void BubbleSortPrices(double[] prices)
        {
            comparisons = 0;
            swaps = 0;
            int passes = 0;
            for (int pass = 1; pass < prices.Length; pass++)
            {
                passes++;
                bool swapped = false;
                for (int j = 0; j < prices.Length - pass; j++)
                {
                    comparisons++;
                    if (prices[j] > prices[j + 1])
                    {
                        double temp = prices[j];
                        prices[j] = prices[j + 1];
                        prices[j + 1] = temp;
                        swaps++;
                        swapped = true;
                    }
                }
                Console.WriteLine($"Прохід {pass}: " + string.Join(" ", prices));
                if (!swapped) break;
            }
            Console.WriteLine($"Проходів: {passes}, порівнянь: {comparisons}, обмінів: {swaps}");
        }

        // ---------- Завдання 3 ----------
        static void InsertionSortWeights(int[] weights)
        {
            comparisons = 0;
            shifts = 0;
            for (int i = 1; i < weights.Length; i++)
            {
                int key = weights[i];
                int j = i - 1;
                while (j >= 0)
                {
                    comparisons++;
                    if (weights[j] <= key) break;
                    weights[j + 1] = weights[j];
                    shifts++;
                    j--;
                }
                weights[j + 1] = key;
                Console.WriteLine($"Крок {i}: " + string.Join(" ", weights));
            }
            Console.WriteLine($"Порівнянь: {comparisons}, зсувів: {shifts}");
        }

        // ---------- Завдання 4 ----------
        static void SortDescending(int[] scores)
        {
            comparisons = 0;
            swaps = 0;
            for (int pass = 1; pass < scores.Length; pass++)
            {
                bool swapped = false;
                for (int j = 0; j < scores.Length - pass; j++)
                {
                    comparisons++;
                    if (scores[j] < scores[j + 1])   // було >
                    {
                        int temp = scores[j];
                        scores[j] = scores[j + 1];
                        scores[j + 1] = temp;
                        swaps++;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
            Console.WriteLine("Рейтинг: " + string.Join(" ", scores));
            Console.WriteLine($"Порівнянь: {comparisons}, обмінів: {swaps}");
            Console.WriteLine(scores[0] == scores.Max() && scores[scores.Length - 1] == scores.Min()
                ? "Перевірка: перший — максимум, останній — мінімум."
                : "Помилка перевірки!");
        }

        // ---------- Завдання 5 ----------
        static void PrintRegistry(int[] tickets, string[] names)
        {
            Console.WriteLine($"{"Квиток",-8}{"Прізвище"}");
            for (int i = 0; i < tickets.Length; i++)
                Console.WriteLine($"{tickets[i],-8}{names[i]}");
        }

        static void SortRegistry(int[] tickets, string[] names)
        {
            comparisons = 0;
            shifts = 0;
            for (int i = 1; i < tickets.Length; i++)
            {
                int keyTicket = tickets[i];
                string keyName = names[i];
                int j = i - 1;
                while (j >= 0)
                {
                    comparisons++;
                    if (tickets[j] <= keyTicket) break;
                    tickets[j + 1] = tickets[j];
                    names[j + 1] = names[j];     // зсуває й прізвище
                    shifts++;
                    j--;
                }
                tickets[j + 1] = keyTicket;
                names[j + 1] = keyName;
            }
        }

        static void FindPassenger(int[] tickets, string[] names, int ticket)
        {
            comparisons = 0;
            for (int i = 0; i < tickets.Length; i++)
            {
                comparisons++;
                if (tickets[i] == ticket)
                {
                    Console.WriteLine($"Квиток {ticket}: {names[i]}");
                    return;
                }
            }
            Console.WriteLine($"Квиток {ticket}: квиток не зареєстровано");
        }

        // ---------- Самостійна робота ----------
        static int BubbleNoFlagComparisons(int[] a)
        {
            int count = 0;
            for (int pass = 1; pass < a.Length; pass++)
            {
                for (int j = 0; j < a.Length - pass; j++)
                {
                    count++;
                    if (a[j] > a[j + 1])
                    {
                        int temp = a[j];
                        a[j] = a[j + 1];
                        a[j + 1] = temp;
                    }
                }
            }
            return count;
        }

        static void FindAll(int[] a, int key)
        {
            comparisons = 0;
            int found = 0;
            string indexes = "";
            for (int i = 0; i < a.Length; i++)
            {
                comparisons++;
                if (a[i] == key)
                {
                    found++;
                    indexes += i + " ";
                }
            }
            if (found == 0) Console.WriteLine($"Значення {key} не трапляється.");
            else Console.WriteLine($"Значення {key}: індекси {indexes.Trim()}, разом {found}");
        }

        static double Median(int[] a)
        {
            int[] copy = (int[])a.Clone();
            for (int i = 1; i < copy.Length; i++)
            {
                int key = copy[i];
                int j = i - 1;
                while (j >= 0 && copy[j] > key)
                {
                    copy[j + 1] = copy[j];
                    j--;
                }
                copy[j + 1] = key;
            }
            int n = copy.Length;
            if (n % 2 == 1) return copy[n / 2];
            return (copy[n / 2 - 1] + copy[n / 2]) / 2.0;
        }
    }
}