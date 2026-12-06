using Tyuiu.MoiseevaVA.Sprint5.Task4.V10.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task4.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            // Проверяем существование исходного файла

            string path = @"C:\DataSprint5\InPutDataFileTask4V10.txt";



            FileInfo fileInfo = new FileInfo(path);

            bool fileExists = fileInfo.Exists;



            Assert.AreEqual(true, fileExists);
        }
    }
}
