// Copyright 2022 GHA Test Team
using Stateless;

public enum State
{
  Open,
  Triage,
  Fixing,
  Resolved,
  Closed,
  Reopened
}

public enum Trigger
{
  NewBug,
  Triage,
  NeedsMoreInfo,
  NotABug,
  NotReproducible,
  Duplicate,
  WontFix,
  Fix,
  Verify,
  VerifyFail,
  Close,
  Reopen
}

public class Bug
{
  private readonly StateMachine<State, Trigger> _machine;

  public State CurrentState => _machine.State;

  public Bug()
  {
    _machine = new StateMachine<State, Trigger>(State.Open);

    _machine.Configure(State.Open)
      .Permit(Trigger.Triage, State.Triage);

    _machine.Configure(State.Triage)
      .Permit(Trigger.Fix, State.Fixing)
      .Permit(Trigger.NeedsMoreInfo, State.Open)
      .Permit(Trigger.NotABug, State.Closed)
      .Permit(Trigger.NotReproducible, State.Closed)
      .Permit(Trigger.Duplicate, State.Closed)
      .Permit(Trigger.WontFix, State.Closed);

    _machine.Configure(State.Fixing)
      .Permit(Trigger.Verify, State.Resolved)
      .Permit(Trigger.Reopen, State.Triage);

    _machine.Configure(State.Resolved)
      .Permit(Trigger.Close, State.Closed)
      .Permit(Trigger.VerifyFail, State.Reopened);

    _machine.Configure(State.Reopened)
      .Permit(Trigger.Triage, State.Triage)
      .Permit(Trigger.Close, State.Closed);

    _machine.Configure(State.Closed)
      .Permit(Trigger.Reopen, State.Reopened);
  }

  public void Assign() => _machine.Fire(Trigger.Triage);
  public void NeedsMoreInfo() => _machine.Fire(Trigger.NeedsMoreInfo);
  public void NotABug() => _machine.Fire(Trigger.NotABug);
  public void NotReproducible() => _machine.Fire(Trigger.NotReproducible);
  public void Duplicate() => _machine.Fire(Trigger.Duplicate);
  public void WontFix() => _machine.Fire(Trigger.WontFix);
  public void StartFix() => _machine.Fire(Trigger.Fix);
  public void Verify() => _machine.Fire(Trigger.Verify);
  public void VerifyFail() => _machine.Fire(Trigger.VerifyFail);
  public void Close() => _machine.Fire(Trigger.Close);
  public void Reopen() => _machine.Fire(Trigger.Reopen);
}

class Program
{
  static void Main()
  {
    Console.WriteLine("=== Bug Workflow Demo ===\n");

    Console.WriteLine("-- Сценарий 1: Успешное исправление --");
    var bug1 = new Bug();
    Console.WriteLine($"Создан баг: {bug1.CurrentState}");
    bug1.Assign();
    Console.WriteLine($"После Triage: {bug1.CurrentState}");
    bug1.StartFix();
    Console.WriteLine($"После Fix: {bug1.CurrentState}");
    bug1.Verify();
    Console.WriteLine($"После Verify: {bug1.CurrentState}");
    bug1.Close();
    Console.WriteLine($"После Close: {bug1.CurrentState}");

    Console.WriteLine("\n-- Сценарий 2: Не дефект --");
    var bug2 = new Bug();
    bug2.Assign();
    bug2.NotABug();
    Console.WriteLine($"Итог: {bug2.CurrentState}");

    Console.WriteLine("\n-- Сценарий 3: Переоткрытие --");
    var bug3 = new Bug();
    bug3.Assign();
    bug3.StartFix();
    bug3.Verify();
    bug3.VerifyFail();
    Console.WriteLine($"После VerifyFail: {bug3.CurrentState}");
    bug3.Assign();
    bug3.StartFix();
    bug3.Verify();
    bug3.Close();
    Console.WriteLine($"Итог: {bug3.CurrentState}");

    Console.WriteLine("\n-- Сценарий 4: Нужно больше информации --");
    var bug4 = new Bug();
    bug4.Assign();
    bug4.NeedsMoreInfo();
    Console.WriteLine($"После NeedsMoreInfo: {bug4.CurrentState}");
  }
}
