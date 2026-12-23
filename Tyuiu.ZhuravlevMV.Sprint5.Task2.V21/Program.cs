using System;
using Tyuiu.ZhuravlevMV.Sprint5.Task2.V21.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task2.V21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint5.Task2.V21 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            int[,] m = { { 4, 8, 5 }, { 6, 3, 2 }, { 9, 4, 5 } }; string res = ds.SaveToFileTextData(m); Console.WriteLine("Файл: " + res);
            Console.ReadKey();
        }
    }
}
