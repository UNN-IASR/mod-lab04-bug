using System;
using Stateless;

namespace BugPro
{
    public enum State
    {
        New,
        Triage,
        Fixing,
        Testing,
        Closed,
        Rejected
    }

    public enum Trigger
    {
        Triage,
        AssignFix,
        Test,
        Close,
        Reject,
        Reopen
    }

    public class Bug
    {
        private StateMachine<State, Trigger> machine;

        public Bug()
        {
            machine = new StateMachine<State, Trigger>(State.New);

            machine.Configure(State.New)
                .Permit(Trigger.Triage, State.Triage);

            machine.Configure(State.Triage)
                .Permit(Trigger.AssignFix, State.Fixing)
                .Permit(Trigger.Reject, State.Rejected);

            machine.Configure(State.Fixing)
                .Permit(Trigger.Test, State.Testing);

            machine.Configure(State.Testing)
                .Permit(Trigger.Close, State.Closed)
                .Permit(Trigger.Reopen, State.Fixing);

            machine.Configure(State.Closed)
                .Permit(Trigger.Reopen, State.Fixing);

            machine.Configure(State.Rejected)
                .Permit(Trigger.Reopen, State.Triage);
        }

        public void Fire(Trigger trigger)
        {
            machine.Fire(trigger);
        }

        public State GetState()
        {
            return machine.State;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var bug = new Bug();

            Console.WriteLine("Start: " + bug.GetState());

            bug.Fire(Trigger.Triage);
            bug.Fire(Trigger.AssignFix);
            bug.Fire(Trigger.Test);
            bug.Fire(Trigger.Close);

            Console.WriteLine("End: " + bug.GetState());
        }
    }
}