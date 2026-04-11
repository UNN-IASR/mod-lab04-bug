using Microsoft.VisualStudio.TestTools.UnitTesting;
using BugPro;

namespace BugTests;

[TestClass]
public class UnitTest1
{
    // Тест 1: начальное состояние — NewDefect
    [TestMethod]
    public void Bug_InitialState_IsNewDefect()
    {
        var bug = new Bug("T-001");
        Assert.AreEqual(State.NewDefect, bug.CurrentState);
    }

    // Тест 2: NewDefect → Triaging
    [TestMethod]
    public void Bug_StartTriaging_MovesFromNewDefectToTriaging()
    {
        var bug = new Bug("T-002");
        bug.StartTriaging();
        Assert.AreEqual(State.Triaging, bug.CurrentState);
    }

    // Тест 3: Triaging → Fixing
    [TestMethod]
    public void Bug_SendToFix_MovesFromTriagingToFixing()
    {
        var bug = new Bug("T-003");
        bug.StartTriaging();
        bug.SendToFix();
        Assert.AreEqual(State.Fixing, bug.CurrentState);
    }

    // Тест 4: Fixing → Closed (проблема решена)
    [TestMethod]
    public void Bug_ProblemSolved_MovesFromFixingToClosed()
    {
        var bug = new Bug("T-004");
        bug.StartTriaging();
        bug.SendToFix();
        bug.ProblemSolved();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    // Тест 5: Fixing → Reopened (проблема не решена)
    [TestMethod]
    public void Bug_ProblemNotSolved_MovesFromFixingToReopened()
    {
        var bug = new Bug("T-005");
        bug.StartTriaging();
        bug.SendToFix();
        bug.ProblemNotSolved();
        Assert.AreEqual(State.Reopened, bug.CurrentState);
    }

    // Тест 6: Reopened → Triaging
    [TestMethod]
    public void Bug_ReturnToTriaging_MovesFromReopenedToTriaging()
    {
        var bug = new Bug("T-006");
        bug.StartTriaging();
        bug.SendToFix();
        bug.ProblemNotSolved();
        bug.ReturnToTriaging();
        Assert.AreEqual(State.Triaging, bug.CurrentState);
    }

    // Тест 7: Triaging → Closed (не дефект)
    [TestMethod]
    public void Bug_NotDefect_MovesFromTriagingToClosed()
    {
        var bug = new Bug("T-007");
        bug.StartTriaging();
        bug.NotDefect();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    // Тест 8: Triaging → Closed (не воспроизводимо)
    [TestMethod]
    public void Bug_NotReproducible_MovesFromTriagingToClosed()
    {
        var bug = new Bug("T-008");
        bug.StartTriaging();
        bug.NotReproducible();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    // Тест 9: Triaging → Closed (дубликат)
    [TestMethod]
    public void Bug_Duplicate_MovesFromTriagingToClosed()
    {
        var bug = new Bug("T-009");
        bug.StartTriaging();
        bug.Duplicate();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    // Тест 10: NeedMoreInfo — остаёмся в Triaging (петля)
    [TestMethod]
    public void Bug_NeedMoreInfo_StaysInTriaging()
    {
        var bug = new Bug("T-010");
        bug.StartTriaging();
        bug.NeedMoreInfo();
        Assert.AreEqual(State.Triaging, bug.CurrentState);
    }

    // Тест 11: Closed → Triaging (возврат)
    [TestMethod]
    public void Bug_ReturnToTriaging_MovesFromClosedToTriaging()
    {
        var bug = new Bug("T-011");
        bug.StartTriaging();
        bug.SendToFix();
        bug.ProblemSolved();
        bug.ReturnToTriaging();
        Assert.AreEqual(State.Triaging, bug.CurrentState);
    }

    // Тест 12: полный цикл с переоткрытием
    [TestMethod]
    public void Bug_FullCycleWithReopen_EndsClosed()
    {
        var bug = new Bug("T-012");
        bug.StartTriaging();
        bug.SendToFix();
        bug.ProblemNotSolved();
        bug.ReturnToTriaging();
        bug.SendToFix();
        bug.ProblemSolved();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }

    // Тест 13: несколько NeedMoreInfo подряд — всё ещё Triaging
    [TestMethod]
    public void Bug_MultipleNeedMoreInfo_StaysInTriaging()
    {
        var bug = new Bug("T-013");
        bug.StartTriaging();
        bug.NeedMoreInfo();
        bug.NeedMoreInfo();
        bug.NeedMoreInfo();
        Assert.AreEqual(State.Triaging, bug.CurrentState);
    }

    // Тест 14: недопустимый переход из NewDefect бросает исключение
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Bug_SendToFix_FromNewDefect_ThrowsException()
    {
        var bug = new Bug("T-014");
        bug.SendToFix();
    }

    // Тест 15: недопустимый переход — ProblemSolved из Triaging
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Bug_ProblemSolved_FromTriaging_ThrowsException()
    {
        var bug = new Bug("T-015");
        bug.StartTriaging();
        bug.ProblemSolved();
    }

    // Тест 16: CanFire — Assign из NewDefect возвращает true
    [TestMethod]
    public void Bug_CanFire_StartTriaging_FromNewDefect_ReturnsTrue()
    {
        var bug = new Bug("T-016");
        Assert.IsTrue(bug.CanFire(Trigger.StartTriaging));
    }

    // Тест 17: CanFire — SendToFix из NewDefect возвращает false
    [TestMethod]
    public void Bug_CanFire_SendToFix_FromNewDefect_ReturnsFalse()
    {
        var bug = new Bug("T-017");
        Assert.IsFalse(bug.CanFire(Trigger.SendToFix));
    }

    // Тест 18: Title сохраняется корректно
    [TestMethod]
    public void Bug_Title_IsStoredCorrectly()
    {
        var title = "T-018: проверка заголовка";
        var bug = new Bug(title);
        Assert.AreEqual(title, bug.Title);
    }

    // Тест 19: из Closed нельзя сразу уйти в Fixing
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Bug_SendToFix_FromClosed_ThrowsException()
    {
        var bug = new Bug("T-019");
        bug.StartTriaging();
        bug.NotDefect();
        bug.SendToFix();
    }

    // Тест 20: возврат из Closed и повторное закрытие через NotReproducible
    [TestMethod]
    public void Bug_ReturnFromClosedAndCloseAgain_EndsClosed()
    {
        var bug = new Bug("T-020");
        bug.StartTriaging();
        bug.Duplicate();
        bug.ReturnToTriaging();
        bug.NotReproducible();
        Assert.AreEqual(State.Closed, bug.CurrentState);
    }
}
