using Tyuiu.MoiseevaVA.Sprint5.Task4.V10.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task4.V10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            Console.WriteLine("***************************************************************************");



            // Путь к файлу с данными (символ @ позволяет не дублировать слэши)

            string path = @"C:\DataSprint5\InPutDataFileTask4V10.txt";



            Console.WriteLine("Данные находятся в файле: " + path);



            if (File.Exists(path))

            {

                Console.WriteLine("Значение X в файле: " + File.ReadAllText(path));

            }

            else

            {

                Console.WriteLine("Файл не найден! Создайте папку C:\\DataSprint5 и положите туда файл.");

            }



            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            Console.WriteLine("***************************************************************************");



            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("Результат выражения y = " + res);



            Console.ReadKey();
        }
    }
}
