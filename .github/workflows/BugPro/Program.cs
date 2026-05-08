using Stateless;

namespace BugPro
{
    public enum State
    {
        New,                
        Triage,              
        NoTime,             
        SeparateSolution,    
        AnotherProduct,      
        NeedMoreInfo,       
        Fixing,              
        Verification,       
        Closed,              
        Reopened          
    }

    public enum Trigger
    {
        Analyze,
        NoTimeNow,
        NeedSeparateSolution,
        ProblemAnotherProduct,
        AskMoreInfo,
        StartFix,
        Verify,
        Accept,
        Reject,
        CloseAsNotDefect,
        CloseAsWontFix,
        CloseAsDuplicate,
        CloseAsNotReproducible,
        AssignToFix,
        Reopen
    }

    public class Bug
    {
        private readonly StateMachine<State, Trigger> _machine;
        private State _state;

        public State CurrentState => _machine.State;
        public string CloseReason { get; private set; } = string.Empty;

        public Bug()
        {
            _machine = new StateMachine<State, Trigger>(State.New);
            Configure();
        }

        private void Configure()
        {
            _machine.Configure(State.New)
                .Permit(Trigger.Analyze, State.Triage);

            _machine.Configure(State.Triage)
                .Permit(Trigger.NoTimeNow, State.NoTime)
                .Permit(Trigger.NeedSeparateSolution, State.SeparateSolution)
                .Permit(Trigger.ProblemAnotherProduct, State.AnotherProduct)
                .Permit(Trigger.AskMoreInfo, State.NeedMoreInfo)
                .Permit(Trigger.StartFix, State.Fixing);

            ConfigureClosingFrom(State.NoTime, Trigger.CloseAsWontFix, "WontFix - Нет времени");
            ConfigureClosingFrom(State.SeparateSolution, Trigger.CloseAsDuplicate, "Duplicate - Нужно отдельное решение");
            ConfigureClosingFrom(State.AnotherProduct, Trigger.CloseAsNotDefect, "NotDefect - Проблема другого продукта");
            ConfigureClosingFrom(State.NeedMoreInfo, Trigger.CloseAsNotReproducible, "NotReproducible - Нужно больше информации");

            _machine.Configure(State.Fixing)
                .Permit(Trigger.Verify, State.Verification);

            _machine.Configure(State.Verification)
                .Permit(Trigger.Accept, State.Closed)
                .Permit(Trigger.Reject, State.Reopened);

            _machine.Configure(State.Closed)
                .OnEntryFrom(Trigger.Accept, () => CloseReason = "Fixed - Исправлено успешно");

            _machine.Configure(State.Reopened)
                .Permit(Trigger.AssignToFix, State.Fixing);

            _machine.Configure(State.Closed)
                .Permit(Trigger.Reopen, State.Reopened);
        }

        private void ConfigureClosingFrom(State from, Trigger trigger, string reason)
        {
            _machine.Configure(from)
                .Permit(trigger, State.Closed);
            _machine.Configure(State.Closed)
                .OnEntryFrom(trigger, () => CloseReason = reason);
        }
        public void Analyze() => _machine.Fire(Trigger.Analyze);
        public void NoTimeNow() => _machine.Fire(Trigger.NoTimeNow);
        public void NeedSeparateSolution() => _machine.Fire(Trigger.NeedSeparateSolution);
        public void ProblemAnotherProduct() => _machine.Fire(Trigger.ProblemAnotherProduct);
        public void AskMoreInfo() => _machine.Fire(Trigger.AskMoreInfo);
        public void StartFix() => _machine.Fire(Trigger.StartFix);
        public void Verify() => _machine.Fire(Trigger.Verify);
        public void Accept() => _machine.Fire(Trigger.Accept);
        public void Reject() => _machine.Fire(Trigger.Reject);
        public void CloseAsNotDefect() => _machine.Fire(Trigger.CloseAsNotDefect);
        public void CloseAsWontFix() => _machine.Fire(Trigger.CloseAsWontFix);
        public void CloseAsDuplicate() => _machine.Fire(Trigger.CloseAsDuplicate);
        public void CloseAsNotReproducible() => _machine.Fire(Trigger.CloseAsNotReproducible);
        public void AssignToFix() => _machine.Fire(Trigger.AssignToFix);
        public void Reopen() => _machine.Fire(Trigger.Reopen);
        public static void Main()
        {
            var bug = new Bug();
            Console.WriteLine($"Начальное состояние: {bug.CurrentState}");

            bug.Analyze();
            Console.WriteLine($"После Analyze: {bug.CurrentState}");

            bug.StartFix();
            Console.WriteLine($"После StartFix: {bug.CurrentState}");

            bug.Verify();
            Console.WriteLine($"После Verify: {bug.CurrentState}");

            bug.Reject();   
            Console.WriteLine($"После Reject: {bug.CurrentState}");

            bug.AssignToFix();
            Console.WriteLine($"После AssignToFix: {bug.CurrentState}");

            bug.Verify();
            Console.WriteLine($"После Verify (повторно): {bug.CurrentState}");

            bug.Accept();   
            Console.WriteLine($"После Accept: {bug.CurrentState}, Причина: {bug.CloseReason}");

            Console.WriteLine("Жизненный цикл бага завершён.");
        }
    }
}