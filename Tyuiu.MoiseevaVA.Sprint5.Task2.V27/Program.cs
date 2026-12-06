using Tyuiu.MoiseevaVA.Sprint5.Task2.V27.Lib;
namespace Tyuiu.MoiseevaVA.Sprint5.Task2.V27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            Console.WriteLine("***************************************************************************");



            int rows = 3;

            int columns = 3;

            int[,] matrix = new int[rows, columns];



            Console.WriteLine("Введите элементы массива 3х3:");

            for (int i = 0; i < rows; i++)

            {

                for (int j = 0; j < columns; j++)

                {

                    Console.Write($"Введите элемент [{i},{j}]: ");

                    matrix[i, j] = Convert.ToInt32(Console.ReadLine());

                }

            }



            Console.WriteLine("\nИсходный массив:");

            for (int i = 0; i < rows; i++)

            {

                for (int j = 0; j < columns; j++)

                {

                    Console.Write($"{matrix[i, j]}\t");

                }

                Console.WriteLine();

            }



            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            Console.WriteLine("***************************************************************************");



            string res = ds.SaveToFileTextData(matrix);



            Console.WriteLine("Файл создан по адресу: " + res);

            Console.WriteLine("Данные из файла:\n");



            using (StreamReader reader = new StreamReader(res))

            {

                string line;

                while ((line = reader.ReadLine()) != null)

                {

                    Console.WriteLine(line);

                }

            }



            Console.ReadKey();
        }
    }
}
