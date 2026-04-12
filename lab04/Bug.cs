using System;

namespace BugPro
{
    public enum BugState
    {
        New,        
        Triaged,    
        NeedInfo,     
        NotABug,     
        CannotReproduce,
        InProgress,  
        Fixed,      
        Closed,        
        Reopened        
    }

    public class Bug
    {
        public BugState State { get; private set; }

        public Bug()
        {
            State = BugState.New;
        }

        public void Triage()
        {
            if (State == BugState.New)
                State = BugState.Triaged;
        }

        public void RequestMoreInfo()
        {
            if (State == BugState.Triaged)
                State = BugState.NeedInfo;
        }

        public void MarkAsNotABug()
        {
            if (State == BugState.Triaged)
                State = BugState.NotABug;
        }

        public void CannotReproduce()
        {
            if (State == BugState.Triaged)
                State = BugState.CannotReproduce;
        }

        public void StartFix()
        {
            if (State == BugState.Triaged || State == BugState.Reopened)
                State = BugState.InProgress;
        }

        public void Fix()
        {
            if (State == BugState.InProgress)
                State = BugState.Fixed;
        }

        public void Close()
        {
            if (State == BugState.Fixed)
                State = BugState.Closed;
        }

        public void Reopen()
        {
            if (State == BugState.Closed)
                State = BugState.Reopened;
        }

        public override string ToString()
        {
            return $"Текущее состояние бага: {State}";
        }
    }
}
