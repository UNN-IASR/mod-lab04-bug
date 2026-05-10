using System;

namespace BugPro
{
    public enum BugState
    {
        New,
        Triage,
        Fixing,
        Closed
    }

    public class Bug
    {
        public BugState CurrentState { get; private set; }

        public Bug()
        {
            CurrentState = BugState.New;
        }

        public void StartTriage()
        {
            if (CurrentState == BugState.New || CurrentState == BugState.Fixing || CurrentState == BugState.Closed)
            {
                CurrentState = BugState.Triage;
            }
            else throw new InvalidOperationException("Невозможно начать разбор из текущего состояния.");
        }

        public void AssignToDeveloper()
        {
            if (CurrentState == BugState.Triage) CurrentState = BugState.Fixing;
            else throw new InvalidOperationException("Баг должен быть на стадии разбора.");
        }

        public void Reject()
        {
            if (CurrentState == BugState.Triage) CurrentState = BugState.Closed;
            else throw new InvalidOperationException("Отклонить можно только на этапе разбора.");
        }

        public void Resolve()
        {
            if (CurrentState == BugState.Fixing) CurrentState = BugState.Closed;
            else throw new InvalidOperationException("Закрыть с решением можно только из стадии исправления.");
        }

        public void ReturnToTriage()
        {
            if (CurrentState == BugState.Fixing) CurrentState = BugState.Triage;
            else throw new InvalidOperationException("Возврат возможен только со стадии исправления.");
        }

        public void Reopen()
        {
            if (CurrentState == BugState.Closed) CurrentState = BugState.Triage;
            else throw new InvalidOperationException("Переоткрыть можно только закрытый баг.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Bug myBug = new Bug();
            Console.WriteLine($"Создан баг. Текущее состояние: {myBug.CurrentState}");

            myBug.StartTriage();
            Console.WriteLine($"Начат разбор. Текущее состояние: {myBug.CurrentState}");

            myBug.AssignToDeveloper();
            Console.WriteLine($"Взят в работу. Текущее состояние: {myBug.CurrentState}");

            myBug.Resolve();
            Console.WriteLine($"Исправлен и закрыт. Текущее состояние: {myBug.CurrentState}");

            Console.ReadLine();
        }
    }
}