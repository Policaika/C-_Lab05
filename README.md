```C#
using System.Runtime.Serialization;

namespace BMSTU
{
    class MyMatrix
    {
        int m;
        int n;
        double[,] matrix;
        int min;
        int max;

        public MyMatrix(int a, int b, int min, int max)
        {
            m = a;
            n = b;

            this.min = min;
            this.max = max;

            matrix = new double[m, n];
            Make();
            Fill();
        }
        void Make()
        {
            matrix = new double[m,n];
        }
        void Fill()
        {
            Random random;
            for(int i = 0; i<m; ++i)
            {
                for(int j = 0; j<n; ++j)
                {
                    matrix[i,j] = random.Next(1,1000);
                }
            }
        }
        void ChangeSize(Func<MyMatrix> other_obj)
        {
            Console.WriteLine("Введите количество строк");
            n = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Введите количество столбцов");
            m = int.Parse(Console.ReadLine()!); 
            Random random;
            Make();
            int temp_n = 0;
            int temp_m = 0;
            if(this.n > other_obj.n && this.m > m)
            {
                for(int i = 0; i<m; ++i)
                {
                    if(i <= temp_m)
                    {
                        for(int j = 0; j<n; ++j)
                        {
                            if(j > temp_n)
                            {
                                this.matrix[i,j] = random.Next(1,1000);
                            }
                            else if(j <= temp_n)
                            {
                                this.matrix[i,j] = other_obj.matrix[i,j];
                                ++temp_n;
                            }
                        }
                        ++temp_m;
                    }
                    else if(i > temp_m)
                    {
                        for(int j = 0; j<m; ++j)
                        {
                            this.matrix[i,j] = random.Next(1,1000);
                        }
                    }
                }
            }
            else if(this.n < other_obj.n && this.m < other_obj.m)
            {
                this.n = other_obj.n;
                this.m = other_obj.m;
                for(int i = 0; i<m; ++i)
                {
                    for(int j = 0; j<n; ++j)
                    {
                        this.matrix[i,j] = other_obj.matrix[i,j];
                    }
                }
            }
        }
        
        public void ShowPartialy(int startRow, int endRow, int startCol, int endCol)
        {
            if (startRow < 0 || endRow >= m ||
                startCol < 0 || endCol >= n ||
                startRow > endRow || startCol > endCol)
            {
                throw new ArgumentException("Некорректные границы");
            }

            for (int i = startRow; i <= endRow; ++i)
            {
                for (int j = startCol; j <= endCol; ++j)
                {
                    Console.Write($"{matrix[i, j],8}");
                }

                Console.WriteLine();
            }
        }

        void Show()
        {
            for(int i = 0; i<m; ++i)
            {
                for(int j = 0; j<n; ++j)
                {
                    Console.Write($"{matrix[i,j]}" + "\t");
                }
                Console.WriteLine();
            }
        }

        int this[int index1, int index2]
        {
            get => matrix[index1,index2];
            set => matrix[index1,index2] = value; // то есть индексатор будет как функция от 3ех параметров:
                                                // index1, index2, value
        }
    }
}

namespace BMSTU;

class MyList<T> : IEnumerable<T>
{
    T[] data;
    int count { get; private set; }
    int Length { get; private set; }
    MyList(int a)
    {
        Length = a;
        data = new T[a];
        count = 0;
    }

    void Add(T toadd)
    {
        if(Length == count) 
        {
            T[] temp_data = new T[Length * 2];
            for(int i = 0; i<Length; ++i)
            {
                temp_data[i] = data[i];
            }
            Length *= 2;
            data = temp_data;
        }

        data[count] = toadd;
        ++count;
    }

    T this[int index]
    {
        get => data[index];
        set => data[index] = value;
    }

    IEnumerable<T> GetEnumerator()
    {
        for(int i = 0; i<Length; ++i)
        {
            yield return data[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

using System.IO.Compression;

namespace BMSTU;

class MyDictionary<Tkey,TValue>
{
    KeyValuePair<TKey, TValue>[] pairs = new KeyValuePair<TKey, TValue>[4];
    int count { get; private set; }
    void Find(TKey key)
    {
        for (int i = 0; i < count; i++)
        {
            if (EqualityComparer<TKey>.Default.Equals(pairs[i].Key, key))
            {
                return i;
            }
        }
    }

    public void Add(TKey key, TValue value)
    {
        if (count == pairs.Length)
        {
            KeyValuePair<TKey, TValue>[] newPairs =
                new KeyValuePair<TKey, TValue>[pairs.Length * 2];

            for (int i = 0; i < count; i++)
                newPairs[i] = pairs[i];

            pairs = newPairs;
        }

        pairs[count] = new KeyValuePair<TKey, TValue>(key, value);

        count++;
    }

    TValue this[Tkey index]
    {
        get
        {
            int i = Find(key);
            return i < 0 ? throw new KeyNotFoundException() : pairs[i].Value;
        }
        set
        {
            int i = Find(key);
            if (i < 0) Add(key, value);
            else pairs[i] = new(key, value);
        }
    }

    public KeyValuePair<TKey, TValue> GetAt(int index) => index >= 0 && index < count
        ? pairs[index] : throw new ArgumentOutOfRangeException(nameof(index));

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        for (int i = 0; i < count; i++) 
        {
            yield return pairs[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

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
}```
