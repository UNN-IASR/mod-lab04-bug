using Stateless;

namespace BugPro;

/// <summary>
/// Состояния бага в системе отслеживания задач
/// </summary>
public enum State
{
    Open,
    Assigned,
    InProgress,
    Fixed,
    Verified,
    Closed,
    Rejected
}

/// <summary>
/// Триггеры (события), вызывающие переходы между состояниями
/// </summary>
public enum Trigger
{
    Assign,       // Назначить исполнителя
    StartWork,    // Начать работу
    Fix,          // Исправить баг
    Verify,       // Подтвердить исправление
    Close,        // Закрыть баг
    Reopen,       // Переоткрыть баг
    Reject        // Отклонить баг
}

/// <summary>
/// Класс Bug описывает жизненный цикл бага как конечный автомат (WorkFlow)
/// с помощью библиотеки Stateless.
/// 
/// Граф переходов:
///   Open      --[Assign]-->   Assigned
///   Open      --[Reject]-->   Rejected
///   Assigned  --[StartWork]--> InProgress
///   Assigned  --[Reject]-->   Rejected
///   InProgress --[Fix]-->     Fixed
///   Fixed     --[Verify]-->   Verified
///   Fixed     --[Reopen]-->   InProgress
///   Verified  --[Close]-->    Closed
///   Verified  --[Reopen]-->   InProgress
///   Closed    --[Reopen]-->   Open
///   Rejected  --[Reopen]-->   Open
/// </summary>
public class Bug
{
    private readonly StateMachine<State, Trigger> _machine;
    private readonly string _title;

    public State CurrentState => _machine.State;
    public string Title => _title;

    public Bug(string title, State initialState = State.Open)
    {
        _title = title;
        _machine = new StateMachine<State, Trigger>(initialState);
        ConfigureStateMachine();
    }

    private void ConfigureStateMachine()
    {
        _machine.Configure(State.Open)
            .Permit(Trigger.Assign, State.Assigned)
            .Permit(Trigger.Reject, State.Rejected)
            .OnEntry(() => Console.WriteLine($"[{_title}] Баг открыт."));

        _machine.Configure(State.Assigned)
            .Permit(Trigger.StartWork, State.InProgress)
            .Permit(Trigger.Reject, State.Rejected)
            .OnEntry(() => Console.WriteLine($"[{_title}] Баг назначен исполнителю."));

        _machine.Configure(State.InProgress)
            .Permit(Trigger.Fix, State.Fixed)
            .OnEntry(() => Console.WriteLine($"[{_title}] Баг в работе."));

        _machine.Configure(State.Fixed)
            .Permit(Trigger.Verify, State.Verified)
            .Permit(Trigger.Reopen, State.InProgress)
            .OnEntry(() => Console.WriteLine($"[{_title}] Баг исправлен, ожидает проверки."));

        _machine.Configure(State.Verified)
            .Permit(Trigger.Close, State.Closed)
            .Permit(Trigger.Reopen, State.InProgress)
            .OnEntry(() => Console.WriteLine($"[{_title}] Исправление подтверждено."));

        _machine.Configure(State.Closed)
            .Permit(Trigger.Reopen, State.Open)
            .OnEntry(() => Console.WriteLine($"[{_title}] Баг закрыт."));

        _machine.Configure(State.Rejected)
            .Permit(Trigger.Reopen, State.Open)
            .OnEntry(() => Console.WriteLine($"[{_title}] Баг отклонён."));
    }

    public void Assign()    => _machine.Fire(Trigger.Assign);
    public void StartWork() => _machine.Fire(Trigger.StartWork);
    public void Fix()       => _machine.Fire(Trigger.Fix);
    public void Verify()    => _machine.Fire(Trigger.Verify);
    public void Close()     => _machine.Fire(Trigger.Close);
    public void Reopen()    => _machine.Fire(Trigger.Reopen);
    public void Reject()    => _machine.Fire(Trigger.Reject);

    public bool CanFire(Trigger trigger) => _machine.CanFire(trigger);

    public IEnumerable<Trigger> PermittedTriggers => _machine.GetPermittedTriggers();

    public override string ToString() =>
        $"Bug '{_title}': состояние = {CurrentState}";
}

/// <summary>
/// Точка входа — демонстрация работы автомата
/// </summary>
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Демонстрация WorkFlow бага ===\n");

        // Полный жизненный цикл: Open -> Assigned -> InProgress -> Fixed -> Verified -> Closed
        var bug1 = new Bug("BUG-001: Ошибка при входе");
        Console.WriteLine(bug1);
        bug1.Assign();
        bug1.StartWork();
        bug1.Fix();
        bug1.Verify();
        bug1.Close();
        Console.WriteLine(bug1);

        Console.WriteLine();

        // Сценарий с переоткрытием
        var bug2 = new Bug("BUG-002: Падение при загрузке файла");
        Console.WriteLine(bug2);
        bug2.Assign();
        bug2.StartWork();
        bug2.Fix();
        bug2.Verify();
        bug2.Reopen();  // Верификатор нашёл проблему — возврат в работу
        bug2.Fix();
        bug2.Verify();
        bug2.Close();
        Console.WriteLine(bug2);

        Console.WriteLine();

        // Сценарий с отклонением
        var bug3 = new Bug("BUG-003: Неверное поведение кнопки");
        Console.WriteLine(bug3);
        bug3.Reject();
        Console.WriteLine(bug3);
        bug3.Reopen();  // Пересмотрели — всё же баг
        bug3.Assign();
        bug3.StartWork();
        bug3.Fix();
        bug3.Verify();
        bug3.Close();
        Console.WriteLine(bug3);

        Console.WriteLine();
        Console.WriteLine("=== Разрешённые переходы для нового бага ===");
        var bug4 = new Bug("BUG-004");
        foreach (var t in bug4.PermittedTriggers)
            Console.WriteLine($"  -> {t}");
    }
}
