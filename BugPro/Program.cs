using System;
using System.Collections.Generic;
using Stateless;

namespace BugPro
{
	public enum State { New, Analysis, Fixing, Resolved, Closed, Returned, Reopened }
	public enum Trigger
	{
		StartAnalysis, Reject, Postpone, StartFix,
		VerifyFail, VerifySuccess, ProblemSolvedNo, ProblemSolvedYes, ReopenBug
	}

	public class Bug
	{
		public string Title { get; }
		public StateMachine<State, Trigger> Machine { get; }
		public State State => Machine.State;

		public Bug(string title)
		{
			Title = title;
			Machine = new StateMachine<State, Trigger>(State.New);
			Configure();
		}

		void Configure()
		{
			Machine.Configure(State.New)
				.Permit(Trigger.StartAnalysis, State.Analysis);

			Machine.Configure(State.Analysis)
				.Permit(Trigger.Reject, State.Returned)
				.Permit(Trigger.StartFix, State.Fixing)
				.PermitReentry(Trigger.Postpone);

			Machine.Configure(State.Fixing)
				.Permit(Trigger.VerifyFail, State.Returned)
				.Permit(Trigger.VerifySuccess, State.Resolved);

			Machine.Configure(State.Resolved)
				.Permit(Trigger.ProblemSolvedNo, State.Reopened)
				.Permit(Trigger.ProblemSolvedYes, State.Closed);

			Machine.Configure(State.Returned)
				.Permit(Trigger.StartAnalysis, State.Analysis);

			Machine.Configure(State.Reopened)
				.Permit(Trigger.StartAnalysis, State.Analysis);

			Machine.Configure(State.Closed)
				.Permit(Trigger.ReopenBug, State.Reopened);
		}

		public void Fire(Trigger trigger)
		{
			var old = State;
			Machine.Fire(trigger);
			Console.WriteLine($"[{Title}] {old} → {State}");
		}
	}

	class Program
	{
		static void Run(Bug bug, params Trigger[] chain)
		{
			foreach (var t in chain) bug.Fire(t);
		}

		static void Main()
		{
			Run(new Bug("Успех"),
				Trigger.StartAnalysis, Trigger.StartFix,
				Trigger.VerifySuccess, Trigger.ProblemSolvedYes);

			var reg = new Bug("Регресс");
			reg.Fire(Trigger.StartAnalysis);
			reg.Fire(Trigger.StartFix);
			reg.Fire(Trigger.VerifySuccess);
			reg.Fire(Trigger.ProblemSolvedYes);
			reg.Fire(Trigger.ReopenBug);
			reg.Fire(Trigger.StartAnalysis);

			Run(new Bug("Не дефект"),
				Trigger.StartAnalysis, Trigger.Reject);

			Run(new Bug("Провал теста"),
				Trigger.StartAnalysis, Trigger.StartFix, Trigger.VerifyFail);

			var delay = new Bug("Задержка");
			delay.Fire(Trigger.StartAnalysis);
			delay.Fire(Trigger.Postpone);
		}
	}
}
