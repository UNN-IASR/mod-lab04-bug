using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void NewBug_ShouldBeNew()
        {
            var bug = new Bug();
            Assert.AreEqual(BugState.New, bug.State);
        }

        [TestMethod]
        public void Triage_FromNew_ShouldWork()
        {
            var bug = new Bug();
            bug.Triage();
            Assert.AreEqual(BugState.Triaged, bug.State);
        }

        [TestMethod]
        public void CannotTriageTwice()
        {
            var bug = new Bug();
            bug.Triage();
            bug.Triage();
            Assert.AreEqual(BugState.Triaged, bug.State);
        }

        [TestMethod]
        public void StartFix_FromTriaged()
        {
            var bug = new Bug();
            bug.Triage();
            bug.StartFix();
            Assert.AreEqual(BugState.InProgress, bug.State);
        }

        [TestMethod]
        public void Fix_FromInProgress()
        {
            var bug = new Bug();
            bug.Triage();
            bug.StartFix();
            bug.Fix();
            Assert.AreEqual(BugState.Fixed, bug.State);
        }

        [TestMethod]
        public void Close_FromFixed()
        {
            var bug = new Bug();
            bug.Triage();
            bug.StartFix();
            bug.Fix();
            bug.Close();
            Assert.AreEqual(BugState.Closed, bug.State);
        }

        [TestMethod]
        public void Reopen_FromClosed()
        {
            var bug = new Bug();
            bug.Triage();
            bug.StartFix();
            bug.Fix();
            bug.Close();
            bug.Reopen();
            Assert.AreEqual(BugState.Reopened, bug.State);
        }

        [TestMethod]
        public void CannotFix_WithoutInProgress()
        {
            var bug = new Bug();
            bug.Fix();
            Assert.AreEqual(BugState.New, bug.State);
        }

        [TestMethod]
        public void NotABug_FromTriaged()
        {
            var bug = new Bug();
            bug.Triage();
            bug.MarkAsNotABug();
            Assert.AreEqual(BugState.NotABug, bug.State);
        }

        [TestMethod]
        public void NeedInfo_FromTriaged()
        {
            var bug = new Bug();
            bug.Triage();
            bug.RequestMoreInfo();
            Assert.AreEqual(BugState.NeedInfo, bug.State);
        }
    }
}
