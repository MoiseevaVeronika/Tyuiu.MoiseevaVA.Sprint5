using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MoiseevaVA.Sprint5.Task3.V1.Lib
{
    public class DataService : ISprint5Task3V1
    {
        public string SaveToFileTextData(int x)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");



            double y = (Math.Pow(x, 3) - 8) / (2 * Math.Pow(x, 2));

            y = Math.Round(y, 3);



            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.OpenOrCreate), Encoding.UTF8))

            {

                writer.Write(BitConverter.GetBytes(y));

            }



            return path;
        }
    }
}
