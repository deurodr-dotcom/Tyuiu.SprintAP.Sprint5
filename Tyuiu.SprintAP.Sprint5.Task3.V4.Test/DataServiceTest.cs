using Tyuiu.SprintAP.Sprint5.Task3.V4.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task3.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private static double ReadResult(string path)
        {
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                return reader.ReadDouble();
            }
        }

        [TestMethod]
        public void SaveToFileTextDataTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin"), path);
            Assert.IsTrue(File.Exists(path));
        }

        [TestMethod]
        public void SaveToFileTextDataValueTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            Assert.AreEqual(-0.223, ReadResult(path), 0.0001);
        }

        [TestMethod]
        public void SaveToFileTextDataX0Test()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(0);

            Assert.AreEqual(-0.693, ReadResult(path), 0.0001);
        }

        [TestMethod]
        public void SaveToFileTextDataX2Test()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(2);

            Assert.AreEqual(-0.288, ReadResult(path), 0.0001);
        }

        [TestMethod]
        public void SaveToFileTextDataOverwritesFileTest()
        {
            DataService ds = new DataService();

            ds.SaveToFileTextData(3);
            string path = ds.SaveToFileTextData(0);

            Assert.AreEqual(-0.693, ReadResult(path), 0.0001);
        }
    }
}
