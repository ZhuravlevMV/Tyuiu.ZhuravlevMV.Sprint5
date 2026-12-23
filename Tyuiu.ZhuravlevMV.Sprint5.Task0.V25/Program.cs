using System;
using Tyuiu.ZhuravlevMV.Sprint5.Task0.V25.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task0.V25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint5.Task0.V25 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            string res = ds.SaveToFileTextData(3); Console.WriteLine("Файл: " + res);
            Console.ReadKey();
        }
    }
}
