using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests;

[TestClass]
public class BugStateMachineTests
{
    [TestMethod]
    public void InitialState_ShouldBe_NewDefect()
    {
        var bug = new Bug();
        Assert.AreEqual(BugState.NewDefect, bug.State);
    }

    [TestMethod]
    public void AssignToAnalysis_TransitionsTo_DefectAnalysis()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        Assert.AreEqual(BugState.DefectAnalysis, bug.State);
    }

    [TestMethod]
    public void FromDefectAnalysis_StartFixing_TransitionsTo_Fixing()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        Assert.AreEqual(BugState.Fixing, bug.State);
    }

    [TestMethod]
    public void FromDefectAnalysis_DeferNoTime_TransitionsTo_NoTimeNow()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.DeferNoTime();
        Assert.AreEqual(BugState.NoTimeNow, bug.State);
    }

    [TestMethod]
    public void FromNoTimeNow_AssignToAnalysis_ReturnsTo_DefectAnalysis()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.DeferNoTime();
        bug.AssignToAnalysis();
        Assert.AreEqual(BugState.DefectAnalysis, bug.State);
    }

    [TestMethod]
    public void FromFixing_AssignToTester_TransitionsTo_ActionTester()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        bug.AssignToTester();
        Assert.AreEqual(BugState.ActionTester, bug.State);
    }

    [TestMethod]
    public void FromActionTester_StartFixing_ReturnsTo_Fixing()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        bug.AssignToTester();
        bug.StartFixing();
        Assert.AreEqual(BugState.Fixing, bug.State);
    }

    [TestMethod]
    public void FromFixing_MarkAsResolved_TransitionsTo_ProblemResolvedQuestion()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        bug.MarkAsResolved();
        Assert.AreEqual(BugState.ProblemResolvedQuestion, bug.State);
    }

    [TestMethod]
    public void FromProblemResolvedQuestion_Close_TransitionsTo_Closing()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        bug.MarkAsResolved();
        bug.Close();
        Assert.AreEqual(BugState.Closing, bug.State);
    }

    [TestMethod]
    public void FromProblemResolvedQuestion_Reopen_TransitionsTo_Reopening()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        bug.MarkAsResolved();
        bug.Reopen();
        Assert.AreEqual(BugState.Reopening, bug.State);
    }

    [TestMethod]
    public void FromReopening_AssignToAnalysis_ReturnsTo_DefectAnalysis()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        bug.MarkAsResolved();
        bug.Reopen();
        bug.AssignToAnalysis();
        Assert.AreEqual(BugState.DefectAnalysis, bug.State);
    }

    [TestMethod]
    public void FromFixing_MarkAsNotFix_ThenClose_TransitionsTo_Closing()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        bug.MarkAsNotFix();
        bug.Close();
        Assert.AreEqual(BugState.Closing, bug.State);
    }

    [TestMethod]
    public void FromFixing_MarkAsDuplicate_ThenClose_TransitionsTo_Closing()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        bug.MarkAsDuplicate();
        bug.Close();
        Assert.AreEqual(BugState.Closing, bug.State);
    }

    [TestMethod]
    public void FromFixing_MarkAsNotReproducible_ThenClose_TransitionsTo_Closing()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();
        bug.StartFixing();
        bug.MarkAsNotReproducible();
        bug.Close();
        Assert.AreEqual(BugState.Closing, bug.State);
    }

    [TestMethod]
    public void FullHappyPathWorkflow_EndsInClosing()
    {
        var bug = new Bug();
        bug.AssignToAnalysis();        // DefectAnalysis
        bug.StartFixing();             // Fixing
        bug.AssignToTester();          // ActionTester
        bug.StartFixing();             // Fixing
        bug.MarkAsResolved();          // ProblemResolvedQuestion
        bug.Close();                   // Closing
        Assert.AreEqual(BugState.Closing, bug.State);
    }
}