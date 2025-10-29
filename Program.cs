using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DZ_06_2
{
    internal static class CheckedUnchecked
    {
        public static int AddChecked(int a, int b)
        {
            checked
            {
                int result = checked(a + b);
                return result;
            }
        }

        public static int AddWrapped(int a, int b)
        {
            unchecked
            {
                int result = unchecked(a + b);
                return result;
            }
        }
        static void TestAddChecked()
        {
            Console.WriteLine("Тест AddChecked\n");

            int a = 50;
            int b = 60;
            int res = AddChecked(a, b);
            Console.WriteLine($"{a} + {b} = {res}\n");
            try
            {
                int rs = AddChecked(int.MaxValue, 1);
                Console.WriteLine($"{rs}");
                Console.WriteLine("Виклик OverflowException не стався при 'int.MaxValue + 1'");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Виклик OverflowException стався при 'int.MaxValue + 1'");
            }

            try
            {
                AddChecked(int.MinValue, -1);
                Console.WriteLine("Виклик OverflowException не стався при 'int.MinValue - 1'");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Виклик OverflowException стався при 'int.MinValue - 1'");
            }
        }
        static void TestAddWrapped()
        {
            Console.WriteLine("\n\nТест AddWrapped\n");

            int a = 10;
            int b = 90;
            int res = AddWrapped(a, b);
            Console.WriteLine($"{a} + {b} = {res}\n");

            Console.WriteLine($"int.MaxValue = {int.MaxValue}");
            int res1 = AddWrapped(int.MaxValue, 1);
            Console.WriteLine($"int.MaxValue + 1 = {res1} (очікується мінусове значення-2147483648)\n");

            Console.WriteLine($"int.MinValue = {int.MinValue}");
            int res2 = AddWrapped(int.MinValue, -1);
            Console.WriteLine($"int.MinValue - 1 = {res2} (очікується плюсове значення 2147483647)\n");
            
        }
        public static int SumAll(int[] values, bool safe)
        {
            int sum = 0;

            if (safe)
            {
                checked
                {
                    foreach (int v in values)
                        sum += v;
                    return sum;
                }
            }
            else
            {
                unchecked
                {
                    foreach (int v in values)
                        sum += v;
                    return sum;
                }
            }
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Тести:\n");

            TestAddChecked();
            TestAddWrapped();

            Console.WriteLine("-------------------------------------------");

            bool safe = args.Length > 0 && args[0] == "--safe";
            bool fast = args.Length > 0 && args[0] == "--fast";

            if (!safe && !fast)
            {
                Console.WriteLine($"\nЗапуск без параметрів, по стандарту використається параметр --fast");
            }
            if (safe)
            {
                Console.WriteLine($"\nПараметр безпечний (checked) --safe");
            }
            if (fast)
            {
                Console.WriteLine($"\nПараметр швидкий (unchecked) --fast");
            }


            int[] numbers = { 1073741823, 1073741823, 2 };

            try
            {
                int total = SumAll(numbers, safe);
                Console.WriteLine($"Сума елементів = {total}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Викличено OverflowException, сума вийшла за межі типу int.");
            }

        }
    }
}
