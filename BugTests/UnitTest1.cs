using BugPro;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace BugTests
{
	[TestClass]
	public class UnitTest1
	{
		/* ---------- 10 минимальных юнит-тестов ---------- */

		[TestMethod] public void New_AllowsStartAnalysis() => new Bug("T").Fire(Trigger.StartAnalysis);
		[TestMethod] public void New_RejectsReopenBug() => Assert.ThrowsException<InvalidOperationException>(() => new Bug("T").Fire(Trigger.ReopenBug));
		[TestMethod] public void Analysis_AllowsReject() => Run(new Bug("T"), Trigger.StartAnalysis, Trigger.Reject);
		[TestMethod] public void Analysis_PostponeKeepsState() { var b = new Bug("T"); b.Fire(Trigger.StartAnalysis); b.Fire(Trigger.Postpone); Assert.AreEqual(State.Analysis, b.State); }
		[TestMethod] public void Fixing_VerifyFail_GoesReturned() => Run(new Bug("T"), Trigger.StartAnalysis, Trigger.StartFix, Trigger.VerifyFail);
		[TestMethod] public void Fixing_VerifySuccess_GoesResolved() => Run(new Bug("T"), Trigger.StartAnalysis, Trigger.StartFix, Trigger.VerifySuccess);
		[TestMethod] public void Resolved_Yes_ClosesBug() => Run(new Bug("T"), Trigger.StartAnalysis, Trigger.StartFix, Trigger.VerifySuccess, Trigger.ProblemSolvedYes);
		[TestMethod] public void Resolved_No_GoesReopened() => Run(new Bug("T"), Trigger.StartAnalysis, Trigger.StartFix, Trigger.VerifySuccess, Trigger.ProblemSolvedNo);
		[TestMethod] public void Closed_ReopenBug_GoesReopened() { var b = new Bug("T"); Run(b, Trigger.StartAnalysis, Trigger.StartFix, Trigger.VerifySuccess, Trigger.ProblemSolvedYes); b.Fire(Trigger.ReopenBug); Assert.AreEqual(State.Reopened, b.State); }
		[TestMethod] public void Returned_StartAnalysis_BackToAnalysis() => Run(new Bug("T"), Trigger.StartAnalysis, Trigger.Reject, Trigger.StartAnalysis);

		/* ---------- вспомогателька ---------- */
		static void Run(Bug b, params Trigger[] chain) { foreach (var t in chain) b.Fire(t); }
	}
}
