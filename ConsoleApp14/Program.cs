using System;

class Program
{
    static void Main()
    {
        Random random = new Random();

        Console.Write("Введите размер матрицы N: ");
        int n = int.Parse(Console.ReadLine());

        int[,] matrix = new int[n, n];

        // Заполняем матрицу случайными числами от -50 до 50
        Console.WriteLine("\nИсходная матрица:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matrix[i, j] = random.Next(-50, 51);
                Console.Write($"{matrix[i, j],4} ");
            }
            Console.WriteLine();
        }

        // Вычисляем суммы строк
        int[] rowSums = new int[n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                rowSums[i] += matrix[i, j];
            }
        }

        Console.WriteLine("\nСуммы строк:");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Строка {i}: {rowSums[i]}");
        }

        // Сортируем строки по возрастанию суммы (пузырьковая сортировка)
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (rowSums[j] > rowSums[j + 1])
                {
                    // Меняем местами суммы
                    int tempSum = rowSums[j];
                    rowSums[j] = rowSums[j + 1];
                    rowSums[j + 1] = tempSum;

                    // Меняем местами строки в матрице
                    for (int k = 0; k < n; k++)
                    {
                        int temp = matrix[j, k];
                        matrix[j, k] = matrix[j + 1, k];
                        matrix[j + 1, k] = temp;
                    }
                }
            }
        }

        Console.WriteLine("\nОтсортированная матрица:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"{matrix[i, j],4} ");
            }
            Console.WriteLine($" | Сумма: {rowSums[i]}");
        }
    }
}