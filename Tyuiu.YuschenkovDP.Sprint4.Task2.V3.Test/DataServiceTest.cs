using Tyuiu.YuschenkovDP.Sprint4.Task2.V3.Lib;

namespace Tyuiu.YuschenkovDP.Sprint4.Task2.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            // 12 элементов в диапазоне от 2 до 7; чётные: 2, 4, 6, 4, 2, 6 -> сумма = 24
            int[] numsArray = { 2, 3, 4, 5, 6, 7, 4, 3, 2, 5, 6, 7 };
            int res = ds.Calculate(numsArray);
            int wait = 24;

            Assert.AreEqual(wait, res);
        }
    }
}
