// //Задача №1:
// // Напишите программу, которая:
// // 1. Создает массив из 10 случайных чисел от 1 до 100
// // 2. Выводит его на экран
// // 3. Находит сумму всех элементов
// // 4. Находит максимальный и минимальный элементы
// // 5. Вычисляет среднее арифметическое
// Random rand = new Random();
// int[] mass = new int[10];
// int sum = 0;
// for (int i = 0; i < mass.Length; i++)
// {
//     mass[i] = rand.Next(1, 101);
// }
// Console.WriteLine($" Массив случайных чисел от 1 до 100: {String.Join(", ", mass)}");
// for (int i = 0; i < mass.Length; i++)
// {
//     sum += mass[i];
// }
// Console.WriteLine($"Сумма чисел массива: {sum}");
// int max = mass[0];
// for (int i = 0; i < mass.Length; i++)
// {
//     if (max < mass[i])
//     {
//         max = mass[i];
//     }
// }
// Console.WriteLine($"Максимальное число массива: {max}");
// int min = mass[0];
// for (int i = 0; i < mass.Length; i++)
// {
//     if (min > mass[i])
//     {
//         min = mass[i];
//     }
// }
// Console.WriteLine($"Минимальное число массива: {min}");
// double arithMean = (double)sum / mass.Length;
// Console.WriteLine($"Среднее арифметическое массива: {arithMean}");


// //Задача №2:
// // Напишите программу, которая:
// // 1. Запрашивает у пользователя размер массива
// // 2. Заполняет массив числами, введенными с клавиатуры
// // 3. Удаляет все четные числа из массива
// //    (создает новый массив только с нечетными числами)
// // 4. Выводит исходный и результирующий массивы
// Console.Write("Введите размер массива: ");
// int[] massTwo = new int[Convert.ToInt32(Console.ReadLine())];
// Console.Write("Введите элементы массива: ");
// for (int i = 0; i < massTwo.Length; i++)
// {
//     massTwo[i] = Convert.ToInt32(Console.ReadLine());
// }
// Console.WriteLine($"Массив полученных чисел: {String.Join(", ", massTwo)}");
// List<int> massTwoList = new List<int>();
// for (int i = 0; i < massTwo.Length; i++)
// {
//     int element = massTwo[i] % 2;
//     if (element != 0)
//     {
//         massTwoList.Add(massTwo[i]);
//     }

// }
// int[] massTwoOdd = massTwoList.ToArray();
// Console.WriteLine($"Массив полученных нечетных чисел: {String.Join(", ", massTwoOdd)}");


// //Задача №3:
// // Напишите программу, которая:
// // 1. Создает массив строк (можно названия городов или имена)
// // 2. Сортирует массив по алфавиту
// // 3. Ищет в массиве строку, введенную пользователем
// // 4. Выводит индекс найденного элемента или сообщение, что элемент не найден
// string[] massCity = new string[3];
// int index = 0;
// Console.Write("Введите название 3 городов: ");
// while (index < 3)
// {
//     massCity[index] = Console.ReadLine();
//     index += 1;
// }
// Array.Sort(massCity);
// Console.WriteLine($"Массив полученных городов: {String.Join(", ", massCity)}");
// bool? corresStr = null;
// Console.Write("Введите название одного из городов указанных вами ранее: ");
// int integr = 0;
// while (integr == 0)
// {
//     string cityName = Console.ReadLine();
//     for (int i = 0; i < massCity.Length; i++)
//     {
//         corresStr = String.Equals(massCity[i].ToLower(), cityName.ToLower(), StringComparison.Ordinal);
//         if (corresStr == true)
//         {
//             Console.WriteLine($"Индекс введенного значения равен: {i}");
//             integr += 1;
//         }
//     }
//     if (integr == 1)
//     {
//         continue;
//     }
//     else
//     {
//         Console.WriteLine("Введите значение заново, элемент не найден!");
//     }
// }


// //Задача №4:
// // Напишите программу, которая:
// // 1. Создает матрицу 5x5 случайных чисел от -10 до 10
// // 2. Находит сумму элементов каждой строки
// // 3. Находит сумму элементов каждого столбца
// // 4. Находит сумму элементов главной диагонали
// int[,] matrix = new int[5, 5];
// Random randTwo = new Random();
// int sum = 0;
// int sumRow = 0;
// int mainDiag = 0;
// List<int> massSum = new List<int>();
// List<int> massSumRow = new List<int>();
// for (int i = 0; i < matrix.GetLength(0); i++)
// {
//     sum = 0;
//     sumRow = 0;
//     for (int j = 0; j < matrix.GetLength(1); j++)
//     {
//         matrix[i, j] = randTwo.Next(-10, 11);
//         if (matrix[i, j] < 0 || matrix[i, j] == 10)
//         {
//             Console.Write($"|{matrix[i, j]}|");
//         }
//         else
//         {
//             Console.Write($"| {matrix[i, j]}|");
//         }
//         sum += matrix[i, j];
//     }
//     Console.WriteLine();
//     massSum.Add(sum);
// }
// for (int j = 0; j < matrix.GetLength(1); j++)
// {
//     sumRow = 0;
//     for (int i = 0; i < matrix.GetLength(0); i++)
//     {
//         sumRow += matrix[i, j];
//         if (i == j)
//         {
//             mainDiag += matrix[i, j];
//         }
//     }
//     massSumRow.Add(sumRow);
// }
// Console.WriteLine();
// Console.WriteLine("Cуммы строк в матрице равны:");
// for (int i = 0; i < matrix.GetLength(0); i++)
// {
//     Console.WriteLine($"Cумма элементов строки №{i + 1} равна: {massSum[i]}");
// }
// Console.WriteLine();
// Console.WriteLine("Cуммы столбцов в матрице равны:");
// for (int j = 0; j < matrix.GetLength(1); j++)
// {
//     Console.WriteLine($"Cумма элементов столбца №{j + 1} равна: {massSumRow[j]}");
// }
// Console.WriteLine();
// Console.WriteLine($"Сумма главной диагонали равна: {mainDiag}");


