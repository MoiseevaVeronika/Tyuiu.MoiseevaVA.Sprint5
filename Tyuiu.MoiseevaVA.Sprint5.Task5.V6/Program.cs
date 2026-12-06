using Tyuiu.MoiseevaVA.Sprint5.Task5.V6.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task5.V6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            Console.WriteLine("***************************************************************************");



            string path = @"C:\DataSprint5\InPutDataFileTask5V6.txt";



            Console.WriteLine("Данные находятся в файле: " + path);



            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            Console.WriteLine("***************************************************************************");



            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("Среднее значение вещественных чисел = " + res);



            Console.ReadKey();
        }
    }
}
