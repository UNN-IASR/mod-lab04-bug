using Stateless;

namespace BugPro
{
    internal class Program
    {
        static void HandleNewBag(StateMachine<Bag.State, Bag.Action> bag)
        {
            bag.Configure(Bag.State.Added)
                .Permit(Bag.Action.Analyze, Bag.State.Analyzing);
            
            bag.Configure(Bag.State.Analyzing)
                .Permit(Bag.Action.Delay, Bag.State.Delayed)
                .Permit(Bag.Action.Fix, Bag.State.Fixing)
                .Permit(Bag.Action.ImportanceCheck, Bag.State.ImportanceRating)
                .Ignore(Bag.Action.Analyze)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Analyzing..."))
                .OnExit(() => Console.WriteLine("Analyzing done."));

            bag.Configure(Bag.State.Delayed)
                .Permit(Bag.Action.Analyze, Bag.State.Analyzing)
                .Permit(Bag.Action.Fix, Bag.State.Fixing)
                .Ignore(Bag.Action.Delay)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Delayed..."))
                .OnExit(() => Console.WriteLine("Delayed done."));

            bag.Configure(Bag.State.Fixing)
                .Permit(Bag.Action.Delay, Bag.State.Delayed)
                .Permit(Bag.Action.ImportanceCheck, Bag.State.ImportanceRating)
                .Permit(Bag.Action.FixCheck, Bag.State.FixRating)
                .Ignore(Bag.Action.Fix)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Fixing..."))
                .OnExit(() => Console.WriteLine("Fixing done."));
            
            bag.Configure(Bag.State.FixRating)
                .Permit(Bag.Action.Close, Bag.State.Closed)
                .Permit(Bag.Action.Restart, Bag.State.Restarting)
                .Ignore(Bag.Action.FixCheck)
                .OnEntry(() => Console.WriteLine("Fixing rating..."))
                .OnExit(() => Console.WriteLine("Fixing rating done."));
            
            bag.Configure(Bag.State.ImportanceRating)
                .Permit(Bag.Action.Close, Bag.State.Closed)
                .Permit(Bag.Action.Restart, Bag.State.Restarting)
                .Ignore(Bag.Action.ImportanceCheck)
                .OnEntry(() => Console.WriteLine("Importance rating..."))
                .OnExit(() => Console.WriteLine("Importance rating done."));
            
            bag.Configure(Bag.State.Closed)
                .Permit(Bag.Action.Restart, Bag.State.Restarting)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Closed..."))
                .OnExit(() => Console.WriteLine("Project reopened."));
            
            bag.Configure(Bag.State.Restarting)
                .Permit(Bag.Action.Analyze, Bag.State.Analyzing)
                .Ignore(Bag.Action.Restart)
                .Ignore(Bag.Action.Close)
                .OnEntry(() => Console.WriteLine("Restarting..."))
                .OnExit(() => Console.WriteLine("Restarting done."));
        }  
        static void Main(string[] args)
        {
            var bag = new StateMachine<Bag.State, Bag.Action>
            (Bag.State.Added);
            HandleNewBag(bag);
            
            bag.Fire(Bag.Action.Analyze);
            bag.Fire(Bag.Action.Delay);
            bag.Fire(Bag.Action.Fix);
            bag.Fire(Bag.Action.ImportanceCheck);
            bag.Fire(Bag.Action.Close);
            bag.Fire(Bag.Action.Restart);
            Console.WriteLine("\nFirst round done.\n");
            bag.Fire(Bag.Action.Analyze);
            bag.Fire(Bag.Action.Fix);
            bag.Fire(Bag.Action.FixCheck);
            bag.Fire(Bag.Action.Close);
        }
    }

    public class Bag
    {
        public enum State
        {
            Added,
            Analyzing,
            Delayed,
            Fixing,
            ImportanceRating,
            FixRating,
            Restarting,
            Closed
        }

        public enum Action
        {
            Analyze,
            Delay,
            Fix,
            ImportanceCheck,
            FixCheck,
            Restart,
            Close
        }
    }
}