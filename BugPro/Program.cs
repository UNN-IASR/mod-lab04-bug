// See https://aka.ms/new-console-template for more information
using System;
using Stateless;

namespace BugPro
{
    public enum State
    {
        New,
        Triaged,
        InProgress,
        Resolved,
        Closed,
        Reopened,
        Rejected
    }

    public enum Trigger
    {
        Triage,
        StartFix,
        Resolve,
        Close,
        Reopen,
        Reject,
        NeedMoreInfo,
        NotReproducible
    }

    public class Bug
    {
        private StateMachine<State, Trigger> machine;
        public State State => machine.State;
        public Bug()
        {
            machine = new StateMachine<State, Trigger>(State.New);
            machine.Configure(State.New)
                .Permit(Trigger.Triage, State.Triaged);
            machine.Configure(State.Triaged)
                .Permit(Trigger.StartFix, State.InProgress)
                .Permit(Trigger.Reject, State.Rejected)
                .Permit(Trigger.NeedMoreInfo, State.New)
                .Permit(Trigger.NotReproducible, State.Rejected);
            machine.Configure(State.InProgress)
                .Permit(Trigger.Resolve, State.Resolved);
            machine.Configure(State.Resolved)
                .Permit(Trigger.Close, State.Closed)
                .Permit(Trigger.Reopen, State.Reopened);
            machine.Configure(State.Closed)
                .Permit(Trigger.Reopen, State.Reopened);
            machine.Configure(State.Reopened)
                .Permit(Trigger.StartFix, State.InProgress);
            machine.Configure(State.Rejected)
                .Permit(Trigger.Reopen, State.Reopened);
        }

        public void Fire(Trigger trigger)
        {
            machine.Fire(trigger);
        }
    }

    class Program
    {
        static void Main()
        {
            var bug = new Bug();
            Console.WriteLine($"Initial: {bug.State}");
            bug.Fire(Trigger.Triage);
            Console.WriteLine($"After triage: {bug.State}");
            bug.Fire(Trigger.StartFix);
            Console.WriteLine($"Fixing: {bug.State}");
            bug.Fire(Trigger.Resolve);
            Console.WriteLine($"Resolved: {bug.State}");
            bug.Fire(Trigger.Close);
            Console.WriteLine($"Closed: {bug.State}");
        }
    }
}
