using System.IO;
using Tyuiu.ZhuravlevMV.Sprint5.Task0.V25.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task0.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            string path = new DataService().SaveToFileTextData(3);
            Assert.IsTrue(File.Exists(path));
        }
    }
}
