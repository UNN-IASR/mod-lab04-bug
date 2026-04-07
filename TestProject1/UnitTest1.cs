using BugPro;

namespace TestProject1
{
    [TestClass]
    public sealed class UnitTest1
    {
        [TestMethod]
        public void TestMethod_Open1()
        {
            var bug = new Bug(Bug.State.Open);
            bug.Assign();

            var state = bug.GetState();

            Assert.AreEqual(Bug.State.Assigned, state);
        }

        [TestMethod]
        public void TestMethod_Open2()
        {
            var bug = new Bug(Bug.State.Open);
            _ = Assert.Throws<InvalidOperationException>(bug.Close);
        }

        [TestMethod]
        public void TestMethod_Open3()
        {
            var bug = new Bug(Bug.State.Open);
            _ = Assert.Throws<InvalidOperationException>(bug.Defer);
        }

        [TestMethod]
        public void TestMethod_Assigned4()
        {
            var bug = new Bug(Bug.State.Assigned);
            bug.Assign();

            var state = bug.GetState();

            Assert.AreEqual(Bug.State.Assigned, state);
        }

        [TestMethod]
        public void TestMethod_Assigned5()
        {
            var bug = new Bug(Bug.State.Assigned);
            bug.Close();

            var state = bug.GetState();

            Assert.AreEqual(Bug.State.Closed, state);
        }

        [TestMethod]
        public void TestMethod_Assigned6()
        {
            var bug = new Bug(Bug.State.Assigned);
            bug.Defer();

            var state = bug.GetState();

            Assert.AreEqual(Bug.State.Defered, state);
        }

        [TestMethod]
        public void TestMethod_Closed7()
        {
            var bug = new Bug(Bug.State.Closed);
            bug.Assign();

            var state = bug.GetState();

            Assert.AreEqual(Bug.State.Assigned, state);
        }

        [TestMethod]
        public void TestMethod_Closed8()
        {
            var bug = new Bug(Bug.State.Closed);
            _ = Assert.Throws<InvalidOperationException>(bug.Defer);
        }

        [TestMethod]
        public void TestMethod_Closed9()
        {
            var bug = new Bug(Bug.State.Closed);
            _ = Assert.Throws<InvalidOperationException>(bug.Close);
        }

        [TestMethod]
        public void TestMethod_Defered10()
        {
            var bug = new Bug(Bug.State.Defered);
            bug.Assign();

            var state = bug.GetState();

            Assert.AreEqual(Bug.State.Assigned, state);
        }

        [TestMethod]
        public void TestMethod_Defered11()
        {
            var bug = new Bug(Bug.State.Defered);
            _ = Assert.Throws<InvalidOperationException>(bug.Close);
        }

        [TestMethod]
        public void TestMethod_Defered12()
        {
            var bug = new Bug(Bug.State.Defered);
            _ = Assert.Throws<InvalidOperationException>(bug.Defer);
        }
    }
}
