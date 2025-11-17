using Sh;

namespace Sh_test
{
    [TestClass]
    public class UnitTest1
    {
        private Sh_class sh;
        private double y = 0.521;   

        [TestInitialize]
        public void Init()
        {
            sh = new Sh_class(0.5);
        }

        [TestMethod]
        public void Sh_Cycle_ExpectedValueReturned()
        {
            var val = Math.Round(sh.Sh_cycle(), 3);
            Assert.AreEqual(y, val);
        }

        [TestMethod]
        public void Sh_Recursion_ExpectedValueReturned()
        {
            var val = Math.Round(sh.Sh_recursion(), 3);
            Assert.AreEqual(y, val);
        }
    }
}
