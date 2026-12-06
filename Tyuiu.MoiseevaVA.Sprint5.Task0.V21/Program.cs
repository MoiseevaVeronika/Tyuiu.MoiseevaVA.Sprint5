using Tyuiu.MoiseevaVA.Sprint5.Task0.V21.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task0.V21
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

            Console.WriteLine("Значение в файле: " + File.ReadAllText(res));

            Console.ReadKey();
        }
    }
}
