using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;
using System;

namespace BugTests
{
    [TestClass]
    public class BugWorkflowTests
    {
        [TestMethod]
        public void NewBug_StateIsNew()
        {
            var bug = new Bug();
            Assert.AreEqual(BugState.New, bug.State);
        }

        [TestMethod]
        public void Triage_FromNew_TransitionsToTriaged()
        {
            var bug = new Bug();
            bug.Triage();
            Assert.AreEqual(BugState.Triaged, bug.State);
        }

        [TestMethod]
        public void StartWork_FromTriaged_TransitionsToInProgress()
        {
            var bug = new Bug();
            bug.Triage();
            bug.StartWork();
            Assert.AreEqual(BugState.InProgress, bug.State);
        }

        [TestMethod]
        public void NeedMoreInfo_FromTriaged_TransitionsToNeedMoreInfo()
        {
            var bug = new Bug();
            bug.Triage();
            bug.NeedMoreInfo();
            Assert.AreEqual(BugState.NeedMoreInfo, bug.State);
        }

        [TestMethod]
        public void ProvideInfo_FromNeedMoreInfo_TransitionsToTriaged()
        {
            var bug = new Bug();
            bug.Triage();
            bug.NeedMoreInfo();
            bug.ProvideInfo();
            Assert.AreEqual(BugState.Triaged, bug.State);
        }

        [TestMethod]
        public void Reject_FromTriaged_TransitionsToRejected()
        {
            var bug = new Bug();
            bug.Triage();
            bug.Reject();
            Assert.AreEqual(BugState.Rejected, bug.State);
        }

        [TestMethod]
        public void Fix_FromInProgress_TransitionsToResolved()
        {
            var bug = new Bug();
            bug.Triage();
            bug.StartWork();
            bug.Fix();
            Assert.AreEqual(BugState.Resolved, bug.State);
        }

        [TestMethod]
        public void Verify_FromResolved_TransitionsToVerified()
        {
            var bug = new Bug();
            bug.Triage();
            bug.StartWork();
            bug.Fix();
            bug.Verify();
            Assert.AreEqual(BugState.Verified, bug.State);
        }

        [TestMethod]
        public void Close_FromVerified_TransitionsToClosed()
        {
            var bug = new Bug();
            bug.Triage();
            bug.StartWork();
            bug.Fix();
            bug.Verify();
            bug.Close();
            Assert.AreEqual(BugState.Closed, bug.State);
        }

        [TestMethod]
        public void Reopen_FromClosed_TransitionsToInProgress()
        {
            var bug = new Bug();
            bug.Triage();
            bug.StartWork();
            bug.Fix();
            bug.Verify();
            bug.Close();
            bug.Reopen();
            Assert.AreEqual(BugState.InProgress, bug.State);
        }

        [TestMethod]
        public void Reopen_FromRejected_TransitionsToInProgress()
        {
            var bug = new Bug();
            bug.Triage();
            bug.Reject();
            bug.Reopen();
            Assert.AreEqual(BugState.InProgress, bug.State);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void InvalidTransition_FromNewToFix_ThrowsException()
        {
            var bug = new Bug();
            bug.Fix();
        }
    }
}