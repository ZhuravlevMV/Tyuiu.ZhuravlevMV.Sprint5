using System.IO;
using Tyuiu.ZhuravlevMV.Sprint5.Task4.V15.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task4.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string p = Path.GetTempFileName();
            File.WriteAllText(p, "2.5");
            Assert.AreEqual(3.723, new DataService().LoadFromDataFile(p));
        }
    }
}
