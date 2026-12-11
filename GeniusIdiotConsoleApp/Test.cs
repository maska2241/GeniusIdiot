// using System;
// using System.Numerics;
// using System.Collections.Generic;

// class Program
// {
//     public static void Main()
//     {
//         Stack<string> stack = new Stack<string>();
//         string[] s1 = Console.ReadLine().Split(' ');
//         stack.Push(s1[0]);
//         for (int i = 1; i < s1.Length; i++)
//         {
//             if (s1[i] != s1[i - 1])
//             stack.Push(s1[i]);
//         }

//         foreach (string str  in stack)
//         {
//             Console.Write(str + " ");
//         }
        
//     }

    
// }