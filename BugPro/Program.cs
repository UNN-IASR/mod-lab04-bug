using Stateless;

namespace BugPro;

public enum BugState
{
    NewDefect,
    DefectAnalysis,
    NoTimeNow,
    SeparateSolution,
    OtherProductProblem,
    NeedMoreInfo,
    Fixing,
    ActionTester,
    ProductTeam,
    Developer,
    NotFix,
    Duplicate,
    NotReproducible,
    ProblemResolvedQuestion,
    Closing,
    Reopening
}

public enum BugTrigger
{
    AssignToAnalysis,
    DeferNoTime,
    RequestSeparateSolution,
    MarkAsOtherProduct,
    RequestMoreInfo,
    StartFixing,
    AssignToTester,
    AssignToProductTeam,
    AssignToDeveloper,
    MarkAsNotFix,
    MarkAsDuplicate,
    MarkAsNotReproducible,
    MarkAsResolved,
    Close,
    Reopen
}

public class Bug
{
    private readonly StateMachine<BugState, BugTrigger> _machine;
    private BugState _state;

    public BugState State => _state;

    public Bug()
    {
        _machine = new StateMachine<BugState, BugTrigger>(() => _state, s => _state = s);

        _machine.Configure(BugState.NewDefect)
            .Permit(BugTrigger.AssignToAnalysis, BugState.DefectAnalysis);

        _machine.Configure(BugState.DefectAnalysis)
            .Permit(BugTrigger.DeferNoTime, BugState.NoTimeNow)
            .Permit(BugTrigger.RequestSeparateSolution, BugState.SeparateSolution)
            .Permit(BugTrigger.MarkAsOtherProduct, BugState.OtherProductProblem)
            .Permit(BugTrigger.RequestMoreInfo, BugState.NeedMoreInfo)
            .Permit(BugTrigger.StartFixing, BugState.Fixing);

        _machine.Configure(BugState.NoTimeNow)
            .Permit(BugTrigger.AssignToAnalysis, BugState.DefectAnalysis);

        _machine.Configure(BugState.SeparateSolution)
            .Permit(BugTrigger.AssignToAnalysis, BugState.DefectAnalysis);

        _machine.Configure(BugState.OtherProductProblem)
            .Permit(BugTrigger.AssignToAnalysis, BugState.DefectAnalysis);

        _machine.Configure(BugState.NeedMoreInfo)
            .Permit(BugTrigger.AssignToAnalysis, BugState.DefectAnalysis);

        _machine.Configure(BugState.Fixing)
            .Permit(BugTrigger.AssignToTester, BugState.ActionTester)
            .Permit(BugTrigger.AssignToProductTeam, BugState.ProductTeam)
            .Permit(BugTrigger.AssignToDeveloper, BugState.Developer)
            .Permit(BugTrigger.MarkAsNotFix, BugState.NotFix)
            .Permit(BugTrigger.MarkAsDuplicate, BugState.Duplicate)
            .Permit(BugTrigger.MarkAsNotReproducible, BugState.NotReproducible)
            .Permit(BugTrigger.MarkAsResolved, BugState.ProblemResolvedQuestion);

        _machine.Configure(BugState.ActionTester)
            .Permit(BugTrigger.StartFixing, BugState.Fixing);
        _machine.Configure(BugState.ProductTeam)
            .Permit(BugTrigger.StartFixing, BugState.Fixing);
        _machine.Configure(BugState.Developer)
            .Permit(BugTrigger.StartFixing, BugState.Fixing);

        _machine.Configure(BugState.NotFix)
            .Permit(BugTrigger.Close, BugState.Closing);
        _machine.Configure(BugState.Duplicate)
            .Permit(BugTrigger.Close, BugState.Closing);
        _machine.Configure(BugState.NotReproducible)
            .Permit(BugTrigger.Close, BugState.Closing);

        _machine.Configure(BugState.ProblemResolvedQuestion)
            .Permit(BugTrigger.Close, BugState.Closing)
            .Permit(BugTrigger.Reopen, BugState.Reopening);

        _machine.Configure(BugState.Closing)
            .Permit(BugTrigger.Reopen, BugState.Reopening);

        _machine.Configure(BugState.Reopening)
            .Permit(BugTrigger.AssignToAnalysis, BugState.DefectAnalysis);
    }

    public void AssignToAnalysis() => _machine.Fire(BugTrigger.AssignToAnalysis);
    public void DeferNoTime() => _machine.Fire(BugTrigger.DeferNoTime);
    public void RequestSeparateSolution() => _machine.Fire(BugTrigger.RequestSeparateSolution);
    public void MarkAsOtherProduct() => _machine.Fire(BugTrigger.MarkAsOtherProduct);
    public void RequestMoreInfo() => _machine.Fire(BugTrigger.RequestMoreInfo);
    public void StartFixing() => _machine.Fire(BugTrigger.StartFixing);
    public void AssignToTester() => _machine.Fire(BugTrigger.AssignToTester);
    public void AssignToProductTeam() => _machine.Fire(BugTrigger.AssignToProductTeam);
    public void AssignToDeveloper() => _machine.Fire(BugTrigger.AssignToDeveloper);
    public void MarkAsNotFix() => _machine.Fire(BugTrigger.MarkAsNotFix);
    public void MarkAsDuplicate() => _machine.Fire(BugTrigger.MarkAsDuplicate);
    public void MarkAsNotReproducible() => _machine.Fire(BugTrigger.MarkAsNotReproducible);
    public void MarkAsResolved() => _machine.Fire(BugTrigger.MarkAsResolved);
    public void Close() => _machine.Fire(BugTrigger.Close);
    public void Reopen() => _machine.Fire(BugTrigger.Reopen);
}

public class Program
{
    public static void Main()
    {
        var bug = new Bug();
        Console.WriteLine($"Начальное состояние: {bug.State}");

        bug.AssignToAnalysis();
        Console.WriteLine($"После взятия в разбор: {bug.State}");

        bug.StartFixing();
        Console.WriteLine($"Начато исправление: {bug.State}");

        bug.AssignToTester();
        Console.WriteLine($"Передано тестировщику: {bug.State}");

        bug.StartFixing();
        Console.WriteLine($"Вернулось на исправление: {bug.State}");

        bug.MarkAsResolved();
        Console.WriteLine($"Проблема решена? - {bug.State}");

        bug.Close();
        Console.WriteLine($"Закрытие: {bug.State}");

        Console.WriteLine("Рабочий процесс завершён.");
    }
}