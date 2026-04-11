using Stateless;

namespace BugPro;

public enum BugState
{
    New,
    Triage,
    Deferred,
    NeedInfo,
    Rejected,
    NotReproducible,
    Fix,
    Resolved,
    Closed,
    Reopen
}

public enum BugTrigger
{
    Submit,
    Defer,
    RequestInfo,
    Reject,
    MarkNotRepro,
    Reproduced,
    NotReproduced,
    StartFix,
    ProblemSolved,
    ProblemNotSolved,
    Close,
    Reopen
}

public class Bug
{
    private readonly StateMachine<BugState, BugTrigger> _machine;
    public string Title { get; }
    public BugState State => _machine.State;

    public Bug(string title)
    {
        Title = title;
        _machine = new StateMachine<BugState, BugTrigger>(BugState.New);

        _machine.Configure(BugState.New)
            .Permit(BugTrigger.Submit, BugState.Triage)
            .OnEntry(() => Log("Новый дефект создан"));

        _machine.Configure(BugState.Triage)
            .Permit(BugTrigger.Defer, BugState.Deferred)
            .Permit(BugTrigger.RequestInfo, BugState.NeedInfo)
            .Permit(BugTrigger.Reject, BugState.Rejected)
            .Permit(BugTrigger.MarkNotRepro, BugState.NotReproducible)
            .Permit(BugTrigger.StartFix, BugState.Fix)
            .OnEntry(() => Log("Разбор дефекта"));

        _machine.Configure(BugState.Deferred)
            .Permit(BugTrigger.Submit, BugState.Triage)
            .OnEntry(() => Log("Отложен"));

        _machine.Configure(BugState.NeedInfo)
            .Permit(BugTrigger.Submit, BugState.Triage)
            .OnEntry(() => Log("Ожидание информации"));

        _machine.Configure(BugState.Rejected)
            .Permit(BugTrigger.Close, BugState.Closed)
            .Permit(BugTrigger.Submit, BugState.Triage)
            .OnEntry(() => Log("Отклонён"));

        _machine.Configure(BugState.NotReproducible)
            .Permit(BugTrigger.Reproduced, BugState.Resolved)
            .Permit(BugTrigger.NotReproduced, BugState.Reopen)
            .OnEntry(() => Log("Не воспроизводимо"));

        _machine.Configure(BugState.Fix)
            .Permit(BugTrigger.ProblemSolved, BugState.Resolved)
            .Permit(BugTrigger.Defer, BugState.Deferred)
            .OnEntry(() => Log("Исправление"));

        _machine.Configure(BugState.Resolved)
            .Permit(BugTrigger.Close, BugState.Closed)
            .Permit(BugTrigger.Reopen, BugState.Reopen)
            .OnEntry(() => Log("Проблема решена?"));

        _machine.Configure(BugState.Closed)
            .Permit(BugTrigger.Reopen, BugState.Reopen)
            .OnEntry(() => Log("Закрыт"));

        _machine.Configure(BugState.Reopen)
            .Permit(BugTrigger.Submit, BugState.Triage)
            .OnEntry(() => Log("Переоткрыт"));
    }

    private void Log(string message) =>
        Console.WriteLine($"[{Title}] {message}");

    public void Submit()           => _machine.Fire(BugTrigger.Submit);
    public void Defer()            => _machine.Fire(BugTrigger.Defer);
    public void RequestInfo()      => _machine.Fire(BugTrigger.RequestInfo);
    public void Reject()           => _machine.Fire(BugTrigger.Reject);
    public void MarkNotRepro()     => _machine.Fire(BugTrigger.MarkNotRepro);
    public void Reproduced()       => _machine.Fire(BugTrigger.Reproduced);
    public void NotReproduced()    => _machine.Fire(BugTrigger.NotReproduced);
    public void StartFix()         => _machine.Fire(BugTrigger.StartFix);
    public void ProblemSolved()    => _machine.Fire(BugTrigger.ProblemSolved);
    public void ProblemNotSolved() => _machine.Fire(BugTrigger.ProblemNotSolved);
    public void Close()            => _machine.Fire(BugTrigger.Close);
    public void ReopenBug()        => _machine.Fire(BugTrigger.Reopen);

    public bool CanFire(BugTrigger trigger) => _machine.CanFire(trigger);
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Bug Workflow Demo ===\n");

        var bug1 = new Bug("NPE в модуле авторизации");
        bug1.Submit();
        bug1.StartFix();
        bug1.ProblemSolved();
        bug1.Close();
        Console.WriteLine($"Итог: {bug1.State}\n");

        var bug2 = new Bug("Утечка памяти в кэше");
        bug2.Submit();
        bug2.Defer();
        bug2.Submit();
        bug2.StartFix();
        bug2.ProblemSolved();
        bug2.Close();
        Console.WriteLine($"Итог: {bug2.State}\n");

        var bug3 = new Bug("Зависание на старте");
        bug3.Submit();
        bug3.MarkNotRepro();
        bug3.Reproduced();
        bug3.Close();
        Console.WriteLine($"Итог: {bug3.State}\n");

        var bug4 = new Bug("Случайный краш");
        bug4.Submit();
        bug4.MarkNotRepro();
        bug4.NotReproduced();
        bug4.Submit();
        bug4.StartFix();
        bug4.ProblemSolved();
        bug4.Close();
        Console.WriteLine($"Итог: {bug4.State}\n");

        var bug5 = new Bug("Кнопка неправильного цвета");
        bug5.Submit();
        bug5.Reject();
        bug5.Close();
        Console.WriteLine($"Итог: {bug5.State}\n");

        var bug6 = new Bug("Ошибка при определённых условиях");
        bug6.Submit();
        bug6.RequestInfo();
        bug6.Submit();
        bug6.StartFix();
        bug6.ProblemSolved();
        bug6.Close();
        Console.WriteLine($"Итог: {bug6.State}");
    }
}
