using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;
using Stateless;
using System.Reflection.Metadata;

namespace BugTests;

[TestClass]
public sealed class UnitTest1
{
    private StateMachine<Bag.State, Bag.Action> _bag = null!;
    [TestInitialize]
    public void Setup()
    {
        _bag = new StateMachine<Bag.State, Bag.Action>(Bag.State.Added);
        HandleNewBag(_bag);
    }

    static void HandleNewBag(StateMachine<Bag.State, Bag.Action> bag)
        {
            bag.Configure(Bag.State.Added)
                .Permit(Bag.Action.Analyze, Bag.State.Analyzing);
            
            bag.Configure(Bag.State.Analyzing)
                .Permit(Bag.Action.Delay, Bag.State.Delayed)
                .Permit(Bag.Action.Fix, Bag.State.Fixing)
                .Permit(Bag.Action.ImportanceCheck, Bag.State.ImportanceRating)
                .Ignore(Bag.Action.Analyze)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Analyzing..."))
                .OnExit(() => Console.WriteLine("Analyzing done."));

            bag.Configure(Bag.State.Delayed)
                .Permit(Bag.Action.Analyze, Bag.State.Analyzing)
                .Permit(Bag.Action.Fix, Bag.State.Fixing)
                .Ignore(Bag.Action.Delay)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Delayed..."))
                .OnExit(() => Console.WriteLine("Delayed done."));

            bag.Configure(Bag.State.Fixing)
                .Permit(Bag.Action.Delay, Bag.State.Delayed)
                .Permit(Bag.Action.ImportanceCheck, Bag.State.ImportanceRating)
                .Permit(Bag.Action.FixCheck, Bag.State.FixRating)
                .Ignore(Bag.Action.Fix)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Fixing..."))
                .OnExit(() => Console.WriteLine("Fixing done."));
            
            bag.Configure(Bag.State.FixRating)
                .Permit(Bag.Action.Close, Bag.State.Closed)
                .Permit(Bag.Action.Restart, Bag.State.Restarting)
                .Ignore(Bag.Action.FixCheck)
                .OnEntry(() => Console.WriteLine("Fixing rating..."))
                .OnExit(() => Console.WriteLine("Fixing rating done."));
            
            bag.Configure(Bag.State.ImportanceRating)
                .Permit(Bag.Action.Close, Bag.State.Closed)
                .Permit(Bag.Action.Restart, Bag.State.Restarting)
                .Ignore(Bag.Action.ImportanceCheck)
                .OnEntry(() => Console.WriteLine("Importance rating..."))
                .OnExit(() => Console.WriteLine("Importance rating done."));
            
            bag.Configure(Bag.State.Closed)
                .Permit(Bag.Action.Restart, Bag.State.Restarting)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Closed..."))
                .OnExit(() => Console.WriteLine("Project reopened."));
            
            bag.Configure(Bag.State.Restarting)
                .Permit(Bag.Action.Analyze, Bag.State.Analyzing)
                .Ignore(Bag.Action.Restart)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Restarting..."))
                .OnExit(() => Console.WriteLine("Restarting done."));
        }  
    
    [TestMethod]
    public void TestMethod1()
    {
        _bag.Fire(Bag.Action.Analyze);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
    }
    
    [TestMethod]
    public void TestMethod2()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() 
        => _bag.Fire(Bag.Action.Fix));
    }    

    [TestMethod]
    public void TestMethod3()
    {
        _bag.Fire(Bag.Action.Analyze);
        _bag.Fire(Bag.Action.Delay);
        Assert.AreEqual(Bag.State.Delayed, _bag.State);
        Assert.ThrowsExactly<InvalidOperationException>(() 
        => _bag.Fire(Bag.Action.FixCheck));
    }

    [TestMethod]
    public void TestMethod4()
    {
        _bag.Fire(Bag.Action.Analyze);
        _bag.Fire(Bag.Action.Analyze);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
    }

    [TestMethod]
    public void TestMethod5()
    {
        _bag.Fire(Bag.Action.Analyze);
        _bag.Fire(Bag.Action.Close);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
    }

    [TestMethod]
    public void TestMethod6()
    {
        _bag.Fire(Bag.Action.Analyze);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
        _bag.Fire(Bag.Action.Delay);
        Assert.AreEqual(Bag.State.Delayed, _bag.State);
        _bag.Fire(Bag.Action.Fix);
        Assert.AreEqual(Bag.State.Fixing, _bag.State);
        _bag.Fire(Bag.Action.FixCheck);
        Assert.AreEqual(Bag.State.FixRating, _bag.State);
        _bag.Fire(Bag.Action.Close);
        Assert.AreEqual(Bag.State.Closed, _bag.State);
    }

    [TestMethod]
    public void TestMethod7()
    {
        _bag.Fire(Bag.Action.Analyze);
        _bag.Fire(Bag.Action.Delay);
        _bag.Fire(Bag.Action.Fix);
        _bag.Fire(Bag.Action.ImportanceCheck);
        _bag.Fire(Bag.Action.Close);
        _bag.Fire(Bag.Action.Restart);
        _bag.Fire(Bag.Action.Analyze);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
    }

    [TestMethod]
    public void TestMethod8()
    {
        Assert.AreEqual(Bag.State.Added, _bag.State);
    }

    [TestMethod]
    public void TestMethod9()
    {
        _bag.Fire(Bag.Action.Analyze);
        Assert.ThrowsExactly<InvalidOperationException>(()
        => _bag.Fire(Bag.Action.FixCheck));
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
        _bag.Fire(Bag.Action.Delay);
        Assert.AreEqual(Bag.State.Delayed, _bag.State);
    }

    [TestMethod]
    public void TestMethod10()
    {
        _bag.Fire(Bag.Action.Analyze);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
        _bag.Fire(Bag.Action.Analyze);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
        _bag.Fire(Bag.Action.Analyze);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
        _bag.Fire(Bag.Action.Analyze);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
        _bag.Fire(Bag.Action.Fix);
        Assert.AreEqual(Bag.State.Fixing, _bag.State);
    }

    [TestMethod]
    public void TestMethod11()
    {
        Assert.AreEqual(Bag.State.Added, _bag.State);
        Assert.ThrowsExactly<InvalidOperationException>(()
        => _bag.Fire(Bag.Action.Fix));
        Assert.AreEqual(Bag.State.Added, _bag.State);
        _bag.Fire(Bag.Action.Analyze);
        Assert.AreEqual(Bag.State.Analyzing, _bag.State);
    }
}
