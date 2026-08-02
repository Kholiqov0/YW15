// Task2.cs
public class Task2
{
    public static void Run()
    {
        // Весь твой исполняемый код для второй задачи пиши СЮДА
        int count = 0;
        while (true)
        {
            string? input = Console.ReadLine();
            if (input == "end") break;
            count++;
        }
        Console.WriteLine(count);
    }
}