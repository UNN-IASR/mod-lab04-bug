using Stateless;

namespace BugPro;

public class Bug
{
    public enum State
    {
        New,
        Triaged,
        Fixing,
        ReadyForVerification,
        Returned,
        Closed,
        Reopened
    }

    public enum Trigger
    {
        StartTriage,
        StartFix,
        Resolve,
        Return,
        Close,
        Reopen
    }

    private readonly StateMachine<State, Trigger> _machine;
    private readonly List<string> _history = new();

    public Bug()
    {
        _machine = new StateMachine<State, Trigger>(State.New);
        Configure();
    }

    public State CurrentState => _machine.State;

    public IReadOnlyList<string> History => _history.AsReadOnly();

    private void Configure()
    {
        _machine.Configure(State.New)
            .Permit(Trigger.StartTriage, State.Triaged)
            .OnEntry(() => AddHistory("Создан новый дефект."));

        _machine.Configure(State.Triaged)
            .OnEntry(() => AddHistory("Продуктовая команда выполняет разбор дефектов."))
            .Permit(Trigger.StartFix, State.Fixing)
            .Permit(Trigger.Return, State.Returned);

        _machine.Configure(State.Fixing)
            .OnEntry(() => AddHistory("Разработчик выполняет исправление."))
            .Permit(Trigger.Resolve, State.ReadyForVerification)
            .Permit(Trigger.Return, State.Returned);

        _machine.Configure(State.ReadyForVerification)
            .OnEntry(() => AddHistory("Тестировщик проверяет: проблема решена?"))
            .Permit(Trigger.Close, State.Closed)
            .Permit(Trigger.Return, State.Returned);

        _machine.Configure(State.Returned)
            .OnEntry(() => AddHistory("Дефект возвращён на разбор."))
            .Permit(Trigger.StartTriage, State.Triaged);

        _machine.Configure(State.Closed)
            .OnEntry(() => AddHistory("Дефект закрыт."))
            .Permit(Trigger.Reopen, State.Reopened);

        _machine.Configure(State.Reopened)
            .OnEntry(() => AddHistory("Дефект переоткрыт."))
            .Permit(Trigger.StartTriage, State.Triaged);
    }

    public void Create() =>
        Fire(Trigger.StartTriage, "Новый дефект отправлен на разбор.");

    public void SendToFix() =>
        Fire(Trigger.StartFix, "Дефект передан в исправление.");

    public void ReturnToTriage(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Нужно указать причину возврата.", nameof(reason));

        Fire(Trigger.Return, $"Возврат: {reason}.");
    }

    public void MarkFixed() =>
        Fire(Trigger.Resolve, "Исправление выполнено, ожидается проверка.");

    public void Close() =>
        Fire(Trigger.Close, "Проблема подтверждена как решённая.");

    public void Reopen(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Нужно указать причину переоткрытия.", nameof(reason));

        Fire(Trigger.Reopen, $"Переоткрытие: {reason}.");
    }

    private void Fire(Trigger trigger, string message)
    {
        _machine.Fire(trigger);
        AddHistory(message);
    }

    private void AddHistory(string message)
    {
        _history.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
    }
}

internal static class Program
{
    private static void Main()
    {
        var bug = new Bug();

        Console.WriteLine("Демонстрация workflow для бага");
        Console.WriteLine($"Текущее состояние: {bug.CurrentState}");

        bug.Create();
        bug.SendToFix();
        bug.MarkFixed();
        bug.Close();

        Console.WriteLine($"Итоговое состояние: {bug.CurrentState}");
        Console.WriteLine();
        Console.WriteLine("История переходов:");

        foreach (var item in bug.History)
        {
            Console.WriteLine(item);
        }
    }
}