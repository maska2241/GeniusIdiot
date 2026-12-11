using System;
using System.Collections.Generic;
using System.IO;

public class MainClass
{
    public static void Main()
    {
        // Console.WriteLine(AppContext.BaseDirectory);
        // Console.WriteLine(Directory.GetCurrentDirectory());
        Console.WriteLine("Добро пожаловать на викторину!");
        Console.WriteLine("Введите свое имя: ");
        string name = Console.ReadLine();
        string dataDirectory = Path.Combine(
            Directory.GetCurrentDirectory(),
            "data"
        );

        Directory.CreateDirectory(dataDirectory);

        string pathTest = Path.Combine(dataDirectory, "test.txt");
        string pathResults = Path.Combine(dataDirectory, "result.txt");
        while (true)
        {
            if (!File.Exists(pathTest))
            {
                Console.WriteLine("Вопросов ещё нет, добавьте свои.");
                AddQuestion(pathTest);

                Console.WriteLine("Хотите пройти тест? (Да / Нет)");
                if (Console.ReadLine().ToLower() != "да")
                {
                    continue;
                }
            }

            List<string> data = File.ReadAllLines(pathTest).ToList<string>();
            int countStep = data.Count() / 2;
            if (data.Count == 0)
            {
                Console.WriteLine("Вопросов ещё нет, добавьте свои.");
                AddQuestion(pathTest);

                Console.WriteLine("Хотите пройти тест? (Да / Нет)");
                if (Console.ReadLine().ToLower() != "да")
                {
                    continue;
                }
            }
            countStep = data.Count() / 2;

            int countCorrectAnswer = AskQuestion(countStep, data);
            string result = GettingResults(countCorrectAnswer, countStep, name);
            Console.WriteLine(result);
            File.AppendAllText(pathResults, result + "\n");

            ChangeTheTest(pathTest);

            Console.WriteLine("Хотите посмотреть результаты других игроков?");
            if (Console.ReadLine().ToLower() == "да")
            {
                ShowResults(pathResults);
            }

            Console.WriteLine("Хотите сыграть ещё раз? (Да / Нет)");
            if (Console.ReadLine().ToLower() != "да")
            {
                break;
            }

        }


    }

    static void ChangeTheTest(string path)
    {
        Console.WriteLine("Хотите изменить тест? (Да / Нет)");
        if (Console.ReadLine().ToLower() == "да")
        {
            Console.Write("Что вы хотите сделать? (Добавить / Удалить) вопрос: ");
            string action = Console.ReadLine();
            if (action == "Добавить")
            {
                AddQuestion(path);
            }
            else if (action == "Удалить")
            {
                RemoveQuestions(path);
            }
            
        }
    }

    static void ShowResults(string path)
    {
        Console.WriteLine($"| {"Имя",-30} | {"Результат",-15} |");
        Console.WriteLine("-----------------------------------------------------------");
        string[] results = File.ReadAllLines(path);
        foreach (string res in results)
        {
            string[] str = res.Split(" ");
            Console.WriteLine($"| {str[0],-30} | {str[1],-15} |");
        }
        Console.WriteLine("-----------------------------------------------------------");
    }

    static void AddQuestion(string path)
    {
        Console.Write("Введите количество добавляемых вопросов: ");
        int countQuestions = int.Parse(Console.ReadLine());

        List<string> question = new List<string>();
        List<string> answers = new List<string>();
        File.AppendAllText(path, "");
        List<string> data = File.ReadAllLines(path).ToList<string>();
        int count = data.Count();


        for (int i = 0; i < count / 2; i++) // записываем с файла старые вопросы
        {
            question.Add(data[i]);
            answers.Add(data[i + count / 2]);
        }

        Console.WriteLine("Добавьте вопросы и правильные ответы на них: ");
        Console.WriteLine("1 вопрос - 1 ответ, НА РАЗНЫХ СТРОКАХ, ОТВЕТЫ ТОЛЬКО ЧИСЛА!!!");

        for (int i = 0; i < countQuestions; i++) // Добавляем новые вопросы
        {
            question.Add(Console.ReadLine());
            string s = Console.ReadLine();
            while (!int.TryParse(s, out count))
            {
                Console.WriteLine("ОТВЕТЫ ТОЛЬКО ЧИСЛА!!!");
                s = Console.ReadLine();
            }

            answers.Add(s);
        }

        File.WriteAllLines(path, question);
        File.AppendAllLines(path, answers);
    }

    static void RemoveQuestions(string path)
    {
        List<string> questions = new List<string>();
        List<string> answers = new List<string>();
        File.AppendAllText(path, "");
        List<string> data = File.ReadAllLines(path).ToList<string>();
        int count = data.Count() / 2;

        Console.WriteLine("Всего вопросов - " + count);
        Console.Write("Введите количество удаляемых вопросов: ");
        int countQuestions = int.Parse(Console.ReadLine());
        bool f = true; // проверка на корректное количество удаляемых вопросов
        while (f)
        {
            if (countQuestions > count)
            {
                Console.WriteLine("Столько вопросов нет!!!");
                Console.Write("Введите правильное количество удаляемых вопросов: ");
                countQuestions = int.Parse(Console.ReadLine());
            }
            else
            {
                f = false;
            }
        }

        Console.WriteLine("Добавьте вопросы и правильные ответы на них (1 вопрос - 1 ответ, без тире): ");
        for (int i = 0; i < count; i++) // записываем с файла старые вопросы
        {
            questions.Add(data[i]);
            answers.Add(data[i + count]);
        }

        
        int cnt = count;
        for (int i = 0; i < countQuestions; i++) // Удаляем новые вопросы
        {
            for (int j = 0; j < cnt; j++)
            {
                Console.WriteLine($"{j + 1}. {questions[j]} - {answers[j]}");
            }
            Console.Write("Выберите номер удаляемого вопроса: ");

            string input = Console.ReadLine();

            while (!int.TryParse(input, out int n) ||
                   n < 1 ||
                   n > questions.Count)
            {
                Console.Write("Введите правильный номер: ");
                input = Console.ReadLine();
            }

            int index = int.Parse(input);
            cnt--;
            questions.RemoveAt(index - 1);
            answers.RemoveAt(index - 1);
        }

        File.WriteAllLines(path, questions);
        File.AppendAllLines(path, answers);

    }

    static int AskQuestion(int countStep, List<string> data)
    {
        List<string> question = data.GetRange(0, countStep);
        List<string> answers = data.GetRange(countStep, countStep);

        int countCorrectAnswer = 0;
        Random rand = new Random();

        while (countStep > 0)
        {
            int i = rand.Next(question.Count());

            Console.WriteLine(question[i]);
            string answer = Console.ReadLine();

            int number;
            while (!int.TryParse(answer, out _))
            {
                Console.WriteLine("Пожалуйста, введите число");
                answer = Console.ReadLine();
            }

            if (answer == answers[i])
            {
                countCorrectAnswer++;
            }
            countStep--;

            question.RemoveAt(i);
            answers.RemoveAt(i);
        }
        return countCorrectAnswer;
    }

    static string GettingResults(int countCorrectAnswer, int countQuestion, string name)
    {
        double percent = countCorrectAnswer / Convert.ToDouble(countQuestion) * 100;
        int res = Convert.ToInt32(percent / 20);

        switch (res)
        {
            case 5: return (name + " - вы гений");
            case 4: return (name + " - вы талант");
            case 3: return (name + " - вы нормальный");
            case 2: return (name + " - вы дурак");
            case 1: return (name + " - вы кретин");
            case 0: return (name + " - вы идиот");
            default: return "";
        }
    }

}