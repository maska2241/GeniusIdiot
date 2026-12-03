using System;
using System.Collections.Generic;
using System.IO;

public class MainClass
{
    public static void Main()
    {
        Console.WriteLine("Введите свое имя: ");
        string name = Console.ReadLine();
        string pathTest = "../../../data/test.txt"; // путь к файлу с вопросами
        string pathResults = "../../../data/result.txt"; // путь к файлу с предыдущими результатами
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

            int countCorrectAnswer = AskQuestion(countStep, data);
            string result = GettingResults(countCorrectAnswer, countStep, name);
            Console.WriteLine(result);
            File.AppendAllText(pathResults, result + "\n");



            Console.WriteLine("Хотите изменить тест? (Да / Нет)");
            if (Console.ReadLine().ToLower() == "да")
            {
                Console.Write("Что вы хотите сделать? (Добавить / Удалить) вопрос: ");
                if (Console.ReadLine() == "Добавить")
                {
                    AddQuestion(pathTest);
                }
                else if (Console.ReadLine() == "Удалить")
                {
                    RemoveQuestions(pathTest);
                }
            }

            Console.WriteLine("Хотите сыграть ещё раз? (Да / Нет)");
            if (Console.ReadLine().ToLower() != "да")
            {
                break;
            }

        }


    }

    //static void ChangeTheTest()

    static void AddQuestion(string path)
    {
        Console.Write("Введите количество добавляемых вопросов: ");
        int countQuestions = int.Parse(Console.ReadLine());

        List<string> question = new List<string>();
        List<string> answers = new List<string>();
        File.AppendAllText(path, "");
        List<string> data = File.ReadAllLines(path).ToList<string>();
        int count = data.Count();

        Console.WriteLine("Добавьте вопросы и правильные ответы на них (1 вопрос - 1 ответ, без тире): ");
        for (int i = 0; i < count / 2; i++) // записываем с файла старые вопросы
        {
            question.Add(data[i]);
            answers.Add(data[i + count / 2]);
        }

        for (int i = 0; i < countQuestions; i++) // Добавляем новые вопросы
        {
            string[] q = Console.ReadLine().Split();
            question.Add(q[0]);
            answers.Add(q[1]);
        }

        File.WriteAllLines(path, question);
        File.WriteAllLines(path, answers);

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

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{i + 1}. {questions[i]} - {answers}");
        }

        for (int i = 0; i < countQuestions; i++) // Удаляем новые вопросы
        {
            Console.Write("Выберите номер удаляемого вопроса: ");
            int n = Convert.ToInt32(Console.ReadLine());
            questions.RemoveAt(n - 1);
            answers.RemoveAt(n - 1);
        }

        File.WriteAllLines(path, questions);
        File.WriteAllLines(path, answers);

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
            if (!int.TryParse(answer, out number))
            {
                Console.WriteLine("Пожалуйста, введите число");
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