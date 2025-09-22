// See https://aka.ms/new-console-template for more information

using Tyuiu.AlbornozJ.Sprint0.Task6.V0.Lib;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Hello, World!");
int[] numbsArray = new int[] { 1, 2, 3, 4, 5 };
Console.WriteLine("Сумма элементов массива = " + DataService.AdditionArray(numbsArray));
Console.WriteLine("Разность элементов массива = " + DataService.SubtractionArray(numbsArray));
Console.WriteLine("Произведение элементов массива = " + DataService.MultiplicationArray(numbsArray));
Console.ReadKey();