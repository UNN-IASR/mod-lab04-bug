using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;
using System;

namespace BugTests
{
    [TestClass]
    public class BugTests
    {
        [TestMethod]
        public void InitialState_ShouldBeNew()
        {
            var bug = new Bug();
            Assert.AreEqual(State.New, bug.CurrentState);
        }

        [TestMethod]
        public void Analyze_ShouldChangeStateToAnalysis()
        {
            var bug = new Bug();
            bug.Analyze();
            Assert.AreEqual(State.Analysis, bug.CurrentState);
        }

        [TestMethod]
        public void StartFix_FromAnalysis_ShouldChangeStateToFixing()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            Assert.AreEqual(State.Fixing, bug.CurrentState);
        }

        [TestMethod]
        public void AssignToDeveloper_InFixing_ShouldSetAssignee()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.AssignToDeveloper();
            Assert.AreEqual("Developer", bug.Assignee);
            Assert.AreEqual(State.Fixing, bug.CurrentState);
        }

        [TestMethod]
        public void FixCompleted_ShouldChangeToTesting()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.FixCompleted();
            Assert.AreEqual(State.Testing, bug.CurrentState);
        }

        [TestMethod]
        public void TestPassed_ShouldCloseWithFixedResolution()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.FixCompleted();
            bug.TestPassed();
            Assert.AreEqual(State.Closed, bug.CurrentState);
            Assert.AreEqual(ResolutionType.Fixed, bug.Resolution);
        }

        [TestMethod]
        public void TestFailed_ShouldReturnToFixing()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.FixCompleted();
            bug.TestFailed();
            Assert.AreEqual(State.Fixing, bug.CurrentState);
        }

        [TestMethod]
        public void CloseAsDuplicate_FromAnalysis_ShouldCloseWithDuplicateResolution()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.CloseAsDuplicate();
            Assert.AreEqual(State.Closed, bug.CurrentState);
            Assert.AreEqual(ResolutionType.Duplicate, bug.Resolution);
        }

        [TestMethod]
        public void Reopen_FromClosed_ShouldGoToAnalysisAndResetResolution()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.CloseAsWontFix();
            bug.Reopen();
            Assert.AreEqual(State.Analysis, bug.CurrentState);
            Assert.AreEqual(ResolutionType.None, bug.Resolution);
            Assert.IsNull(bug.Assignee);
        }

        [TestMethod]
        public void InvalidTransition_ShouldThrowInvalidOperationException()
        {
            var bug = new Bug();
            Assert.ThrowsException<InvalidOperationException>(() => bug.StartFix());
        }

        [TestMethod]
        public void CloseAsNeedMoreInfo_FromFixing_ShouldWork()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.CloseAsNeedMoreInfo();
            Assert.AreEqual(State.Closed, bug.CurrentState);
            Assert.AreEqual(ResolutionType.NeedMoreInfo, bug.Resolution);
        }

        [TestMethod]
        public void FullWorkflow_NewToClosedFixed()
        {
            var bug = new Bug();
            bug.Analyze();
            Assert.AreEqual(State.Analysis, bug.CurrentState);
            bug.StartFix();
            bug.AssignToTester();
            Assert.AreEqual("Tester", bug.Assignee);
            bug.FixCompleted();
            Assert.AreEqual(State.Testing, bug.CurrentState);
            bug.TestPassed();
            Assert.AreEqual(State.Closed, bug.CurrentState);
            Assert.AreEqual(ResolutionType.Fixed, bug.Resolution);
        }

        [TestMethod]
        public void Reopen_AfterClose_ShouldAllowNewAnalysis()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.CloseAsNotDefect();
            bug.Reopen();
            bug.StartFix();
            Assert.AreEqual(State.Fixing, bug.CurrentState);
        }

        [TestMethod]
        public void AssignToProductTeam_InFixing_ShouldSetAssignee()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.AssignToProductTeam();
            Assert.AreEqual("ProductTeam", bug.Assignee);
        }

        [TestMethod]
        public void TestPassed_WithoutFixCompleted_ShouldThrow()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            Assert.ThrowsException<InvalidOperationException>(() => bug.TestPassed());
        }
    }
}