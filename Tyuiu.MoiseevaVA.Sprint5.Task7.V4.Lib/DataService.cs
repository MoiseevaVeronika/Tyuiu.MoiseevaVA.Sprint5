using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MoiseevaVA.Sprint5.Task7.V4.Lib
{
    public class DataService : ISprint5Task7V4
    {
        public string LoadDataAndSave(string path)
        {
            // Создаем путь для сохранения результата во временной папке

            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V4.txt");



            // Удаляем файл, если он остался от прошлых запусков

            FileInfo fileInfo = new FileInfo(pathSaveFile);

            if (fileInfo.Exists)

            {

                File.Delete(pathSaveFile);

            }



            // Читаем весь текст из исходного файла

            string text = File.ReadAllText(path);

            StringBuilder sb = new StringBuilder();



            // Проходим по каждому символу текста

            foreach (char c in text)

            {

                // Проверяем, является ли символ русской буквой (учитываем и Ё/ё)

                if ((c >= 'А' && c <= 'я') || c == 'Ё' || c == 'ё')

                {

                    sb.Append('#');

                }

                else

                {

                    sb.Append(c);

                }

            }



            // Записываем измененный текст в новый файл

            File.WriteAllText(pathSaveFile, sb.ToString());



            return pathSaveFile;
        }
    }
}
