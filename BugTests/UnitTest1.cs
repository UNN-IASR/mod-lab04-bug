using BugPro;
namespace BugTests
{
    [TestClass]
    public sealed class UnitTest1
    {
        [TestMethod]
        public void OpenedToAnalysis()
        {
            var bug = new Bug();

            bug.Start();

            Assert.AreEqual(STATE.ANALYSIS, bug.GetState());
        }

        [TestMethod]
        public void AnalysisToInProgress()
        {
            var bug = new Bug();

            bug.Start();
            bug.Accept();

            Assert.AreEqual(STATE.INPROGRESS, bug.GetState());
        }

        [TestMethod]
        public void AnalysisToDeferred()
        {
            var bug = new Bug();

            bug.Start();
            bug.ToDo();

            Assert.AreEqual(STATE.INFUTURE, bug.GetState());
        }

        [TestMethod]
        public void AnalysisToRejected()
        {
            var bug = new Bug();

            bug.Start();
            bug.Reject();

            Assert.AreEqual(STATE.REJECTED, bug.GetState());
        }

        [TestMethod]
        public void InProgressToAnalysis()
        {
            var bug = new Bug();

            bug.Start();
            bug.Accept();
            bug.Done();

            Assert.AreEqual(STATE.ANALYSIS, bug.GetState());
        }

        [TestMethod]
        public void Analysis_To_Closed()
        {
            var bug = new Bug();

            bug.Start();
            bug.Accept();
            bug.Done();
            bug.TestOk();

            Assert.AreEqual(STATE.CLOSED, bug.GetState());
        }

        [TestMethod]
        public void AnalysisToReturned()
        {
            var bug = new Bug();

            bug.Start();
            bug.Accept();
            bug.Done();
            bug.TestFailed();

            Assert.AreEqual(STATE.RETURNED, bug.GetState());
        }

        [TestMethod]
        public void ReturnedToInProgress()
        {
            var bug = new Bug();

            bug.Start();
            bug.Accept();
            bug.Done();
            bug.TestFailed();
            bug.Accept();

            Assert.AreEqual(STATE.INPROGRESS, bug.GetState());
        }

        [TestMethod]
        public void ClosedToReturned()
        {
            var bug = new Bug();

            bug.Start();
            bug.Accept();
            bug.Done();
            bug.TestOk();
            bug.Return();

            Assert.AreEqual(STATE.RETURNED, bug.GetState());
        }

        [TestMethod]
        public void RejectedToAnalysis()
        {
            var bug = new Bug();

            bug.Start();
            bug.Reject();
            bug.Return();

            Assert.AreEqual(STATE.ANALYSIS, bug.GetState());
        }
        [TestMethod]
        public void CannotAcceptWithoutStart()
        {
            var b = new Bug();

            Assert.ThrowsException<InvalidOperationException>(() => b.Accept());
        }
        [TestMethod]
        public void Cannot_Done_When_Rejected()
        {
            var b = new Bug();

            b.Start();
            b.Reject();

            Assert.ThrowsException<InvalidOperationException>(() => b.Done());
        }
        [TestMethod]
        public void Cannot_Accept_When_Closed()
        {
            var b = new Bug();

            b.Start();
            b.Accept();
            b.Done();
            b.TestOk();

            Assert.ThrowsException<InvalidOperationException>(() => b.Accept());
        }
        [TestMethod]
        public void Cannot_Return_From_Open()
        {
            var b = new Bug();

            Assert.ThrowsException<InvalidOperationException>(() => b.Return());
        }

    }
}
