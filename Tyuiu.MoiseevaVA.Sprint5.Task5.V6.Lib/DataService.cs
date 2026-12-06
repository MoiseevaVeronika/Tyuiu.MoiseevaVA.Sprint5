using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MoiseevaVA.Sprint5.Task5.V6.Lib
{
    public class DataService : ISprint5Task5V6
    {
        public double LoadFromDataFile(string path)
        {
            double sum = 0;

            int count = 0;



            using (StreamReader reader = new StreamReader(path))

            {

                string line;

                while ((line = reader.ReadLine()) != null)

                {

                    // Заменяем точку на запятую для правильного чтения дробей в русской системе

                    line = line.Replace(".", ",");



                    // Разбиваем строку на элементы (числа) по пробелам и табуляциям

                    string[] values = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);



                    foreach (string valStr in values)

                    {

                        if (double.TryParse(valStr, out double val))

                        {

                            // Проверяем, является ли число вещественным (дробным, т.е. с остатком от деления на 1 != 0)

                            if (val % 1 != 0)

                            {

                                sum += val;

                                count++;

                            }

                        }

                    }

                }

            }



            if (count == 0) return 0;



            // Находим среднее значение и округляем до 3 знаков

            return Math.Round(sum / count, 3);
        }
    }
}
