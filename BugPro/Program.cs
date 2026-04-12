using System;
using Stateless;

namespace BugPro
{
    public enum BugState
    {
        New,
        Triage,
        NeedInfo,
        InProgress,
        NotABug,
        Duplicate,
        CannotReproduce,
        Fixed,
        Closed,
        Reopened
    }

    public enum BugTrigger
    {
        StartTriage,
        NeedMoreInfo,
        AssignToDev,
        MarkNotABug,
        MarkDuplicate,
        MarkCannotReproduce,
        Fix,
        Verify,
        Close,
        Reopen,
        ReturnToTriage
    }

    public class Bug
    {
        private readonly StateMachine<BugState, BugTrigger> automata;

        public BugState State => automata.State;

        public Bug()
        {
            automata = new StateMachine<BugState, BugTrigger>(BugState.New);

            Configure();
        }

        private void Configure()
        {
            automata.Configure(BugState.New)
                .Permit(BugTrigger.StartTriage, BugState.Triage);

            automata.Configure(BugState.Triage)
                .Permit(BugTrigger.NeedMoreInfo, BugState.NeedInfo)
                .Permit(BugTrigger.AssignToDev, BugState.InProgress)
                .Permit(BugTrigger.MarkNotABug, BugState.NotABug)
                .Permit(BugTrigger.MarkDuplicate, BugState.Duplicate)
                .Permit(BugTrigger.MarkCannotReproduce, BugState.CannotReproduce);

            automata.Configure(BugState.NeedInfo)
                .Permit(BugTrigger.ReturnToTriage, BugState.Triage);

            automata.Configure(BugState.InProgress)
                .Permit(BugTrigger.Fix, BugState.Fixed);

            automata.Configure(BugState.Fixed)
                .Permit(BugTrigger.Verify, BugState.Closed)
                .Permit(BugTrigger.Reopen, BugState.Reopened);

            automata.Configure(BugState.Reopened)
                .Permit(BugTrigger.AssignToDev, BugState.InProgress);

            automata.Configure(BugState.NotABug)
                .Permit(BugTrigger.Close, BugState.Closed);

            automata.Configure(BugState.Duplicate)
                .Permit(BugTrigger.Close, BugState.Closed);

            automata.Configure(BugState.CannotReproduce)
                .Permit(BugTrigger.Close, BugState.Closed);
        }

        public void Fire(BugTrigger trigger)
        {
            automata.Fire(trigger);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var bug = new Bug();

            Console.WriteLine($"Initial: {bug.State}");

            bug.Fire(BugTrigger.StartTriage);
            Console.WriteLine($"After triage: {bug.State}");

            bug.Fire(BugTrigger.AssignToDev);
            Console.WriteLine($"Assigned: {bug.State}");

            bug.Fire(BugTrigger.Fix);
            Console.WriteLine($"Fixed: {bug.State}");

            bug.Fire(BugTrigger.Verify);
            Console.WriteLine($"Closed: {bug.State}");
        }
    }
}
