using System;
using Stateless;

namespace BugPro
{

    public enum BugState
    {
        New,      
        Analysis,    
        Fixing,        
        Resolved,     
        Returned,     
        Reopened,     
        Closed       
    }


    public enum BugTrigger
    {
        StartAnalysis,  
        Reject,        
        Postpone,     
        StartFix,    
        VerifyFail,    
        VerifySuccess, 
        ProblemSolvedNo,
        ProblemSolvedYes,
        ReopenBug   
    }

    public class Bug
    {
        private readonly StateMachine<BugState, BugTrigger> _machine;
        public string Title { get; }

  
        public BugState State => _machine.State;

        public Bug(string title)
        {
            Title = title;
        
            _machine = new StateMachine<BugState, BugTrigger>(BugState.New);
            ConfigureStateMachine();
        }

        private void ConfigureStateMachine()
        {
         
            _machine.Configure(BugState.New)
                .Permit(BugTrigger.StartAnalysis, BugState.Analysis);

            _machine.Configure(BugState.Analysis)
          
                .Permit(BugTrigger.Reject, BugState.Returned)
          
                .PermitReentry(BugTrigger.Postpone)
        
                .Permit(BugTrigger.StartFix, BugState.Fixing);

 
            _machine.Configure(BugState.Fixing)
        
                .Permit(BugTrigger.VerifyFail, BugState.Returned)
           
                .Permit(BugTrigger.VerifySuccess, BugState.Resolved);


            _machine.Configure(BugState.Resolved)
            
                .Permit(BugTrigger.ProblemSolvedNo, BugState.Reopened)
            
                .Permit(BugTrigger.ProblemSolvedYes, BugState.Closed);

      
            _machine.Configure(BugState.Returned)
               
                .Permit(BugTrigger.StartAnalysis, BugState.Analysis);

          
            _machine.Configure(BugState.Reopened)
             
                .Permit(BugTrigger.StartAnalysis, BugState.Analysis);

      
            _machine.Configure(BugState.Closed)
               
                .Permit(BugTrigger.ReopenBug, BugState.Reopened);
        }

        public void Fire(BugTrigger trigger)
        {
            try
            {
                _machine.Fire(trigger);
                Console.WriteLine($"  -> [{Title}] Состояние изменилось на: {_machine.State}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  -> [{Title}] Ошибка: {ex.Message}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование WorkFlow бага ===\n");


            Console.WriteLine("--- Сценарий 1: Успешное исправление и закрытие ---");
            var bug1 = new Bug("Кнопка 'Купить' не работает");
            bug1.Fire(BugTrigger.StartAnalysis);  
            bug1.Fire(BugTrigger.StartFix);     
            bug1.Fire(BugTrigger.VerifySuccess);   
            bug1.Fire(BugTrigger.ProblemSolvedYes);
            Console.WriteLine($"Итог: {bug1.State}\n");


            Console.WriteLine("--- Сценарий 2: Переоткрытие ---");
            bug1.Fire(BugTrigger.ReopenBug);      
            bug1.Fire(BugTrigger.StartAnalysis);   
            Console.WriteLine($"Итог: {bug1.State}\n");

            Console.WriteLine("--- Сценарий 3: Возврат (Не дефект) ---");
            var bug2 = new Bug("Кнопка красная (это фича)");
            bug2.Fire(BugTrigger.StartAnalysis);
            bug2.Fire(BugTrigger.Reject);        
            Console.WriteLine($"Итог: {bug2.State}\n");

            Console.WriteLine("--- Сценарий 4: Ошибка при проверке (Возврат) ---");
            var bug3 = new Bug("Критический баг в оплате");
            bug3.Fire(BugTrigger.StartAnalysis);
            bug3.Fire(BugTrigger.StartFix);
            bug3.Fire(BugTrigger.VerifyFail);   
            Console.WriteLine($"Итог: {bug3.State}\n");

            Console.WriteLine("--- Сценарий 5: Задержка (Нужно инфо) ---");
            var bug4 = new Bug("Баг на iOS");
            bug4.Fire(BugTrigger.StartAnalysis);
            bug4.Fire(BugTrigger.Postpone);       
            Console.WriteLine($"Итог: {bug4.State}\n");
        }
    }
}