// See https://aka.ms/new-console-template for more information

using Tyuiu.AlbornozJ.Sprint0.Task7.V0.Lib;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Hello, World!");
Console.Title = "Спринт #0 | Выполнил: Альборноз Гарсия Х. Х. | ИИПб-25-1";
//Длинна строки 75 символов
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #0                                                               *");
Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
Console.WriteLine("* Задание #7                                                              *");
Console.WriteLine("* Вариант #0                                                              *");
Console.WriteLine("* Выполнил: Альборноз Гарсия Хосе Хулиан | ИИПб-25-1                      *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Написать консольную программу на С#, которая суммирует значения двух    *");
Console.WriteLine("* одиныковых массивов по длинне.                                          *");
Console.WriteLine("*                                                                         *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

int[] arrayNums1 = new int[] { 1, 2, 3, 4, 5 };

Console.WriteLine("Значение элементов массива Nº1");
for (int i = 0; i < arrayNums1.Length; i++)
{
    Console.Write(arrayNums1[i] + ", ");
}
Console.WriteLine();

int[] arrayNums2 = new int[] { 1, 2 , 3, 4, 5 };
Console.WriteLine("Значение элементов массива Nº2");
for (int i = 0; i < arrayNums2.Length; i++)
{
    Console.Write(arrayNums2[i] + ", ");
}

Console.WriteLine();
Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");
if (arrayNums1.Length == arrayNums2.Length)
{
    int[] resultArray = DataService.AdditionArrays(arrayNums1, arrayNums2);

    Console.WriteLine("Сумма элементов массива ровна:");
    for (int i = 0; i < resultArray.Length; i++)
    {
        Console.Write(resultArray[i] + ", ");
    }
}
else
{
    Console.WriteLine("Ошибка! Исходные массивы имеют разное количество элементов");
}
Console.ReadKey();