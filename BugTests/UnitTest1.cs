using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests;

[TestClass]
public class UnitTest1
{
    // ─── Тест 1: начальное состояние ───────────────────────────────────────────
    [TestMethod]
    public void Bug_InitialState_IsOpen()
    {
        var bug = new Bug("T-001");
        Assert.AreEqual(State.Open, bug.CurrentState);
    }

    // ─── Тест 2: Open -> Assigned ──────────────────────────────────────────────
    [TestMethod]
    public void Bug_Assign_MovesFromOpenToAssigned()
    {
        var bug = new Bug("T-002");
        bug.Assign();
        Assert.AreEqual(State.Assigned, bug.CurrentState);
    }

    // ─── Тест 3: Assigned -> InProgress ───────────────────────────────────────
    [TestMethod]
    public void Bug_StartWork_MovesFromAssignedToInProgress()
    {
        var bug = new Bug("T-003");
        bug.Assign();
        bug.StartWork();
        Assert.AreEqual(State.InProgress, bug.CurrentState);
    }

    // ─── Тест 4: InProgress -> Fixed ──────────────────────────────────────────
    [TestMethod]
    public void Bug_Fix_MovesFromInProgressToFixed()
    {
        var bug = new Bug("T-004");
        bug.Assign();
        bug.StartWork();
        bug.Fix();
        Assert.AreEqual(State.Fixed, bug.CurrentState);
    }

    // ─── Тест 5: Fixed -> Verified ────────────────────────────────────────────
    [TestMethod]
    public void Bug_Verify_MovesFromFixedToVerified()
    {
        var bug = new Bug("T-005");
        bug.Assign();
        bug.StartWork();
        bug.Fix();
        bug.Verify();
        Assert.AreEqual(State.Verified, bug.CurrentState);
    }

    // ─── Тест 6: Verified -> Closed ───────────────────────────────────────────
    [TestMethod]
    public void Bug_Close_MovesFromVerifiedToClosed()
    {
        var bug = new Bug("T-006");
        bug.Assign();
        bug.StartWork();
        bug.Fix();
        bug.Verify();
        bug.Close();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    // ─── Тест 7: полный позитивный путь ───────────────────────────────────────
    [TestMethod]
    public void Bug_FullHappyPath_EndsClosed()
    {
        var bug = new Bug("T-007");
        bug.Assign();
        bug.StartWork();
        bug.Fix();
        bug.Verify();
        bug.Close();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    // ─── Тест 8: Open -> Rejected ─────────────────────────────────────────────
    [TestMethod]
    public void Bug_Reject_FromOpen_MovesToRejected()
    {
        var bug = new Bug("T-008");
        bug.Reject();
        Assert.AreEqual(State.Rejected, bug.CurrentState);
    }

    // ─── Тест 9: Assigned -> Rejected ─────────────────────────────────────────
    [TestMethod]
    public void Bug_Reject_FromAssigned_MovesToRejected()
    {
        var bug = new Bug("T-009");
        bug.Assign();
        bug.Reject();
        Assert.AreEqual(State.Rejected, bug.CurrentState);
    }

    // ─── Тест 10: Rejected -> Open (Reopen) ───────────────────────────────────
    [TestMethod]
    public void Bug_Reopen_FromRejected_MovesToOpen()
    {
        var bug = new Bug("T-010");
        bug.Reject();
        bug.Reopen();
        Assert.AreEqual(State.Open, bug.CurrentState);
    }

    // ─── Тест 11: Closed -> Open (Reopen) ─────────────────────────────────────
    [TestMethod]
    public void Bug_Reopen_FromClosed_MovesToOpen()
    {
        var bug = new Bug("T-011");
        bug.Assign();
        bug.StartWork();
        bug.Fix();
        bug.Verify();
        bug.Close();
        bug.Reopen();
        Assert.AreEqual(State.Open, bug.CurrentState);
    }

    // ─── Тест 12: Fixed -> InProgress (Reopen) ────────────────────────────────
    [TestMethod]
    public void Bug_Reopen_FromFixed_MovesToInProgress()
    {
        var bug = new Bug("T-012");
        bug.Assign();
        bug.StartWork();
        bug.Fix();
        bug.Reopen();
        Assert.AreEqual(State.InProgress, bug.CurrentState);
    }

    // ─── Тест 13: Verified -> InProgress (Reopen) ─────────────────────────────
    [TestMethod]
    public void Bug_Reopen_FromVerified_MovesToInProgress()
    {
        var bug = new Bug("T-013");
        bug.Assign();
        bug.StartWork();
        bug.Fix();
        bug.Verify();
        bug.Reopen();
        Assert.AreEqual(State.InProgress, bug.CurrentState);
    }

    // ─── Тест 14: недопустимый переход из Open бросает исключение ─────────────
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Bug_Fix_FromOpen_ThrowsException()
    {
        var bug = new Bug("T-014");
        bug.Fix(); // Нельзя исправить баг, не назначив его
    }

    // ─── Тест 15: недопустимый переход — Close из InProgress ──────────────────
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Bug_Close_FromInProgress_ThrowsException()
    {
        var bug = new Bug("T-015");
        bug.Assign();
        bug.StartWork();
        bug.Close(); // Нельзя закрыть, не исправив
    }

    // ─── Тест 16: CanFire возвращает true для допустимого перехода ────────────
    [TestMethod]
    public void Bug_CanFire_Assign_FromOpen_ReturnsTrue()
    {
        var bug = new Bug("T-016");
        Assert.IsTrue(bug.CanFire(Trigger.Assign));
    }

    // ─── Тест 17: CanFire возвращает false для недопустимого перехода ─────────
    [TestMethod]
    public void Bug_CanFire_Fix_FromOpen_ReturnsFalse()
    {
        var bug = new Bug("T-017");
        Assert.IsFalse(bug.CanFire(Trigger.Fix));
    }

    // ─── Тест 18: сценарий повторного исправления после переоткрытия ──────────
    [TestMethod]
    public void Bug_ReopenAndFixAgain_EndsClosed()
    {
        var bug = new Bug("T-018");
        bug.Assign();
        bug.StartWork();
        bug.Fix();
        bug.Verify();
        bug.Reopen();       // Верификатор вернул в работу
        bug.Fix();
        bug.Verify();
        bug.Close();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    // ─── Тест 19: Title хранится корректно ────────────────────────────────────
    [TestMethod]
    public void Bug_Title_IsStoredCorrectly()
    {
        var title = "T-019: проверка заголовка";
        var bug = new Bug(title);
        Assert.AreEqual(title, bug.Title);
    }

    // ─── Тест 20: PermittedTriggers для Open содержит Assign и Reject ─────────
    [TestMethod]
    public void Bug_PermittedTriggers_FromOpen_ContainsAssignAndReject()
    {
        var bug = new Bug("T-020");
        var permitted = bug.PermittedTriggers.ToList();
        CollectionAssert.Contains(permitted, Trigger.Assign);
        CollectionAssert.Contains(permitted, Trigger.Reject);
    }
}
