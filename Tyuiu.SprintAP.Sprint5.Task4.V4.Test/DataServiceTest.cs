using Tyuiu.SprintAP.Sprint5.Task4.V4.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task4.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private static string CreateInputFile(string content)
        {
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllText(path, content);
            return path;
        }

        [TestMethod]
        public void LoadFromDataFileX3Test()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("3");

            Assert.AreEqual(-0.758, ds.LoadFromDataFile(path), 0.0001);
        }

        [TestMethod]
        public void LoadFromDataFileX1Test()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("1");

            Assert.AreEqual(0.463, ds.LoadFromDataFile(path), 0.0001);
        }

        [TestMethod]
        public void LoadFromDataFileX0Test()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("0");

            Assert.AreEqual(0, ds.LoadFromDataFile(path), 0.0001);
        }

        [TestMethod]
        public void LoadFromDataFileCommaSeparatorTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("3,5");

            Assert.AreEqual(-0.934, ds.LoadFromDataFile(path), 0.0001);
        }

        [TestMethod]
        public void LoadFromDataFileWithNewLineTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("3" + Environment.NewLine);

            Assert.AreEqual(-0.758, ds.LoadFromDataFile(path), 0.0001);
        }
    }
}
