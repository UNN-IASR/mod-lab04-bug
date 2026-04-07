using Stateless;

namespace BugPro
{
    public class Bug
    {
        public enum State
        {
            Open,
            Assigned,
            Defered,
            Closed
        }
        private enum Trigger
        {
            Assign,
            Defer,
            Close
        }
        private readonly StateMachine<State, Trigger> _stateMachine;

        public Bug(State state)
        {
            _stateMachine = new StateMachine<State, Trigger>(state);

            _ = _stateMachine.Configure(State.Open)
                .Permit(Trigger.Assign, State.Assigned);

            _ = _stateMachine.Configure(State.Assigned)
                .Permit(Trigger.Close, State.Closed)
                .Permit(Trigger.Defer, State.Defered)
                .Ignore(Trigger.Assign);

            _ = _stateMachine.Configure(State.Closed)
                .Permit(Trigger.Assign, State.Assigned);

            _ = _stateMachine.Configure(State.Defered)
                .Permit(Trigger.Assign, State.Assigned);
        }

        public void Close()
        {
            _stateMachine.Fire(Trigger.Close);
            Console.WriteLine("Close");
        }

        public void Assign()
        {
            _stateMachine.Fire(Trigger.Assign);
            Console.WriteLine("Assign");
        }

        public void Defer()
        {
            _stateMachine.Fire(Trigger.Defer);
            Console.WriteLine("Defer");
        }

        public State GetState()
        {
            return _stateMachine.State;
        }
    }

    internal class Program
    {
        static void Main()
        {
            var bug = new Bug(Bug.State.Open);
            bug.Assign();
            bug.Close();
            bug.Assign();
            bug.Defer();
            bug.Assign();
            Console.WriteLine(bug.GetState());
        }
    }
}
