using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BugTests;

[TestClass]
public class UnitTest1
{

    [TestMethod]
    public void Bug_InitialState_IsNewDefect()
    {
        var bug = new Bug();
        Assert.AreEqual(State.NewDefect, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_StartTriage_GoesToTriage()
    {
        var bug = new Bug();
        bug.StartTriage();
        Assert.AreEqual(State.Triage, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_AssignFix_GoesToFixing()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.AssignFix();
        Assert.AreEqual(State.Fixing, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_FixOk_ReturnsToTriage()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.AssignFix();
        bug.FixOk();
        Assert.AreEqual(State.Triage, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_ProblemSolved_GoesToClosed()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.AssignFix();
        bug.FixOk();
        bug.ProblemSolved();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_ProblemNotSolved_GoesToReopened()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.AssignFix();
        bug.FixOk();
        bug.ProblemNotSolved();
        Assert.AreEqual(State.Reopened, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_Reopen_FromReopened_GoesToTriage()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.AssignFix();
        bug.FixOk();
        bug.ProblemNotSolved();
        bug.Reopen();
        Assert.AreEqual(State.Triage, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_NotABug_GoesToReturn()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.NotABug();
        Assert.AreEqual(State.Return, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_CannotRepro_GoesToReturn()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.CannotRepro();
        Assert.AreEqual(State.Return, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_ReturnToTriage_GoesToTriage()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.NotABug();
        bug.ReturnToTriage();
        Assert.AreEqual(State.Triage, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_FixNotOk_GoesToReturn()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.AssignFix();
        bug.FixNotOk();
        Assert.AreEqual(State.Return, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_NeedMoreInfo_StaysInTriage()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.NeedMoreInfo();
        Assert.AreEqual(State.Triage, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_Duplicate_GoesToReturn()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.Duplicate();
        Assert.AreEqual(State.Return, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_Reopen_FromClosed_GoesToTriage()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.AssignFix();
        bug.FixOk();
        bug.ProblemSolved();
        bug.Reopen();
        Assert.AreEqual(State.Triage, bug.CurrentState);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Bug_AssignFix_FromNewDefect_ThrowsException()
    {
        var bug = new Bug();
        bug.AssignFix();
    }

    [TestMethod]
    public void Bug_NoTime_StaysInTriage()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.NoTime();
        Assert.AreEqual(State.Triage, bug.CurrentState);
    }

    [TestMethod]
    public void Bug_WontFix_GoesToReturn()
    {
        var bug = new Bug();
        bug.StartTriage();
        bug.WontFix();
        Assert.AreEqual(State.Return, bug.CurrentState);
    }
}