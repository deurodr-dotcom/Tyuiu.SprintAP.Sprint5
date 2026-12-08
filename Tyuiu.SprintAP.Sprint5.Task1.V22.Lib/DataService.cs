using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SprintAP.Sprint5.Task1.V22.Lib
{
    public class DataService : ISprint5Task1V22
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            for (int x = startValue; x <= stopValue; x++)
            {
                double y;
                double denominator = 2 - x;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Sin(x) + (Math.Cos(x) + 1) / denominator + 2 * x;
                }

                y = Math.Round(y, 2);
                File.AppendAllText(path, Convert.ToString(y) + Environment.NewLine);
            }

            return path;
        }
    }
}
