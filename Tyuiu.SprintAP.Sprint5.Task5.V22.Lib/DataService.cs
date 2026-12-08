using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SprintAP.Sprint5.Task5.V22.Lib
{
    public class DataService : ISprint5Task5V22
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            string[] tokens = text.Split(
                new[] { ' ', '\t', '\r', '\n', ';' },
                StringSplitOptions.RemoveEmptyEntries);

            double min = 0;
            bool found = false;

            foreach (string token in tokens)
            {
                string normalized = token.Replace(',', '.');

                if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    continue;
                }

                value = Math.Round(value, 3);

                if (value == Math.Truncate(value) && value % 4 == 0)
                {
                    if (!found || value < min)
                    {
                        min = value;
                        found = true;
                    }
                }
            }

            return min;
        }
    }
}
