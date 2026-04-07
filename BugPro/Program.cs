namespace BugPro
{
    using Stateless;
    using System.Reflection.PortableExecutable;

    public enum STATE
    {
        OPENED,
        ANALYSIS,
        INPROGRESS,
        INFUTURE,
        CLOSED,
        REJECTED,
        RETURNED

    }
    public enum TRIGGER
    {
        START,
        ACCEPT,
        TODO,
        REJECT,
        DONE,
        TEST_OK,
        TEST_FAILED,
        RETURN
    }
    public class Bug
    {
        
        StateMachine<STATE, TRIGGER> machine;
        public Bug()
        {
            machine = new StateMachine<STATE, TRIGGER>(STATE.OPENED);

            machine.Configure(STATE.OPENED)
                .Permit(TRIGGER.START, STATE.ANALYSIS);

            machine.Configure(STATE.ANALYSIS)
                .Permit(TRIGGER.ACCEPT, STATE.INPROGRESS)
                .Permit(TRIGGER.TODO, STATE.INFUTURE)
                .Permit(TRIGGER.REJECT, STATE.REJECTED)
                .Permit(TRIGGER.TEST_OK, STATE.CLOSED)
                .Permit(TRIGGER.TEST_FAILED, STATE.RETURNED);

            machine.Configure(STATE.INFUTURE)
                .Permit(TRIGGER.START, STATE.ANALYSIS);

            machine.Configure(STATE.INPROGRESS)
                .Permit(TRIGGER.DONE, STATE.ANALYSIS);

            machine.Configure(STATE.RETURNED)
                .Permit(TRIGGER.ACCEPT, STATE.INPROGRESS)
                .Permit(TRIGGER.REJECT, STATE.REJECTED);

            machine.Configure(STATE.REJECTED)
                .Permit(TRIGGER.RETURN, STATE.ANALYSIS);

            machine.Configure(STATE.CLOSED)
                .Permit(TRIGGER.RETURN, STATE.RETURNED);
        }
        public void Start()
        {
            machine.Fire(TRIGGER.START);
            Console.WriteLine("Start");
        }

        public void Accept()
        {
            machine.Fire(TRIGGER.ACCEPT);
            Console.WriteLine("Accept");
        }

        public void ToDo()
        {
            machine.Fire(TRIGGER.TODO);
            Console.WriteLine("ToDo");
        }

        public void Reject()
        {
            machine.Fire(TRIGGER.REJECT);
            Console.WriteLine("Reject");
        }

        public void Done()
        {
            machine.Fire(TRIGGER.DONE);
            Console.WriteLine("Done");
        }

        public void TestOk()
        {
            machine.Fire(TRIGGER.TEST_OK);
            Console.WriteLine("Test OK");
        }

        public void TestFailed()
        {
            machine.Fire(TRIGGER.TEST_FAILED);
            Console.WriteLine("Test Failed");
        }

        public void Return()
        {
            machine.Fire(TRIGGER.RETURN);
            Console.WriteLine("Return");
        }

        public STATE GetState()
        {
            return machine.State;
        }

    }
    internal class Program
    {
        public static void Main(string[] args)
        {
            var bug = new Bug();
            bug.Start();
            bug.Accept();
            bug.Done();
            bug.TestFailed();
            bug.Accept();
            bug.Done();
            bug.TestOk();
            Console.WriteLine(bug.GetState());
        }
    }
}
