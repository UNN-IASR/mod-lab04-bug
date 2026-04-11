using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests;

[TestClass]
public class BugWorkflowTests
{
    [TestMethod]
    public void NewBug_InitialStateIsNew()
    {
        var bug = new Bug("Test");
        Assert.AreEqual(BugState.New, bug.State);
    }

    [TestMethod]
    public void Submit_FromNew_TransitionsToTriage()
    {
        var bug = new Bug("Test");
        bug.Submit();
        Assert.AreEqual(BugState.Triage, bug.State);
    }

    [TestMethod]
    public void FullHappyPath_NewToClose()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.StartFix();
        bug.ProblemSolved();
        bug.Close();
        Assert.AreEqual(BugState.Closed, bug.State);
    }

    [TestMethod]
    public void Defer_FromTriage_TransitionsToDeferred()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.Defer();
        Assert.AreEqual(BugState.Deferred, bug.State);
    }

    [TestMethod]
    public void Submit_FromDeferred_ReturnsToTriage()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.Defer();
        bug.Submit();
        Assert.AreEqual(BugState.Triage, bug.State);
    }

    [TestMethod]
    public void RequestInfo_FromTriage_TransitionsToNeedInfo()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.RequestInfo();
        Assert.AreEqual(BugState.NeedInfo, bug.State);
    }

    [TestMethod]
    public void Submit_FromNeedInfo_ReturnsToTriage()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.RequestInfo();
        bug.Submit();
        Assert.AreEqual(BugState.Triage, bug.State);
    }

    [TestMethod]
    public void Reject_FromTriage_TransitionsToRejected()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.Reject();
        Assert.AreEqual(BugState.Rejected, bug.State);
    }

    [TestMethod]
    public void Close_FromRejected_TransitionsToClosed()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.Reject();
        bug.Close();
        Assert.AreEqual(BugState.Closed, bug.State);
    }

    [TestMethod]
    public void MarkNotRepro_FromTriage_TransitionsToNotReproducible()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.MarkNotRepro();
        Assert.AreEqual(BugState.NotReproducible, bug.State);
    }

    [TestMethod]
    public void Reproduced_FromNotReproducible_TransitionsToResolved()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.MarkNotRepro();
        bug.Reproduced();
        Assert.AreEqual(BugState.Resolved, bug.State);
    }

    [TestMethod]
    public void NotReproduced_FromNotReproducible_TransitionsToReopen()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.MarkNotRepro();
        bug.NotReproduced();
        Assert.AreEqual(BugState.Reopen, bug.State);
    }

    [TestMethod]
    public void Submit_FromReopen_TransitionsToTriage()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.MarkNotRepro();
        bug.NotReproduced();
        bug.Submit();
        Assert.AreEqual(BugState.Triage, bug.State);
    }

    [TestMethod]
    public void Reopen_FromResolved_TransitionsToReopen()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.StartFix();
        bug.ProblemSolved();
        bug.ReopenBug();
        Assert.AreEqual(BugState.Reopen, bug.State);
    }

    [TestMethod]
    public void Reopen_FromClosed_TransitionsToReopen()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.StartFix();
        bug.ProblemSolved();
        bug.Close();
        bug.ReopenBug();
        Assert.AreEqual(BugState.Reopen, bug.State);
    }

    [TestMethod]
    public void NewBug_CannotStartFix_Directly()
    {
        var bug = new Bug("Test");
        Assert.IsFalse(bug.CanFire(BugTrigger.StartFix));
    }

    [TestMethod]
    public void Triage_CannotClose_Directly()
    {
        var bug = new Bug("Test");
        bug.Submit();
        Assert.IsFalse(bug.CanFire(BugTrigger.Close));
    }

    [TestMethod]
    public void InvalidTransition_ThrowsInvalidOperationException()
    {
        var bug = new Bug("Test");
        Assert.ThrowsException<InvalidOperationException>(() => bug.StartFix());
    }

    [TestMethod]
    public void FullCycleWithReopen_EndsInClosed()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.StartFix();
        bug.ProblemSolved();
        bug.Close();
        bug.ReopenBug();
        bug.Submit();
        bug.StartFix();
        bug.ProblemSolved();
        bug.Close();
        Assert.AreEqual(BugState.Closed, bug.State);
    }

    [TestMethod]
    public void Submit_FromRejected_ReturnsToTriage()
    {
        var bug = new Bug("Test");
        bug.Submit();
        bug.Reject();
        bug.Submit();
        Assert.AreEqual(BugState.Triage, bug.State);
    }
}
