using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Initial_State_Is_New()
        {
            var bug = new Bug();
            Assert.AreEqual(BugState.New, bug.State);
        }

        [TestMethod]
        public void Can_Move_To_Triage()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);

            Assert.AreEqual(BugState.Triage, bug.State);
        }

        [TestMethod]
        public void Can_Request_More_Info()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.NeedMoreInfo);

            Assert.AreEqual(BugState.NeedInfo, bug.State);
        }

        [TestMethod]
        public void Can_Return_From_NeedInfo_To_Triage()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.NeedMoreInfo);
            bug.Fire(BugTrigger.ReturnToTriage);

            Assert.AreEqual(BugState.Triage, bug.State);
        }

        [TestMethod]
        public void Can_Assign_To_Developer()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.AssignToDev);

            Assert.AreEqual(BugState.InProgress, bug.State);
        }

        [TestMethod]
        public void Can_Fix_Bug()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.AssignToDev);
            bug.Fire(BugTrigger.Fix);

            Assert.AreEqual(BugState.Fixed, bug.State);
        }

        [TestMethod]
        public void Can_Close_After_Verification()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.AssignToDev);
            bug.Fire(BugTrigger.Fix);
            bug.Fire(BugTrigger.Verify);

            Assert.AreEqual(BugState.Closed, bug.State);
        }

        [TestMethod]
        public void Can_Reopen_Bug()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.AssignToDev);
            bug.Fire(BugTrigger.Fix);
            bug.Fire(BugTrigger.Reopen);

            Assert.AreEqual(BugState.Reopened, bug.State);
        }

        [TestMethod]
        public void Can_Mark_As_NotABug()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.MarkNotABug);

            Assert.AreEqual(BugState.NotABug, bug.State);
        }

        [TestMethod]
        public void Can_Close_NotABug()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.MarkNotABug);
            bug.Fire(BugTrigger.Close);

            Assert.AreEqual(BugState.Closed, bug.State);
        }

        [TestMethod]
        public void Can_Mark_As_Duplicate()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.MarkDuplicate);

            Assert.AreEqual(BugState.Duplicate, bug.State);
        }

        [TestMethod]
        public void Can_Mark_As_CannotReproduce()
        {
            var bug = new Bug();
            bug.Fire(BugTrigger.StartTriage);
            bug.Fire(BugTrigger.MarkCannotReproduce);

            Assert.AreEqual(BugState.CannotReproduce, bug.State);
        }
    }
}
