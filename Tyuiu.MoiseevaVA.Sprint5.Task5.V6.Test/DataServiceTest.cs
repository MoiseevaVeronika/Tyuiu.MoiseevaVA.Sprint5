using Tyuiu.MoiseevaVA.Sprint5.Task5.V6.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task5.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\DataSprint5\InPutDataFileTask5V6.txt";



            FileInfo fileInfo = new FileInfo(path);

            bool fileExists = fileInfo.Exists;



            Assert.AreEqual(true, fileExists);
        }
    }
}
