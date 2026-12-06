using Tyuiu.MoiseevaVA.Sprint5.Task0.V21.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task0.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt");

            DataService ds = new DataService();

            string res = ds.SaveToFileTextData(3);

            //  существует ли файл после выполнения метода

            FileInfo fileInfo = new FileInfo(path);

            bool fileExists = fileInfo.Exists;

            Assert.AreEqual(true, fileExists);
        }
    }
}
