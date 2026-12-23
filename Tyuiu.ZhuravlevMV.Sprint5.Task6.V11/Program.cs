using System;
using Tyuiu.ZhuravlevMV.Sprint5.Task6.V11.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task6.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint5.Task6.V11 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            string p = @"C:\DataSprint5\InPutDataFileTask6V11.txt"; if (System.IO.File.Exists(p)) Console.WriteLine(ds.LoadFromDataFile(p));
            Console.ReadKey();
        }
    }
}
