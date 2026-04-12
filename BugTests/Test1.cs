namespace BugTests
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Create();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.AnalysisBug);
        }
        [TestMethod]
        public void TestMethod2()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Analyze();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.NewBug);
        }
        [TestMethod]
        public void TestMethod3()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Create();
            bug.MarkNotABug();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.NotABug);
            bug.Close();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Closed);
            bug.RequestMoreInfo();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Closed);
        }
        [TestMethod]
        public void TestMethod4()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Create();
            bug.Fix();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.FixBug);
            bug.RequestMoreInfo();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.NeedMoreInfo);
            bug.Analyze();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.AnalysisBug);
        }
        [TestMethod]
        public void TestMethod5()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Create();
            bug.Fix();
            bug.Fix();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.Resolved);
            bug.NotOk();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Returned);
            bug.Analyze();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.AnalysisBug);
        }
        [TestMethod]
        public void TestMethod6()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Create();
            bug.Fix();
            bug.Fix();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.Resolved);
            bug.Ok();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Closed);
            bug.Analyze();
            bug.Ok();
            bug.RequestMoreInfo();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Closed);
            bug.Reopen();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Reopened);
            bug.Reopen();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.AnalysisBug);
        }
        [TestMethod]
        public void TestMethod7()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Create();
            bug.RequestMoreInfo();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.NeedMoreInfo);
            bug.Analyze();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.AnalysisBug);
        }
        [TestMethod]
        public void TestMethod8()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Create();
            bug.Fix();
            bug.MarkCannotReproduce();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.CannotReproduce);
            bug.NotOk();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Returned);
            bug.Analyze();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.AnalysisBug);
        }
        [TestMethod]
        public void TestMethod9()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Create();
            bug.Fix();
            bug.Fix();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.Resolved);
            bug.NotOk();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Returned);
            bug.Analyze();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.AnalysisBug);
            bug.Fix();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.FixBug);
            bug.Fix();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Resolved);
        }
        [TestMethod]
        public void TestMethod10()
        {
            var bug = new Bug(Bug.State.NewBug);
            bug.Create();
            bug.MarkNotABug();
            var state = bug.getState();
            Assert.AreEqual(state, Bug.State.NotABug);
            bug.Close();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Closed);
            bug.Fix();
            bug.Ok();
            bug.NotOk();
            bug.RequestMoreInfo();
            bug.MarkNotABug();
            bug.MarkCannotReproduce();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Closed);
            bug.Reopen();
            state = bug.getState();
            Assert.AreEqual(state, Bug.State.Reopened);
        }
    }
}
