using System.IO;
using Tyuiu.ZhuravlevMV.Sprint5.Task6.V11.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task6.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string p = Path.GetTempFileName();
            File.WriteAllText(p, "Привет мир слово1 слово22");
            Assert.AreEqual(2, new DataService().LoadFromDataFile(p));
        }
    }
}
