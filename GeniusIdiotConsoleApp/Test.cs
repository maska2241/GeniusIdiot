// Нужно добавить удаление вопросов +
// Добавить проверку на существование вопросов
// Поменять ввод для введения вопросов
//using System;
//using System.Numerics;
//using System.Collections.Generic;

//class Program
//{
//    public static void Main()
//    {
//        int n = Convert.ToInt32(Console.ReadLine());
//        List<string> bookShell = new List<string>();
//        for (int i = 0; i < n; i++)
//        {
//            bookShell.Add(Console.ReadLine());
//        }

//        int m = Convert.ToInt32(Console.ReadLine());

//        for (int i = 0; i < m; i++)
//        {
//            bookShell.Remove(Console.ReadLine());
//        }

//        bookShell.Remove(Console.ReadLine());

//        string resBook = Console.ReadLine();
//        Console.WriteLine(bookShell.IndexOf(resBook) + 1);
//    }
//}