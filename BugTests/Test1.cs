using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using BugPro;

namespace BugTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void InitialState_IsNewDefect()
        {
            var bug = new Bug();
            Assert.AreEqual(BugState.NewDefect, bug.CurrentState);
        }

        [TestMethod]
        public void NewDefect_ToTriaging()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);

            Assert.AreEqual(BugState.Triaging, bug.CurrentState);
        }

        [TestMethod]
        public void Triaging_ToNeedMoreInfo()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.RequestMoreInfo);

            Assert.AreEqual(BugState.NeedMoreInfo, bug.CurrentState);
        }

        [TestMethod]
        public void NeedMoreInfo_ToTriaging()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.RequestMoreInfo);
            bug.Fire(BugTrigger.ReceiveMoreInfo);

            Assert.AreEqual(BugState.Triaging, bug.CurrentState);
        }

        [TestMethod]
        public void Triaging_ToInProgress()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.StartFix);

            Assert.AreEqual(BugState.InProgress, bug.CurrentState);
        }

        [TestMethod]
        public void InProgress_ToClosed()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.Resolve);

            Assert.AreEqual(BugState.Closed, bug.CurrentState);
        }

        [TestMethod]
        public void Closed_ToReopened()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.Resolve);
            bug.Fire(BugTrigger.Reopen);

            Assert.AreEqual(BugState.Reopened, bug.CurrentState);
        }

        [TestMethod]
        public void Triaging_ToRejected_NotBug()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.RejectAsNotBug);

            Assert.AreEqual(BugState.Rejected, bug.CurrentState);
        }

        [TestMethod]
        public void Triaging_ToRejected_Duplicate()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.RejectAsDuplicate);

            Assert.AreEqual(BugState.Rejected, bug.CurrentState);
        }

        [TestMethod]
        public void Rejected_ToReturned()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.RejectAsWontFix);
            bug.Fire(BugTrigger.Return);

            Assert.AreEqual(BugState.Returned, bug.CurrentState);
        }

        [TestMethod]
        public void Returned_ToTriaging()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.Return);
            bug.Fire(BugTrigger.StartTriage);

            Assert.AreEqual(BugState.Triaging, bug.CurrentState);
        }

        

        [TestMethod]
        public void CanFire_WorksCorrectly()
        {
            var bug = new Bug();

            Assert.IsTrue(bug.CanFire(BugTrigger.StartTriage));
            Assert.IsFalse(bug.CanFire(BugTrigger.Resolve));
        }
    }
}