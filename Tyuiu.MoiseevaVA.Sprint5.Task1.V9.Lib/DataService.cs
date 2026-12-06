using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MoiseevaVA.Sprint5.Task1.V9.Lib
{
    public class DataService : ISprint5Task1V9
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");



            // Если файл уже существует от прошлых запусков — удаляем его, чтобы данные не дублировались

            FileInfo fileInfo = new FileInfo(path);

            if (fileInfo.Exists)

            {

                File.Delete(path);

            }



            double y;

            string strY;



            for (int x = startValue; x <= stopValue; x++)

            {

                // Вычисляем значение функции и округляем до 2 знаков после запятой

                y = Math.Round(Math.Sin(x) + (Math.Cos(2 * x) / 2.0) - 1.5 * x, 2);

                strY = Convert.ToString(y);



                if (x != stopValue)

                {

                    File.AppendAllText(path, strY + Environment.NewLine);

                }

                else

                {

                    File.AppendAllText(path, strY);

                }

            }



            return path;
        }
    }
}
