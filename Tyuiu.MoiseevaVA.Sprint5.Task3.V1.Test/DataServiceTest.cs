using Tyuiu.MoiseevaVA.Sprint5.Task3.V1.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task3.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");



            DataService ds = new DataService();

            ds.SaveToFileTextData(3);



            FileInfo fileInfo = new FileInfo(path);

            bool fileExists = fileInfo.Exists;



            Assert.AreEqual(true, fileExists);
        }
    }
}
