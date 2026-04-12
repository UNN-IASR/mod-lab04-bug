using Stateless;
public class Bug
{
    public enum State
    {
        NewBug,
        AnalysisBug,
        NotABug,
        FixBug,
        NeedMoreInfo,
        CannotReproduce,
        Resolved,
        Closed,
        Reopened,
        Returned
    }
    private enum Trigger
    {
        Create,
        Analyze,
        MarkNotABug,
        Fix,
        RequestMoreInfo,
        MarkCannotReproduce,
        Ok,
        NotOk,
        Close,
        Reopen
    }
    private StateMachine<State, Trigger> sm;
    public Bug(State state)
    {
        sm = new StateMachine<State, Trigger>(state);
        sm.Configure(State.NewBug)
            .Permit(Trigger.Create, State.AnalysisBug);
        sm.Configure(State.AnalysisBug)
            .Permit(Trigger.MarkNotABug, State.NotABug)
            .Permit(Trigger.Fix, State.FixBug)
            .Permit(Trigger.RequestMoreInfo, State.NeedMoreInfo);
        sm.Configure(State.NotABug)
            .Permit(Trigger.Close, State.Closed);
        sm.Configure(State.NeedMoreInfo)
            .Permit(Trigger.Analyze, State.AnalysisBug)
            .Permit(Trigger.Fix, State.FixBug);
        sm.Configure(State.FixBug)
            .Permit(Trigger.Fix, State.Resolved)
            .Permit(Trigger.RequestMoreInfo, State.NeedMoreInfo)
            .Permit(Trigger.MarkCannotReproduce, State.CannotReproduce);
        sm.Configure(State.CannotReproduce)
            .Permit(Trigger.Ok, State.Closed)
            .Permit(Trigger.NotOk, State.Returned);
        sm.Configure(State.Resolved)
            .Permit(Trigger.Ok, State.Closed)
            .Permit(Trigger.NotOk, State.Returned);
        sm.Configure(State.Reopened)
            .Permit(Trigger.Reopen, State.AnalysisBug);
        sm.Configure(State.Returned)
            .Permit(Trigger.Analyze, State.AnalysisBug);
        sm.Configure(State.Closed)
            .Permit(Trigger.Reopen, State.Reopened);
    }
    public void Create()
    {
        if (sm.CanFire(Trigger.Create))
        {
            sm.Fire(Trigger.Create);
            Console.WriteLine("Create");
        }
        else
        {
            Console.WriteLine($"It is impossible to <Create> in the state {sm.State}");
        }
    }
    public void Analyze()
    {
        if (sm.CanFire(Trigger.Analyze))
        {
            sm.Fire(Trigger.Analyze);
            Console.WriteLine("Analyze");
        }
        else
        {
            Console.WriteLine($"It is impossible to <Analyze> in the state {sm.State}");
        }
    }
    public void MarkNotABug()
    {
        if (sm.CanFire(Trigger.MarkNotABug))
        {
            sm.Fire(Trigger.MarkNotABug);
            Console.WriteLine("MarkNotABug");
        }
        else
        {
            Console.WriteLine($"It is impossible to <MarkNotABug> in the state {sm.State}");
        }
    }
    public void Fix()
    {
        if (sm.CanFire(Trigger.Fix))
        {
            sm.Fire(Trigger.Fix);
            Console.WriteLine("Fix");
        }
        else
        {
            Console.WriteLine($"It is impossible to <Fix> in the state {sm.State}");
        }
    }
    public void RequestMoreInfo()
    {
        if (sm.CanFire(Trigger.RequestMoreInfo))
        {
            sm.Fire(Trigger.RequestMoreInfo);
            Console.WriteLine("RequestMoreInfo");
        }
        else
        {
            Console.WriteLine($"It is impossible to <RequestMoreInfo> in the state {sm.State}");
        }
    }
    public void MarkCannotReproduce()
    {
        if (sm.CanFire(Trigger.MarkCannotReproduce))
        {
            sm.Fire(Trigger.MarkCannotReproduce);
            Console.WriteLine("MarkCannotReproduce");
        }
        else
        {
            Console.WriteLine($"It is impossible to <MarkCannotReproduce> in the state {sm.State}");
        }
    }
    public void Ok()
    {
        if (sm.CanFire(Trigger.Ok))
        {
            sm.Fire(Trigger.Ok);
            Console.WriteLine("Ok");
        }
        else
        {
            Console.WriteLine($"It is impossible to <Ok> in the state {sm.State}");
        }
    }
    public void NotOk()
    {
        if (sm.CanFire(Trigger.NotOk))
        {
            sm.Fire(Trigger.NotOk);
            Console.WriteLine("NotOk");
        }
        else
        {
            Console.WriteLine($"It is impossible to <NotOk> in the state {sm.State}");
        }
    }
    public void Close()
    {
        if (sm.CanFire(Trigger.Close))
        {
            sm.Fire(Trigger.Close);
            Console.WriteLine("Close");
        }
        else
        {
            Console.WriteLine($"It is impossible to <Close> in the state {sm.State}");
        }
    }
    public void Reopen()
    {
        if (sm.CanFire(Trigger.Reopen))
        {
            sm.Fire(Trigger.Reopen);
            Console.WriteLine("Reopen");
        }
        else
        {
            Console.WriteLine($"It is impossible to <Reopen> in the state {sm.State}");
        }
    }
    public State getState()
    {
        return sm.State;
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Example: ");
        Console.WriteLine();
        var bug = new Bug(Bug.State.NewBug);
        bug.Create();
        bug.RequestMoreInfo();
        bug.Fix();
        bug.MarkCannotReproduce();
        bug.Ok();
        bug.Reopen();
        bug.Reopen();
        Console.WriteLine($"\nFinal state: {bug.getState()}");
    }
}

