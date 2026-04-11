using Stateless;

namespace BugPro
{
    public enum BugState
    {
        New,
        Triaged,
        InProgress,
        Resolved,
        Verified,
        Closed,
        Rejected,
        NeedMoreInfo
    }

    public enum BugTrigger
    {
        Triage,
        StartWork,
        Fix,
        Verify,
        Close,
        Reopen,
        Reject,
        NeedMoreInfo,
        ProvideInfo
    }

    public class Bug
    {
        private readonly StateMachine<BugState, BugTrigger> _machine;

        public BugState State => _machine.State;

        public Bug()
        {
            _machine = new StateMachine<BugState, BugTrigger>(BugState.New);

            _machine.Configure(BugState.New)
                .Permit(BugTrigger.Triage, BugState.Triaged);

            _machine.Configure(BugState.Triaged)
                .Permit(BugTrigger.StartWork, BugState.InProgress)
                .Permit(BugTrigger.NeedMoreInfo, BugState.NeedMoreInfo)
                .Permit(BugTrigger.Reject, BugState.Rejected);

            _machine.Configure(BugState.NeedMoreInfo)
                .Permit(BugTrigger.ProvideInfo, BugState.Triaged)
                .Permit(BugTrigger.Reject, BugState.Rejected);

            _machine.Configure(BugState.InProgress)
                .Permit(BugTrigger.Fix, BugState.Resolved);

            _machine.Configure(BugState.Resolved)
                .Permit(BugTrigger.Verify, BugState.Verified)
                .Permit(BugTrigger.Reopen, BugState.InProgress);

            _machine.Configure(BugState.Verified)
                .Permit(BugTrigger.Close, BugState.Closed)
                .Permit(BugTrigger.Reopen, BugState.InProgress);

            _machine.Configure(BugState.Closed)
                .Permit(BugTrigger.Reopen, BugState.InProgress);

            _machine.Configure(BugState.Rejected)
                .Permit(BugTrigger.Reopen, BugState.InProgress);
        }

        public void Triage() => _machine.Fire(BugTrigger.Triage);
        public void StartWork() => _machine.Fire(BugTrigger.StartWork);
        public void Fix() => _machine.Fire(BugTrigger.Fix);
        public void Verify() => _machine.Fire(BugTrigger.Verify);
        public void Close() => _machine.Fire(BugTrigger.Close);
        public void Reopen() => _machine.Fire(BugTrigger.Reopen);
        public void Reject() => _machine.Fire(BugTrigger.Reject);
        public void NeedMoreInfo() => _machine.Fire(BugTrigger.NeedMoreInfo);
        public void ProvideInfo() => _machine.Fire(BugTrigger.ProvideInfo);
    }

    class Program
    {
        static void Main(string[] args)
        {
            var bug = new Bug();
            Console.WriteLine($"Начальное состояние: {bug.State}");

            bug.Triage();
            Console.WriteLine($"После разбора: {bug.State}");

            bug.StartWork();
            Console.WriteLine($"После старта работы: {bug.State}");

            bug.Fix();
            Console.WriteLine($"После исправления: {bug.State}");

            bug.Verify();
            Console.WriteLine($"После проверки: {bug.State}");

            bug.Close();
            Console.WriteLine($"После закрытия: {bug.State}");

            bug.Reopen();
            Console.WriteLine($"После переоткрытия: {bug.State}");

            Console.WriteLine("Демонстрация работы с багом завершена.");
        }
    }
}