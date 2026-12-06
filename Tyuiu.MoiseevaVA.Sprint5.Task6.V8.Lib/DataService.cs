using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MoiseevaVA.Sprint5.Task6.V8.Lib
{
    public class DataService : ISprint5Task6V8
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;



            using (StreamReader reader = new StreamReader(path))

            {

                string line;

                while ((line = reader.ReadLine()) != null)

                {

                    // Разбиваем строку на отдельные слова, убирая пробелы и знаки препинания

                    char[] separators = new char[] { ' ', ',', '.', '!', '?', ':', ';', '\t' };

                    string[] words = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);



                    foreach (string word in words)

                    {

                        // Если длина слова ровно 2 символа — увеличиваем счётчик

                        if (word.Length == 2)

                        {

                            count++;

                        }

                    }

                }

            }



            return count;
        }
    }
}
