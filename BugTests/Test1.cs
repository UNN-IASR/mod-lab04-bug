using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests
{
    [TestClass]
    public class BugTests
    {
        [TestMethod]
        public void Bug_CreatedWithInitialState_IsNew()
        {
            var bug = new Bug("Test Bug");
            Assert.AreEqual(BugState.New, bug.State);
        }

        [TestMethod]
        public void Bug_StartAnalysis_FromNewState_GoesToAnalysis()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            Assert.AreEqual(BugState.Analysis, bug.State);
        }

        [TestMethod]
        public void Bug_StartFix_FromAnalysisState_GoesToFixing()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            Assert.AreEqual(BugState.Fixing, bug.State);
        }

        [TestMethod]
        public void Bug_VerifySuccess_FromFixingState_GoesToResolved()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.VerifySuccess);
            Assert.AreEqual(BugState.Resolved, bug.State);
        }

        [TestMethod]
        public void Bug_ProblemSolvedYes_FromResolvedState_GoesToClosed()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.VerifySuccess);
            bug.Fire(BugTrigger.ProblemSolvedYes);
            Assert.AreEqual(BugState.Closed, bug.State);
        }

        [TestMethod]
        public void Bug_Reject_FromAnalysisState_GoesToReturned()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.Reject);
            Assert.AreEqual(BugState.Returned, bug.State);
        }

        [TestMethod]
        public void Bug_VerifyFail_FromFixingState_GoesToReturned()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.VerifyFail);
            Assert.AreEqual(BugState.Returned, bug.State);
        }

        [TestMethod]
        public void Bug_ProblemSolvedNo_FromResolvedState_GoesToReopened()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.VerifySuccess);
            bug.Fire(BugTrigger.ProblemSolvedNo);
            Assert.AreEqual(BugState.Reopened, bug.State);
        }

        [TestMethod]
        public void Bug_ReopenBug_FromClosedState_GoesToReopened()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.VerifySuccess);
            bug.Fire(BugTrigger.ProblemSolvedYes);
            bug.Fire(BugTrigger.ReopenBug);
            Assert.AreEqual(BugState.Reopened, bug.State);
        }

        [TestMethod]
        public void Bug_StartAnalysis_FromReturnedState_GoesToAnalysis()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.Reject);
            bug.Fire(BugTrigger.StartAnalysis);
            Assert.AreEqual(BugState.Analysis, bug.State);
        }

        [TestMethod]
        public void Bug_StartAnalysis_FromReopenedState_GoesToAnalysis()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.VerifySuccess);
            bug.Fire(BugTrigger.ProblemSolvedNo);
            bug.Fire(BugTrigger.StartAnalysis);
            Assert.AreEqual(BugState.Analysis, bug.State);
        }

        [TestMethod]
        public void Bug_Postpone_FromAnalysisState_StaysInAnalysis()
        {
            var bug = new Bug("Test Bug");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.Postpone);
            Assert.AreEqual(BugState.Analysis, bug.State);
        }

        [TestMethod]
        public void Bug_Title_IsSetCorrectly()
        {
            var bug = new Bug("My Test Bug");
            Assert.AreEqual("My Test Bug", bug.Title);
        }

        [TestMethod]
        public void Bug_CompleteWorkflow_CanGoFromNewToClosed()
        {
            var bug = new Bug("Workflow Test");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.VerifySuccess);
            bug.Fire(BugTrigger.ProblemSolvedYes);

            Assert.AreEqual(BugState.Closed, bug.State);
        }

        [TestMethod]
        public void Bug_ReopenedWorkflow_CanBeClosedAgain()
        {
            var bug = new Bug("Reopened Test");
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.VerifySuccess);
            bug.Fire(BugTrigger.ProblemSolvedYes);
            bug.Fire(BugTrigger.ReopenBug);
            bug.Fire(BugTrigger.StartAnalysis);
            bug.Fire(BugTrigger.StartFix);
            bug.Fire(BugTrigger.VerifySuccess);
            bug.Fire(BugTrigger.ProblemSolvedYes);

            Assert.AreEqual(BugState.Closed, bug.State);
        }
    }
}