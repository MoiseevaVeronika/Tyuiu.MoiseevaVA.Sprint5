using Tyuiu.MoiseevaVA.Sprint5.Task1.V9.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task1.V9.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");



            DataService ds = new DataService();

            ds.SaveToFileTextData(-5, 5);



            FileInfo fileInfo = new FileInfo(path);

            bool fileExists = fileInfo.Exists;



            Assert.AreEqual(true, fileExists);
        }
    }
}
