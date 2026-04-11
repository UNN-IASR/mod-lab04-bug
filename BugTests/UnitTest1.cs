namespace BugTests;
#warning version
[TestClass]
public class UnitTest1
{
    [TestMethod]
    public void TestMethod1()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        var state = bug.getState();
        Assert.AreEqual(Bug.State.Assigned, state);
    }

    [TestMethod]
    public void TestMethod2()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Assign();
        var state = bug.getState();
        Assert.AreEqual(Bug.State.Assigned, state);
    }

    [TestMethod]
    public void TestMethod3()
    {
        var bug = new Bug(Bug.State.Open);
        _ = Assert.Throws<InvalidOperationException>(bug.Close);
    }

    [TestMethod]
    public void TestMethod4()
    {
        var bug = new Bug(Bug.State.Open);
        _ = Assert.Throws<InvalidOperationException>(bug.Defer);
    }

    [TestMethod]
    public void TestMethod5()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Close();
        var state = bug.getState();
        Assert.AreEqual(Bug.State.Closed, state);
    }

    [TestMethod]
    public void TestMethod6()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Defer();
        var state = bug.getState();
        Assert.AreEqual(Bug.State.Defered, state);
    }

    [TestMethod]
    public void TestMethod7()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Close();
        bug.Assign();
        var state = bug.getState();
        Assert.AreEqual(Bug.State.Assigned, state);
    }

    [TestMethod]
    public void TestMethod8()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Close();
        _ = Assert.Throws<InvalidOperationException>(bug.Defer);
    }

    [TestMethod]
    public void TestMethod9()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Close();
        _ = Assert.Throws<InvalidOperationException>(bug.Close);
    }

    [TestMethod]
    public void TestMethod10()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Defer();
        var state = bug.getState();
        Assert.AreEqual(Bug.State.Defered, state);
    }

    [TestMethod]
    public void TestMethod11()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Defer();
        _ = Assert.Throws<InvalidOperationException>(bug.Defer);
    }

    [TestMethod]
    public void TestMethod12()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Defer();
        bug.Assign();
        var state = bug.getState();
        Assert.AreEqual(Bug.State.Assigned, state);
    }

    [TestMethod]
    public void TestMethod13()
    {
        var bug = new Bug(Bug.State.Open);
        bug.Assign();
        bug.Assign();
        bug.Defer();
        bug.Assign();
        var state = bug.getState();
        Assert.AreEqual(Bug.State.Assigned, state);
    }

    [TestMethod]
    public void TestMethod14()
    {
        var bug = new Bug(Bug.State.Open);
        _ = Assert.Throws<InvalidOperationException>(bug.Defer);     
    }
}