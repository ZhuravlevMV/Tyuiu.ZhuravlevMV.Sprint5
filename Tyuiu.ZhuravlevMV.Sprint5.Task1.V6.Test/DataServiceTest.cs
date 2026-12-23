using System.IO;
using Tyuiu.ZhuravlevMV.Sprint5.Task1.V6.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task1.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            string path = new DataService().SaveToFileTextData(-5, 5);
            Assert.IsTrue(File.Exists(path));
        }
    }
}
