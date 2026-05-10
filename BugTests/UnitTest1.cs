using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;
using System;

namespace BugTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Test_InitialState_IsNew()
        {
            Bug bug = new Bug();
            Assert.AreEqual(BugState.New, bug.CurrentState);
        }

        [TestMethod]
        public void Test_StartTriage_FromNew_Success()
        {
            Bug bug = new Bug();
            bug.StartTriage();
            Assert.AreEqual(BugState.Triage, bug.CurrentState);
        }

        [TestMethod]
        public void Test_AssignToDeveloper_FromTriage_Success()
        {
            Bug bug = new Bug();
            bug.StartTriage();
            bug.AssignToDeveloper();
            Assert.AreEqual(BugState.Fixing, bug.CurrentState);
        }

        [TestMethod]
        public void Test_Reject_FromTriage_Success()
        {
            Bug bug = new Bug();
            bug.StartTriage();
            bug.Reject();
            Assert.AreEqual(BugState.Closed, bug.CurrentState);
        }

        [TestMethod]
        public void Test_Resolve_FromFixing_Success()
        {
            Bug bug = new Bug();
            bug.StartTriage();
            bug.AssignToDeveloper();
            bug.Resolve();
            Assert.AreEqual(BugState.Closed, bug.CurrentState);
        }

        [TestMethod]
        public void Test_ReturnToTriage_FromFixing_Success()
        {
            Bug bug = new Bug();
            bug.StartTriage();
            bug.AssignToDeveloper();
            bug.ReturnToTriage();
            Assert.AreEqual(BugState.Triage, bug.CurrentState);
        }

        [TestMethod]
        public void Test_Reopen_FromClosed_Success()
        {
            Bug bug = new Bug();
            bug.StartTriage();
            bug.Reject();
            bug.Reopen();
            Assert.AreEqual(BugState.Triage, bug.CurrentState);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Test_InvalidTransition_AssignToDeveloper_FromNew()
        {
            Bug bug = new Bug();

            bug.AssignToDeveloper();
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Test_InvalidTransition_Resolve_FromNew()
        {
            Bug bug = new Bug();
            bug.Resolve();
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Test_InvalidTransition_Reopen_FromNew()
        {
            Bug bug = new Bug();
            bug.Reopen();
        }
    }
}