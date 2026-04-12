using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Test_Initial_State()
    {
        var bug = new Bug();
        Assert.AreEqual(State.New, bug.GetState());
    }

    [TestMethod]
    public void Test_Triage()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        Assert.AreEqual(State.Triage, bug.GetState());
    }

    [TestMethod]
    public void Test_AssignFix()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        bug.Fire(Trigger.AssignFix);
        Assert.AreEqual(State.Fixing, bug.GetState());
    }

    [TestMethod]
    public void Test_Testing()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        bug.Fire(Trigger.AssignFix);
        bug.Fire(Trigger.Test);
        Assert.AreEqual(State.Testing, bug.GetState());
    }

    [TestMethod]
    public void Test_Close()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        bug.Fire(Trigger.AssignFix);
        bug.Fire(Trigger.Test);
        bug.Fire(Trigger.Close);
        Assert.AreEqual(State.Closed, bug.GetState());
    }

    [TestMethod]
    public void Test_Reject()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        bug.Fire(Trigger.Reject);
        Assert.AreEqual(State.Rejected, bug.GetState());
    }

    [TestMethod]
    public void Test_Reopen_From_Closed()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        bug.Fire(Trigger.AssignFix);
        bug.Fire(Trigger.Test);
        bug.Fire(Trigger.Close);
        bug.Fire(Trigger.Reopen);
        Assert.AreEqual(State.Fixing, bug.GetState());
    }

    [TestMethod]
    public void Test_Reopen_From_Rejected()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        bug.Fire(Trigger.Reject);
        bug.Fire(Trigger.Reopen);
        Assert.AreEqual(State.Triage, bug.GetState());
    }

    [TestMethod]
    public void Test_Full_Flow()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        bug.Fire(Trigger.AssignFix);
        bug.Fire(Trigger.Test);
        bug.Fire(Trigger.Close);
        Assert.AreEqual(State.Closed, bug.GetState());
    }

    [TestMethod]
    public void Test_Reopen_From_Testing()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        bug.Fire(Trigger.AssignFix);
        bug.Fire(Trigger.Test);
        bug.Fire(Trigger.Reopen);
        Assert.AreEqual(State.Fixing, bug.GetState());
    }

    [TestMethod]
    public void Test_Multiple_Reopen()
    {
        var bug = new Bug();
        bug.Fire(Trigger.Triage);
        bug.Fire(Trigger.AssignFix);
        bug.Fire(Trigger.Test);
        bug.Fire(Trigger.Close);
        bug.Fire(Trigger.Reopen);
        bug.Fire(Trigger.Test);
        Assert.AreEqual(State.Testing, bug.GetState());
    }
}