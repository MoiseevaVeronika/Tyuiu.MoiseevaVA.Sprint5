using Tyuiu.MoiseevaVA.Sprint5.Task6.V8.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task6.V8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            Console.WriteLine("***************************************************************************");



            string path = @"C:\DataSprint5\InPutDataFileTask6V8.txt";

            Console.WriteLine("Данные находятся в файле: " + path);



            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            Console.WriteLine("***************************************************************************");



            int res = ds.LoadFromDataFile(path);

            Console.WriteLine("Количество слов длиной 2 символа = " + res);



            Console.ReadKey();
        }
    }
}
