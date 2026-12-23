using System.IO;
using Tyuiu.ZhuravlevMV.Sprint5.Task5.V23.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task5.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string p = Path.GetTempFileName();
            File.WriteAllText(p, "5.12 -3.456 8.9");
            Assert.AreEqual(-3.456, new DataService().LoadFromDataFile(p));
        }
    }
}
