using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SprintAP.Sprint5.Task2.V10.Lib
{
    public class DataService : ISprint5Task2V10
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                string[] row = new string[columns];

                for (int j = 0; j < columns; j++)
                {
                    int value = matrix[i, j];

                    if (value > 0)
                    {
                        value = 1;
                    }
                    else if (value < 0)
                    {
                        value = 0;
                    }

                    row[j] = Convert.ToString(value);
                }

                File.AppendAllText(path, string.Join(";", row) + Environment.NewLine);
            }

            return path;
        }
    }
}
