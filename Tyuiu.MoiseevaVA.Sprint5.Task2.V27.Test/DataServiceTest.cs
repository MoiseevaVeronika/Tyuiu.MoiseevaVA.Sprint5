using Tyuiu.MoiseevaVA.Sprint5.Task2.V27.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task2.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");



            DataService ds = new DataService();



            int[,] matrix = new int[3, 3]

            {

                { 1, 4, 3 },

                { 1, 1, 4 },

                { 4, 3, 8 }

            };



            ds.SaveToFileTextData(matrix);



            FileInfo fileInfo = new FileInfo(path);

            bool fileExists = fileInfo.Exists;



            Assert.AreEqual(true, fileExists);
        }
    }
}
