using System;
using Stateless;

namespace BugPro
{
    public enum BugState
    {
        NewDefect,
        Triaging,
        NeedMoreInfo,
        InProgress,
        Rejected,
        Returned,
        Closed,
        Reopened
    }

    public enum BugTrigger
    {
        StartTriage,
        RequestMoreInfo,
        ReceiveMoreInfo,
        StartFix,
        RejectAsNotBug,
        RejectAsWontFix,
        RejectAsDuplicate,
        RejectAsCannotReproduce,
        Return,
        Resolve,
        Reopen
    }

    public class Bug
    {
        private readonly StateMachine<BugState, BugTrigger> _machine;

        public Bug()
        {
            _machine = new StateMachine<BugState, BugTrigger>(BugState.NewDefect);

            _machine.Configure(BugState.NewDefect)
                .Permit(BugTrigger.StartTriage, BugState.Triaging);

            _machine.Configure(BugState.Triaging)
                .Permit(BugTrigger.RequestMoreInfo, BugState.NeedMoreInfo)
                .Permit(BugTrigger.StartFix, BugState.InProgress)
                .Permit(BugTrigger.RejectAsNotBug, BugState.Rejected)
                .Permit(BugTrigger.RejectAsWontFix, BugState.Rejected)
                .Permit(BugTrigger.RejectAsDuplicate, BugState.Rejected)
                .Permit(BugTrigger.RejectAsCannotReproduce, BugState.Rejected)
                .Permit(BugTrigger.Return, BugState.Returned);

            _machine.Configure(BugState.NeedMoreInfo)
                .Permit(BugTrigger.ReceiveMoreInfo, BugState.Triaging)
                .Permit(BugTrigger.StartFix, BugState.InProgress)
                .Permit(BugTrigger.Return, BugState.Returned);

            _machine.Configure(BugState.InProgress)
                .Permit(BugTrigger.Resolve, BugState.Closed)
                .Permit(BugTrigger.RequestMoreInfo, BugState.NeedMoreInfo)
                .Permit(BugTrigger.Return, BugState.Returned);

            _machine.Configure(BugState.Rejected)
                .Permit(BugTrigger.Return, BugState.Returned)
                .Permit(BugTrigger.Reopen, BugState.Reopened);

            _machine.Configure(BugState.Returned)
                .Permit(BugTrigger.StartTriage, BugState.Triaging);

            _machine.Configure(BugState.Closed)
                .Permit(BugTrigger.Reopen, BugState.Reopened);

            _machine.Configure(BugState.Reopened)
                .Permit(BugTrigger.StartTriage, BugState.Triaging)
                .Permit(BugTrigger.StartFix, BugState.InProgress);

            foreach (BugState state in Enum.GetValues(typeof(BugState)))
            {
                _machine.Configure(state)
                    .OnEntry(t => Console.WriteLine($"ENTER: {t.Destination}"))
                    .OnExit(t => Console.WriteLine($"EXIT: {t.Source}"));
            }
        }

        public BugState CurrentState => _machine.State;

        public void Fire(BugTrigger trigger)
        {
            _machine.Fire(trigger);
        }

        public bool CanFire(BugTrigger trigger)
        {
            return _machine.CanFire(trigger);
        }

        public override string ToString()
        {
            return $"Current state: {CurrentState}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var bug = new Bug();

            Console.WriteLine("Bug workflow demo");
            Console.WriteLine(bug);

            bug.Fire(BugTrigger.StartTriage);
            Console.WriteLine(bug);

            bug.Fire(BugTrigger.StartFix);
            Console.WriteLine(bug);

            bug.Fire(BugTrigger.Resolve);
            Console.WriteLine(bug);

            bug.Fire(BugTrigger.Reopen);
            Console.WriteLine(bug);

            bug.Fire(BugTrigger.StartFix);
            Console.WriteLine(bug);
        }
    }
}