using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests
{
    [TestClass]
    public class BugWorkflowTests
    {
        [TestMethod]
        public void NewBug_ShouldBeInNewState()
        {
            var bug = new Bug();
            Assert.AreEqual(State.New, bug.CurrentState);
        }

        [TestMethod]
        public void Analyze_TransitionsToTriage()
        {
            var bug = new Bug();
            bug.Analyze();
            Assert.AreEqual(State.Triage, bug.CurrentState);
        }

        [TestMethod]
        public void Triage_NoTimeNow_TransitionsToNoTime()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.NoTimeNow();
            Assert.AreEqual(State.NoTime, bug.CurrentState);
        }

        [TestMethod]
        public void FromNoTime_CloseAsWontFix_GoesToClosedWithReason()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.NoTimeNow();
            bug.CloseAsWontFix();
            Assert.AreEqual(State.Closed, bug.CurrentState);
            Assert.AreEqual("WontFix - Нет времени", bug.CloseReason);
        }

        [TestMethod]
        public void Triage_StartFix_TransitionsToFixing()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            Assert.AreEqual(State.Fixing, bug.CurrentState);
        }

        [TestMethod]
        public void Fixing_Verify_TransitionsToVerification()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.Verify();
            Assert.AreEqual(State.Verification, bug.CurrentState);
        }

        [TestMethod]
        public void Verification_Accept_GoesToClosedWithFixedReason()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.Verify();
            bug.Accept();
            Assert.AreEqual(State.Closed, bug.CurrentState);
            Assert.AreEqual("Fixed - Исправлено успешно", bug.CloseReason);
        }

        [TestMethod]
        public void Verification_Reject_GoesToReopened()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.Verify();
            bug.Reject();
            Assert.AreEqual(State.Reopened, bug.CurrentState);
        }

        [TestMethod]
        public void Reopened_AssignToFix_GoesBackToFixing()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.Verify();
            bug.Reject();
            bug.AssignToFix();
            Assert.AreEqual(State.Fixing, bug.CurrentState);
        }

        [TestMethod]
        public void Triage_NeedMoreInfo_ThenCloseAsNotReproducible()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.AskMoreInfo();
            Assert.AreEqual(State.NeedMoreInfo, bug.CurrentState);
            bug.CloseAsNotReproducible();
            Assert.AreEqual(State.Closed, bug.CurrentState);
            Assert.AreEqual("NotReproducible - Нужно больше информации", bug.CloseReason);
        }

        [TestMethod]
        public void Triage_AnotherProduct_CloseAsNotDefect()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.ProblemAnotherProduct();
            bug.CloseAsNotDefect();
            Assert.AreEqual(State.Closed, bug.CurrentState);
            Assert.AreEqual("NotDefect - Проблема другого продукта", bug.CloseReason);
        }

        [TestMethod]
        public void Triage_SeparateSolution_CloseAsDuplicate()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.NeedSeparateSolution();
            bug.CloseAsDuplicate();
            Assert.AreEqual(State.Closed, bug.CurrentState);
            Assert.AreEqual("Duplicate - Нужно отдельное решение", bug.CloseReason);
        }

        [TestMethod]
        public void ClosedBug_CanBeReopened()
        {
            var bug = new Bug();
            bug.Analyze();
            bug.StartFix();
            bug.Verify();
            bug.Accept(); // закрыт
            bug.Reopen();
            Assert.AreEqual(State.Reopened, bug.CurrentState);
        }
    }
}