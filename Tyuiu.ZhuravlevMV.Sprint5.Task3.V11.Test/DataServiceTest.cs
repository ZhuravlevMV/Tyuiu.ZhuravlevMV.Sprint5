using System.IO;
using Tyuiu.ZhuravlevMV.Sprint5.Task3.V11.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint5.Task3.V11.Test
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
