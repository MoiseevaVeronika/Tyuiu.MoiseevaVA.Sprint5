using Tyuiu.MoiseevaVA.Sprint5.Task3.V1.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task3.V1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            Console.WriteLine("***************************************************************************");



            int x = 3;

            Console.WriteLine("x = " + x);



            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            Console.WriteLine("***************************************************************************");



            string res = ds.SaveToFileTextData(x);



            Console.WriteLine("Файл создан по адресу: " + res);



            using (BinaryReader reader = new BinaryReader(File.Open(res, FileMode.Open)))

            {

                double y = reader.ReadDouble();

                Console.WriteLine("Значение из бинарного файла: " + y);

            }



            Console.ReadKey();
        }
    }
}