// //Задача №5:
// // Напишите программу, которая:
// // 1. Создает массив из N случайных целых чисел
// // 2. Находит в массиве все пары чисел, сумма которых равна заданному числу K
// // 3. Выводит эти пары без повторений (если есть пара (3, 5), не выводить (5, 3))
// // 
// // Пример:
// // Массив: [1, 3, 5, 7, 9]
// // K = 8
// // Пары: (1, 7), (3, 5)
// List<int> massSum = new List<int>();
// Random numbers = new Random();
// int k = numbers.Next(1, 101);
// int sum = 0;
// int[] numOriginal = new int[100]; ;
// for (int i = 0; i < numOriginal.Length; i++)
// {
//     numOriginal[i] = numbers.Next(1, 101);
// }
// Console.WriteLine($" Массив случайных чисел от 1 до 100: {String.Join(", ", numOriginal)}");
// Console.WriteLine();
// int[] numOriginalCopy = new int[numOriginal.Length];
// Array.Copy(numOriginal, numOriginalCopy, numOriginal.Length);
// for (int i = 0; i < numOriginal.Length; i++)
// {
//     for (int j = 0; j < numOriginalCopy.Length; j++)
//     {

//         sum = numOriginal[i] + numOriginalCopy[j];
//         if (sum == k && numOriginal[i] != numOriginalCopy[j])
//         {
//             massSum.Add(numOriginal[i]);
//             massSum.Add(numOriginalCopy[j]);
//         }
//     }
// }
// bool? tr = null;
// int[] massSumArray = massSum.Distinct().ToArray();
// for (int i = 0; i < numOriginal.Length; i++)
// {
//     if (numOriginal[i] == k / 2)
//     {
//         if (numOriginal[i] == k / 2)
//         {
//             tr = true;
//         }
//     }
// }
// string delimiter = " | ";
// if (tr == true)
// {
//     string result = string.Join(delimiter, massSumArray.Chunk(2).Select(chunk => string.Join(",", chunk)));
//     Console.WriteLine($"| {result} | {k / 2},{k / 2} |");
// }
// else
// {
//     string result = string.Join(delimiter, massSumArray.Chunk(2).Select(chunk => string.Join(",", chunk)));
//     Console.WriteLine($"| {result} |");
// }


// //Задача №6:
// Реализуйте сжатие массива по алгоритму RLE (Run-Length Encoding):
// 1. Пользователь вводит строку (например, "AAABBBCCDAA")
// 2. Преобразуйте строку в массив символов
// 3. Сожмите массив: заменяйте повторяющиеся символы на пару [символ, количество]
// 4. Выведите сжатый результат
// 
// Пример:
// Ввод: "AAABBBCCDAA"
// Вывод: "A3B3C2D1A2"
Console.Write("Введите значения:");
string str = Console.ReadLine().ToUpper();
char[] symbol = str.ToCharArray();
List<char> myListSymbol = new List<char>();
int indexStart = 0;
int indexEnd = 0;
int numberOfOccur = 0;
for (int i = 0; i < symbol.Length; i++)
{
    myListSymbol.Add(symbol[i]);
}
char[] symbolCopy = myListSymbol.ToArray();
symbolCopy = symbolCopy.Distinct().ToArray();
char[] symbolFin = new char[symbolCopy.Length * 2];
char[] symbolIndex = new char[symbolCopy.Length];
bool? num = null;
for (int i = 0; i < symbolCopy.Length; i++)
{
    indexEnd = 0;
    indexStart = 0;
    indexStart = Array.IndexOf(symbol, symbolCopy[i]);
    indexEnd = Array.LastIndexOf(symbol, symbolCopy[i]);
    numberOfOccur = indexEnd - indexStart + 1;
    if (numberOfOccur > 9)
    {
        num = true;
    }
    char numberOfOccurChr = (char)(numberOfOccur + '0');
    symbolIndex[i] = numberOfOccurChr;
}
for (int j = 0; j < symbolFin.Length; j++)
{
    if (j % 2 == 0)
    {
        symbolFin[j] = symbolCopy[j / 2];
    }
    else
    {
        symbolFin[j] = symbolIndex[((j + 1) / 2) - 1];
    }
}
if (num == true)
{
    Console.WriteLine("Перезапустите программу заново т.к. тип данных char может содержать только один символ!!!");
}
else
{
    foreach (char item in symbolFin)
    {
        Console.Write(item);
    }
}
