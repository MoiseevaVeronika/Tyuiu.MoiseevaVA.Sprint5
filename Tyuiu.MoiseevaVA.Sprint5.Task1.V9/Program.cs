using Tyuiu.MoiseevaVA.Sprint5.Task1.V9.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task1.V9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            Console.WriteLine("***************************************************************************");



            int startValue = -5;

            int stopValue = 5;



            Console.WriteLine("Старт шага = " + startValue);

            Console.WriteLine("Конец шага = " + stopValue);



            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            Console.WriteLine("***************************************************************************");



            string res = ds.SaveToFileTextData(startValue, stopValue);

            string[] lines = File.ReadAllLines(res);



            Console.WriteLine("+----------+----------+");

            Console.WriteLine("|    X     |   f(x)   |");

            Console.WriteLine("+----------+----------+");



            for (int i = 0; i < lines.Length; i++)

            {

                Console.WriteLine("|{0,5:d}     | {1,7}  |", startValue + i, lines[i]);

            }



            Console.WriteLine("+----------+----------+");

            Console.WriteLine("Файл создан по адресу: " + res);



            Console.ReadKey();
        }
    }
}
