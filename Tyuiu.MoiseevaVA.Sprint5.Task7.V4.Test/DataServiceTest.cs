using Tyuiu.MoiseevaVA.Sprint5.Task7.V4.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task7.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string inputPath = @"C:\DataSprint5\InPutDataFileTask7V4.txt";



            DataService ds = new DataService();

            string pathSaveFile = ds.LoadDataAndSave(inputPath);



            FileInfo fileInfo = new FileInfo(pathSaveFile);

            bool fileExists = fileInfo.Exists;



            Assert.AreEqual(true, fileExists);
        }
    }
}
