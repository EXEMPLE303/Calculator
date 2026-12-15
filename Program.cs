using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("=== Calculator ===");
            Console.WriteLine("1. Сложение");
            Console.WriteLine("2. Вычитание");
            Console.WriteLine("3. Умножение");
            Console.WriteLine("4. Деление");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            
            string input = Console.ReadLine();
            if (input == "0") break;

            // Здесь пока заглушки или вызов методов, которые вы добавите позже
            Console.WriteLine("Функция ещё не реализована"); 
        }
    }
}