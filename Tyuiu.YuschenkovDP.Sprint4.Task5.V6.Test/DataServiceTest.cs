using Tyuiu.YuschenkovDP.Sprint4.Task5.V6.Lib;

namespace Tyuiu.YuschenkovDP.Sprint4.Task5.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                { -3,  0,  2,  5, -1 },
                {  1, -2,  0,  4, -3 },
                {  3, -1, -2,  0,  2 },
                {  0,  5, -3,  1, -1 },
                { -2,  2,  0, -3,  4 }
            };

            int[,] wait = new int[5, 5]
            {
                { -3,  0,  1,  1, -1 },
                {  1, -2,  0,  1, -3 },
                {  1, -1, -2,  0,  1 },
                {  0,  1, -3,  1, -1 },
                { -2,  1,  0, -3,  1 }
            };

            int[,] res = ds.Calculate(matrix);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
