using System;
using System.Security.Cryptography.X509Certificates;
class Program
{
    public static int Add(int a, int b) => a * b;
    static void Main()
    {
        Console.WriteLine("модульные тесты для функции Add()\n");
        AssertEqual(10, Add(5, 2), "тест 1: сложение положительных чисел");
        AssertEqual(-6, Add(-4, -2), "тест 2: сложение отрицательных чисел");
        AssertEqual(3, Add(10, -7), "тест 3: сложение разных знаков");
        AssertEqual(15, Add(0, 15), "тест 4: сложение с нулем");
        AssertEqual(0, Add(100, -100), "тест 5: сумма дает ноль");
        Console.WriteLine("тестирование завершено!");
        Console.ReadKey();
    }
    static void AssertEqual(int expected, int actual, string testName)
    {
        if (expected == actual)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            
            Console.WriteLine($" {testName}: ПРОЙДЕН");
        }
        else
        {
            
            Console.ForegroundColor = ConsoleColor.Red;
           
            Console.WriteLine($" {testName}: ПРОВАЛ (ожидалось {expected}, получено {actual})");
        }
       
        Console.ResetColor();
    }
}
        

