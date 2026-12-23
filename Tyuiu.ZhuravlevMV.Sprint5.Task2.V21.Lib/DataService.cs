using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task2.V21.Lib
{
    public class DataService : ISprint5Task2V21
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.txt");
            if (File.Exists(path)) File.Delete(path);
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] m = (int[,])matrix.Clone();
            for (int i = 0; i < rows; i++)
            {
                string line = "";
                for (int j = 0; j < cols; j++)
                {
                    if (m[i, j] % 2 != 0) m[i, j] = 0;
                    line += (j < cols - 1) ? $"{m[i, j]};" : $"{m[i, j]}";
                }
                if (i != rows - 1) File.AppendAllText(path, line + Environment.NewLine);
                else File.AppendAllText(path, line);
            }
            return path;
        }
    }
}
