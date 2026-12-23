using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task5.V23.Lib
{
    public class DataService : ISprint5Task5V23
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] tokens = text.Split(new[] { ' ', '\r', '\n', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);
            double min = double.MaxValue;
            foreach (string t in tokens)
            {
                if (!t.Contains('.') && !t.Contains(',')) continue;
                if (double.TryParse(t.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    if (val < min) min = val;
                }
            }
            return Math.Round(min, 3);
        }
    }
}
