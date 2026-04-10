using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;
using static BugPro.Bug;

namespace BugTests;

[TestClass]
public class UnitTest1
{
    [TestMethod]
    public void NewBug_AfterCreate_GoesToTriaged()
    {
        var bug = new Bug();

        bug.Create();

        Assert.AreEqual(State.Triaged, bug.CurrentState);
    }

    [TestMethod]
    public void TriagedBug_AfterSendToFix_GoesToFixing()
    {
        var bug = CreateTriagedBug();

        bug.SendToFix();

        Assert.AreEqual(State.Fixing, bug.CurrentState);
    }

    [TestMethod]
    public void FixingBug_AfterMarkFixed_GoesToReadyForVerification()
    {
        var bug = CreateFixingBug();

        bug.MarkFixed();

        Assert.AreEqual(State.ReadyForVerification, bug.CurrentState);
    }

    [TestMethod]
    public void ReadyForVerificationBug_AfterClose_GoesToClosed()
    {
        var bug = CreateReadyForVerificationBug();

        bug.Close();

        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    [TestMethod]
    public void TriagedBug_CanBeReturnedToTriageQueue()
    {
        var bug = CreateTriagedBug();

        bug.ReturnToTriage("нужно больше информации");

        Assert.AreEqual(State.Returned, bug.CurrentState);
    }

    [TestMethod]
    public void FixingBug_CanBeReturnedToTriageQueue()
    {
        var bug = CreateFixingBug();

        bug.ReturnToTriage("не воспроизводимо");

        Assert.AreEqual(State.Returned, bug.CurrentState);
    }

    [TestMethod]
    public void ReadyForVerificationBug_CanBeReturnedToTriageQueue()
    {
        var bug = CreateReadyForVerificationBug();

        bug.ReturnToTriage("проблема не решена");

        Assert.AreEqual(State.Returned, bug.CurrentState);
    }

    [TestMethod]
    public void ReturnedBug_AfterCreate_GoesBackToTriaged()
    {
        var bug = CreateTriagedBug();
        bug.ReturnToTriage("дублирование");

        bug.Create();

        Assert.AreEqual(State.Triaged, bug.CurrentState);
    }

    [TestMethod]
    public void ClosedBug_AfterReopen_GoesToReopened()
    {
        var bug = CreateClosedBug();

        bug.Reopen("ошибка повторилась");

        Assert.AreEqual(State.Reopened, bug.CurrentState);
    }

    [TestMethod]
    public void ReopenedBug_AfterCreate_GoesToTriaged()
    {
        var bug = CreateClosedBug();
        bug.Reopen("ошибка повторилась");

        bug.Create();

        Assert.AreEqual(State.Triaged, bug.CurrentState);
    }

    [TestMethod]
    public void Create_CannotBeCalledTwiceInRow()
    {
        var bug = CreateTriagedBug();

        Assert.ThrowsException<InvalidOperationException>(() => bug.Create());
    }

    [TestMethod]
    public void Close_CannotBeCalledBeforeVerification()
    {
        var bug = CreateFixingBug();

        Assert.ThrowsException<InvalidOperationException>(() => bug.Close());
    }

    [TestMethod]
    public void ReturnToTriage_WithoutReason_ThrowsArgumentException()
    {
        var bug = CreateTriagedBug();

        Assert.ThrowsException<ArgumentException>(() => bug.ReturnToTriage(" "));
    }

    [TestMethod]
    public void Reopen_WithoutReason_ThrowsArgumentException()
    {
        var bug = CreateClosedBug();

        Assert.ThrowsException<ArgumentException>(() => bug.Reopen(string.Empty));
    }

    [TestMethod]
    public void History_IsFilledDuringWorkflow()
    {
        var bug = new Bug();
        bug.Create();
        bug.SendToFix();
        bug.MarkFixed();
        bug.Close();

        Assert.IsTrue(bug.History.Count >= 4);
    }

    private static Bug CreateTriagedBug()
    {
        var bug = new Bug();
        bug.Create();
        return bug;
    }

    private static Bug CreateFixingBug()
    {
        var bug = CreateTriagedBug();
        bug.SendToFix();
        return bug;
    }

    private static Bug CreateReadyForVerificationBug()
    {
        var bug = CreateFixingBug();
        bug.MarkFixed();
        return bug;
    }

    private static Bug CreateClosedBug()
    {
        var bug = CreateReadyForVerificationBug();
        bug.Close();
        return bug;
    }
}