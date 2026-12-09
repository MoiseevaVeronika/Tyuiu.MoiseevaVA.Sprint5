using Tyuiu.MoiseevaVA.Sprint5.Task7.V4.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task7.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            Console.WriteLine("***************************************************************************");



            string path = @"C:\DataSprint5\InPutDataFileTask7V4.txt";

            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("Исходный текст:\n" + File.ReadAllText(path));



            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            Console.WriteLine("***************************************************************************");



            string pathSaveFile = ds.LoadDataAndSave(path);



            Console.WriteLine("Находится в файле: " + pathSaveFile);

            Console.WriteLine("Текст после замены:\n" + File.ReadAllText(pathSaveFile));



            Console.ReadKey();
        }
    }
}
