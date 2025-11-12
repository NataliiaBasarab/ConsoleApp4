using System;

class Program
{
    static void Main()
    {
        // ======= ОДНОВИМІРНІ МАСИВИ =======
        Console.WriteLine("=== ОДНОВИМІРНІ МАСИВИ ===");
        int[] arr = { 3, -2, 5, 4, -1, 5, 3 };

        // 1️⃣ Середнє арифметичне елементів
        Console.WriteLine("\n1️⃣ Середнє арифметичне елементів масиву:");
        double avg = 0;
        foreach (int x in arr) avg += x;
        avg /= arr.Length;
        Console.WriteLine($"Середнє арифметичне = {avg:F2}");

        // 2️⃣ Перевірка, чи масив є паліндромом
        Console.WriteLine("\n2️⃣ Перевірка, чи масив є паліндромом:");
        bool isPalindrome = true;
        for (int i = 0; i < arr.Length / 2; i++)
        {
            if (arr[i] != arr[arr.Length - 1 - i])
            {
                isPalindrome = false;
                break;
            }
        }
        Console.WriteLine(isPalindrome ? "Масив є паліндромом." : "Масив не є паліндромом.");

        // 3️⃣ Вивести всі парні числа
        Console.WriteLine("\n3️⃣ Парні числа в масиві:");
        foreach (int x in arr)
        {
            if (x % 2 == 0)
                Console.Write(x + " ");
        }
        Console.WriteLine();

        // 4️⃣ Сума всіх додатних елементів
        Console.WriteLine("\n4️⃣ Сума всіх додатних елементів:");
        int sumPositive = SumPositive(arr);
        Console.WriteLine($"Сума додатних = {sumPositive}");

        // 5️⃣ Пошук найменшого індексу заданого елемента
        Console.WriteLine("\n5️⃣ Введіть елемент для пошуку:");
        int target = int.Parse(Console.ReadLine());
        int index = FindFirstIndex(arr, target);
        if (index != -1)
            Console.WriteLine($"Перший індекс елемента {target} = {index}");
        else
            Console.WriteLine("Елемент не знайдено.");

        // 6️⃣ Добуток усіх від’ємних елементів
        Console.WriteLine("\n6️⃣ Добуток всіх від’ємних елементів:");
        int productNegative = ProductNegative(arr);
        Console.WriteLine($"Добуток від’ємних = {productNegative}");

        // ======= БАГАТОВИМІРНІ МАСИВИ =======
        Console.WriteLine("\n\n=== БАГАТОВИМІРНІ МАСИВИ ===");

        int[,] matrix =
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        // 1️⃣ Сума елементів по головній діагоналі
        Console.WriteLine("\n1️⃣ Сума елементів по головній діагоналі:");
        int diagSum = 0;
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            diagSum += matrix[i, i];
        }
        Console.WriteLine($"Сума по головній діагоналі = {diagSum}");

        // 2️⃣ Добуток усіх елементів заданого стовпця
        Console.WriteLine("\n2️⃣ Введіть номер стовпця (0, 1 або 2):");
        int col = int.Parse(Console.ReadLine());
        int colProduct = ColumnProduct(matrix, col);
        Console.WriteLine($"Добуток елементів у стовпці {col} = {colProduct}");

        // 3️⃣ Обертання квадратної матриці на 90° проти годинникової стрілки
        Console.WriteLine("\n3️⃣ Матриця, обернена на 90° проти годинникової стрілки:");
        int[,] rotated = RotateMatrix90(matrix);

        PrintMatrix(rotated);
    }

    // 🔹 Сума додатних елементів
    static int SumPositive(int[] arr)
    {
        int sum = 0;
        foreach (int x in arr)
            if (x > 0) sum += x;
        return sum;
    }

    // 🔹 Знайти перший індекс елемента
    static int FindFirstIndex(int[] arr, int value)
    {
        for (int i = 0; i < arr.Length; i++)
            if (arr[i] == value) return i;
        return -1;
    }

    // 🔹 Добуток від’ємних елементів
    static int ProductNegative(int[] arr)
    {
        int product = 1;
        bool hasNegative = false;
        foreach (int x in arr)
        {
            if (x < 0)
            {
                product *= x;
                hasNegative = true;
            }
        }
        return hasNegative ? product : 0;
    }

    // 🔹 Добуток елементів певного стовпця матриці
    static int ColumnProduct(int[,] matrix, int column)
    {
        int product = 1;
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            product *= matrix[i, column];
        }
        return product;
    }

    // 🔹 Обертання матриці на 90° проти годинникової стрілки
    static int[,] RotateMatrix90(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        int[,] result = new int[n, n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                result[n - j - 1, i] = matrix[i, j];
            }
        }
        return result;
    }

    // 🔹 Виведення матриці
    static void PrintMatrix(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}
