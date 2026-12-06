using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MoiseevaVA.Sprint5.Task4.V10.Lib
{
    public class DataService : ISprint5Task4V10
    {
        public double LoadFromDataFile(string path)
        {
            // Читаем весь текст из файла

            string strX = File.ReadAllText(path);



            // Заменяем точку на запятую на случай, если в файле разделитель дробной части — точка

            strX = strX.Replace(".", ",");



            // Преобразуем строку в число

            double x = Convert.ToDouble(strX.Trim());



            // Вычисляем формулу: y = x^3 * 1.2x + 2

            double y = Math.Pow(x, 3) * 1.2 * x + 2;



            // Округляем до 3 знаков после запятой

            return Math.Round(y, 3);
        }
    }
}
