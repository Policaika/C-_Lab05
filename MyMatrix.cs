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