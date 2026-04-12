using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests
{
    [TestClass]
    public class BugTests
    {
        [TestMethod]
        public void NewBug_ShouldBeInNewState()
        {
            var bug = new Bug();
            Assert.AreEqual(State.New, bug.State);
        }

        [TestMethod]
        public void Bug_ShouldMoveToTriaged()
        {
            var bug = new Bug();
            bug.Fire(Trigger.Triage);

            Assert.AreEqual(State.Triaged, bug.State);
        }

        [TestMethod]
        public void Bug_ShouldStartFix()
        {
            var bug = new Bug();
            bug.Fire(Trigger.Triage);
            bug.Fire(Trigger.StartFix);

            Assert.AreEqual(State.InProgress, bug.State);
        }

        [TestMethod]
        public void Bug_ShouldResolve()
        {
            var bug = new Bug();
            bug.Fire(Trigger.Triage);
            bug.Fire(Trigger.StartFix);
            bug.Fire(Trigger.Resolve);

            Assert.AreEqual(State.Resolved, bug.State);
        }

        [TestMethod]
        public void Bug_ShouldClose()
        {
            var bug = new Bug();
            bug.Fire(Trigger.Triage);
            bug.Fire(Trigger.StartFix);
            bug.Fire(Trigger.Resolve);
            bug.Fire(Trigger.Close);

            Assert.AreEqual(State.Closed, bug.State);
        }

        [TestMethod]
        public void Bug_ShouldReopenFromClosed()
        {
            var bug = new Bug();
            bug.Fire(Trigger.Triage);
            bug.Fire(Trigger.StartFix);
            bug.Fire(Trigger.Resolve);
            bug.Fire(Trigger.Close);
            bug.Fire(Trigger.Reopen);

            Assert.AreEqual(State.Reopened, bug.State);
        }

        [TestMethod]
        public void Bug_ShouldGoToRejected()
        {
            var bug = new Bug();
            bug.Fire(Trigger.Triage);
            bug.Fire(Trigger.Reject);

            Assert.AreEqual(State.Rejected, bug.State);
        }

        [TestMethod]
        public void Bug_ShouldHandleNotReproducible()
        {
            var bug = new Bug();
            bug.Fire(Trigger.Triage);
            bug.Fire(Trigger.NotReproducible);

            Assert.AreEqual(State.Rejected, bug.State);
        }

        [TestMethod]
        public void Bug_ShouldReturnToNew_WhenNeedMoreInfo()
        {
            var bug = new Bug();
            bug.Fire(Trigger.Triage);
            bug.Fire(Trigger.NeedMoreInfo);

            Assert.AreEqual(State.New, bug.State);
        }

        [TestMethod]
        public void ReopenedBug_ShouldGoToInProgress()
        {
            var bug = new Bug();
            bug.Fire(Trigger.Triage);
            bug.Fire(Trigger.StartFix);
            bug.Fire(Trigger.Resolve);
            bug.Fire(Trigger.Reopen);
            bug.Fire(Trigger.StartFix);

            Assert.AreEqual(State.InProgress, bug.State);
        }
    }
}