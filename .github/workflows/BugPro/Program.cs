
using System;
using Stateless;
#nullable enable

namespace BugPro
{
    public enum State
    {
        New,
        Analysis,
        Fixing,
        Testing,
        Closed
    }

    public enum Trigger
    {
        Analyze,
        CloseAsDuplicate,
        CloseAsNotDefect,
        CloseAsNotReproducible,
        CloseAsNoTime,
        CloseAsNeedSeparateSolution,
        CloseAsProblemOtherProduct,
        CloseAsNeedMoreInfo,
        CloseAsWontFix,
        StartFix,
        AssignToDeveloper,
        AssignToTester,
        AssignToProductTeam,
        FixCompleted,
        TestPassed,
        TestFailed,
        Reopen
    }

    public enum ResolutionType
    {
        None,
        Duplicate,
        NotDefect,
        NotReproducible,
        NoTime,
        NeedSeparateSolution,
        ProblemOtherProduct,
        NeedMoreInfo,
        WontFix,
        Fixed
    }

    public class Bug
    {
        private readonly StateMachine<State, Trigger> _machine;

        public State CurrentState => _machine.State;
        public string? Assignee { get; private set; }
        public ResolutionType Resolution { get; private set; }

        public Bug()
        {
            _machine = new StateMachine<State, Trigger>(State.New);

            _machine.Configure(State.New)
                .Permit(Trigger.Analyze, State.Analysis);

            _machine.Configure(State.Analysis)
                .OnEntry(() => { Assignee = null; Resolution = ResolutionType.None; })
                .Permit(Trigger.StartFix, State.Fixing)
                .Permit(Trigger.CloseAsDuplicate, State.Closed)
                .Permit(Trigger.CloseAsNotDefect, State.Closed)
                .Permit(Trigger.CloseAsNotReproducible, State.Closed)
                .Permit(Trigger.CloseAsNoTime, State.Closed)
                .Permit(Trigger.CloseAsNeedSeparateSolution, State.Closed)
                .Permit(Trigger.CloseAsProblemOtherProduct, State.Closed)
                .Permit(Trigger.CloseAsNeedMoreInfo, State.Closed)
                .Permit(Trigger.CloseAsWontFix, State.Closed);

            _machine.Configure(State.Fixing)
                .OnEntry(() => { Assignee = null; })
                .InternalTransition(Trigger.AssignToDeveloper, () => Assignee = "Developer")
                .InternalTransition(Trigger.AssignToTester, () => Assignee = "Tester")
                .InternalTransition(Trigger.AssignToProductTeam, () => Assignee = "ProductTeam")
                .Permit(Trigger.FixCompleted, State.Testing)
                .Permit(Trigger.CloseAsDuplicate, State.Closed)
                .Permit(Trigger.CloseAsNotDefect, State.Closed)
                .Permit(Trigger.CloseAsNotReproducible, State.Closed)
                .Permit(Trigger.CloseAsNoTime, State.Closed)
                .Permit(Trigger.CloseAsNeedSeparateSolution, State.Closed)
                .Permit(Trigger.CloseAsProblemOtherProduct, State.Closed)
                .Permit(Trigger.CloseAsNeedMoreInfo, State.Closed)
                .Permit(Trigger.CloseAsWontFix, State.Closed);

            _machine.Configure(State.Testing)
                .Permit(Trigger.TestPassed, State.Closed)
                .Permit(Trigger.TestFailed, State.Fixing);

            _machine.Configure(State.Closed)
                .Permit(Trigger.Reopen, State.Analysis);
        }

        public void Analyze() => _machine.Fire(Trigger.Analyze);
        public void StartFix() => _machine.Fire(Trigger.StartFix);
        public void AssignToDeveloper() => _machine.Fire(Trigger.AssignToDeveloper);
        public void AssignToTester() => _machine.Fire(Trigger.AssignToTester);
        public void AssignToProductTeam() => _machine.Fire(Trigger.AssignToProductTeam);
        public void FixCompleted() => _machine.Fire(Trigger.FixCompleted);
        public void TestPassed() { Resolution = ResolutionType.Fixed; _machine.Fire(Trigger.TestPassed); }
        public void TestFailed() => _machine.Fire(Trigger.TestFailed);
        public void Reopen() => _machine.Fire(Trigger.Reopen);

        public void CloseAsDuplicate() => CloseWithResolution(Trigger.CloseAsDuplicate, ResolutionType.Duplicate);
        public void CloseAsNotDefect() => CloseWithResolution(Trigger.CloseAsNotDefect, ResolutionType.NotDefect);
        public void CloseAsNotReproducible() => CloseWithResolution(Trigger.CloseAsNotReproducible, ResolutionType.NotReproducible);
        public void CloseAsNoTime() => CloseWithResolution(Trigger.CloseAsNoTime, ResolutionType.NoTime);
        public void CloseAsNeedSeparateSolution() => CloseWithResolution(Trigger.CloseAsNeedSeparateSolution, ResolutionType.NeedSeparateSolution);
        public void CloseAsProblemOtherProduct() => CloseWithResolution(Trigger.CloseAsProblemOtherProduct, ResolutionType.ProblemOtherProduct);
        public void CloseAsNeedMoreInfo() => CloseWithResolution(Trigger.CloseAsNeedMoreInfo, ResolutionType.NeedMoreInfo);
        public void CloseAsWontFix() => CloseWithResolution(Trigger.CloseAsWontFix, ResolutionType.WontFix);

        private void CloseWithResolution(Trigger trigger, ResolutionType resolution)
        {
            Resolution = resolution;
            _machine.Fire(trigger);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var bug = new Bug();
            Console.WriteLine($"Initial state: {bug.CurrentState}, Assignee: {bug.Assignee ?? "null"}, Resolution: {bug.Resolution}");

            bug.Analyze();
            Console.WriteLine($"After Analyze: {bug.CurrentState}");

            bug.StartFix();
            Console.WriteLine($"After StartFix: {bug.CurrentState}");

            bug.AssignToDeveloper();
            Console.WriteLine($"After AssignToDeveloper: Assignee={bug.Assignee}");

            bug.FixCompleted();
            Console.WriteLine($"After FixCompleted: {bug.CurrentState}");

            bug.TestPassed();
            Console.WriteLine($"After TestPassed: {bug.CurrentState}, Resolution={bug.Resolution}");

            bug.Reopen();
            Console.WriteLine($"After Reopen: {bug.CurrentState}, Resolution={bug.Resolution} (should be None)");

            bug.CloseAsDuplicate();
            Console.WriteLine($"After CloseAsDuplicate: {bug.CurrentState}, Resolution={bug.Resolution}");

            try
            {
                bug.Analyze(); // должен вызвать исключение
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Expected error: {ex.Message}");
            }

            Console.WriteLine("Done.");
        }
    }
}