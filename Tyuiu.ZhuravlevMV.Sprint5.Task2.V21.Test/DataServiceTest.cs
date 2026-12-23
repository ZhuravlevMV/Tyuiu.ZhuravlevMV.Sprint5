using System.IO;
using Tyuiu.ZhuravlevMV.Sprint5.Task2.V21.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task2.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            int[,] m = { { 4, 8, 5 }, { 6, 3, 2 }, { 9, 4, 5 } };
            string path = new DataService().SaveToFileTextData(m);
            Assert.IsTrue(File.Exists(path));
        }
    }
}
