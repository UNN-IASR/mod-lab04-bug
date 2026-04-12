using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests
{
	[TestClass]
	public class UnitTest1
	{
		[TestMethod]
		public void New_To_Analysis() => Assert.AreEqual(State.Analysis, Transitions(State.New, Trigger.StartAnalysis));
		[TestMethod]
		public void Analysis_To_Returned() => Assert.AreEqual(State.Returned, Transitions(State.Analysis, Trigger.Reject));
		[TestMethod]
		public void Analysis_To_Fixing() => Assert.AreEqual(State.Fixing, Transitions(State.Analysis, Trigger.StartFix));
		[TestMethod]
		public void Analysis_Postpone_Stays() => Assert.AreEqual(State.Analysis, Transitions(State.Analysis, Trigger.Postpone));
		[TestMethod]
		public void Fixing_To_Resolved() => Assert.AreEqual(State.Resolved, Transitions(State.Fixing, Trigger.VerifySuccess));
		[TestMethod]
		public void Fixing_To_Returned() => Assert.AreEqual(State.Returned, Transitions(State.Fixing, Trigger.VerifyFail));
		[TestMethod]
		public void Resolved_To_Closed() => Assert.AreEqual(State.Closed, Transitions(State.Resolved, Trigger.ProblemSolvedYes));
		[TestMethod]
		public void Resolved_To_Reopened() => Assert.AreEqual(State.Reopened, Transitions(State.Resolved, Trigger.ProblemSolvedNo));
		[TestMethod]
		public void Returned_To_Analysis() => Assert.AreEqual(State.Analysis, Transitions(State.Returned, Trigger.StartAnalysis));
		[TestMethod]
		public void Reopened_To_Analysis() => Assert.AreEqual(State.Analysis, Transitions(State.Reopened, Trigger.StartAnalysis));
		[TestMethod]
		public void Closed_To_Reopened() => Assert.AreEqual(State.Reopened, Transitions(State.Closed, Trigger.ReopenBug));

		static State Transitions(State from, Trigger trigger)
		{
			var b = new Bug("test");
			b.Machine.Activate();
			var sm = new Stateless.StateMachine<State, Trigger>(from);
			sm.Activate();
			sm.Fire(trigger);
			return sm.State;
		}
	}
}
