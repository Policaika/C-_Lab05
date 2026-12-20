using System;

namespace BMSTU;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("1. MyMatrix");
            Console.WriteLine("2. MyList");
            Console.WriteLine("3. MyDictionary");
            Console.WriteLine("0. Выход");

            Console.Write("\nВыберите задание: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Task1();
                        break;

                    case "2":
                        Task2();
                        break;

                    case "3":
                        Task3();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Некорректный выбор");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    static void Task1()
    {
        Console.WriteLine("\nЗадание №1. MyMatrix");

        Console.Write("Количество строк: ");
        int m = int.Parse(Console.ReadLine()!);

        Console.Write("Количество столбцов: ");
        int n = int.Parse(Console.ReadLine()!);

        Console.Write("Минимальное значение: ");
        int min = int.Parse(Console.ReadLine()!);

        Console.Write("Максимальное значение: ");
        int max = int.Parse(Console.ReadLine()!);

        MyMatrix matrix = new MyMatrix(m, n, min, max);

        Console.WriteLine("\nИсходная матрица:");
        matrix.Show();

        // Проверка Fill

        matrix.Fill();

        Console.WriteLine("\nПовторное заполнение:");
        matrix.Show();

        // Проверка ChangeSize

        Console.Write("\nНовое количество строк: ");
        int new_m = int.Parse(Console.ReadLine()!);

        Console.Write("Новое количество столбцов: ");
        int new_n = int.Parse(Console.ReadLine()!);

        matrix.ChangeSize(new_m, new_n);

        Console.WriteLine("\nМатрица после изменения размера:");
        matrix.Show();

        // Проверка ShowPartialy

        Console.WriteLine("\nЧастичный вывод матрицы:");

        Console.Write("Начальная строка: ");
        int startRow = int.Parse(Console.ReadLine()!);

        Console.Write("Конечная строка: ");
        int endRow = int.Parse(Console.ReadLine()!);

        Console.Write("Начальный столбец: ");
        int startCol = int.Parse(Console.ReadLine()!);

        Console.Write("Конечный столбец: ");
        int endCol = int.Parse(Console.ReadLine()!);

        matrix.ShowPartialy(
            startRow, endRow,
            startCol, endCol
        );

        // Проверка индексатора

        Console.WriteLine($"\nmatrix[0, 0] = {matrix[0, 0]}");

        matrix[0, 0] = 100;

        Console.WriteLine("\nПосле изменения matrix[0, 0]:");
        matrix.Show();
    }

    static void Task2()
    {
        Console.WriteLine("\nЗадание №2. MyList");

        // Проверка инициализатора коллекции

        MyList<int> list = new MyList<int>(4)
        {
            10, 20, 30, 40
        };

        Console.WriteLine("\nИсходный список:");

        foreach (int item in list)
        {
            Console.Write($"{item} ");
        }

        Console.WriteLine($"\nCount = {list.Count}");
        Console.WriteLine($"Capacity = {list.Length}");

        // Проверка Add и расширения массива

        list.Add(50);
        list.Add(60);

        Console.WriteLine("\nПосле добавления элементов:");

        foreach (int item in list)
        {
            Console.Write($"{item} ");
        }

        Console.WriteLine($"\nCount = {list.Count}");
        Console.WriteLine($"Capacity = {list.Length}");

        // Проверка индексатора

        Console.WriteLine($"\nlist[2] = {list[2]}");

        list[2] = 999;

        Console.WriteLine("\nПосле изменения list[2]:");

        foreach (int item in list)
        {
            Console.Write($"{item} ");
        }

        Console.WriteLine();
    }

    static void Task3()
    {
        Console.WriteLine("\nЗадание №3. MyDictionary");

        MyDictionary<string, int> dictionary = new();

        dictionary.Add("BMW", 250);
        dictionary.Add("Audi", 220);
        dictionary.Add("Volvo", 180);
        dictionary.Add("Mercedes", 260);
        dictionary.Add("Porsche", 300);

        // Проверка foreach

        Console.WriteLine("\nИсходный словарь:");

        foreach (var pair in dictionary)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        Console.WriteLine($"\nCount = {dictionary.Count}");

        // Проверка индексатора

        Console.WriteLine($"\ndictionary[\"BMW\"] = " +
                          $"{dictionary["BMW"]}");

        dictionary["BMW"] = 280;

        // Добавление через индексатор

        dictionary["Toyota"] = 200;

        Console.WriteLine("\nПосле изменения словаря:");

        foreach (var pair in dictionary)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        Console.WriteLine($"\nCount = {dictionary.Count}");

        // Получение пары по числовому индексу

        var element = dictionary.GetAt(1);

        Console.WriteLine("\nПара с индексом 1:");
        Console.WriteLine($"{element.Key}: {element.Value}");

        // Проверка повторяющегося ключа

        try
        {
            dictionary.Add("BMW", 500);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\nОшибка: {ex.Message}");
        }
    }
}