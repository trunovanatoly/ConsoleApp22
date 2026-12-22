using System;

namespace PracticalWork
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Учёт расходов за месяц ===");
            int[] expenses = new int[30];
            Random rnd = new Random();
            for (int i = 0; i < expenses.Length; i++)
            {
                expenses[i] = rnd.Next(100, 1501);
            }
            Console.WriteLine();
            for (int i = 0; i < expenses.Length; i++)
            {
                Console.WriteLine($"{i + 1,2}) {expenses[i],4}   ");
                if ((i + 1) % 5 == 0)
                    Console.WriteLine();
            }
            int sum = 0;
            int max = expenses[0];
            int min = expenses[0];
            int maxDay = 1;
            int minDay = 1;
            for (int i = 0; i < expenses.Length; i++)
            {
                sum += expenses[i];

                if (expenses[i] > max)
                {
                    max = expenses[i];
                    maxDay = i + 1;
                }

                if (expenses[i] < min)
                {
                    min = expenses[i];
                    minDay = i + 1;
                }
            }

            double average = (double)sum / expenses.Length;

            int aboveAverage = 0;
            for (int i = 0; i < expenses.Length; i++)
            {
                if (expenses[i] > average)
                    aboveAverage++;
            }

            Console.WriteLine();
            Console.WriteLine($"Общая сумма: {sum} ");
            Console.WriteLine($"Средний расход в день: {average:F2} ");
            Console.WriteLine($"Максимальный расход: {max}  (день {maxDay})");
            Console.WriteLine($"Минимальный расход: {min}  (день {minDay})");
            Console.WriteLine($"Дней с расходом выше среднего: {aboveAverage}");

            Console.WriteLine();
            for (int week = 0; week < 4; week++)
            {
                int start = week * 7;
                int weekSum = 0;

                for (int i = start; i < start + 7; i++)
                {
                    weekSum += expenses[i];
                }

                Console.WriteLine($"Неделя {week + 1} (дни {start + 1}-{start + 7}): {weekSum} ");
            }

            Console.WriteLine($"Остаток (дни 29-30): {expenses[28] + expenses[29]} ");

            int low = 0;
            int middle = 0;
            int high = 0;

            for (int i = 0; i < expenses.Length; i++)
            {
                if (expenses[i] <= 500)
                    low++;
                else if (expenses[i] <= 1000)
                    middle++;
                else
                    high++;
            }

            Console.WriteLine();
            Console.WriteLine("100-500   | " + new string('#', low));
            Console.WriteLine("501-1000  | " + new string('#', middle));
            Console.WriteLine("1001-1500 | " + new string('#', high));

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}