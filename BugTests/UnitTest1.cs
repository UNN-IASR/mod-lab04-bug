// Copyright 2022 GHA Test Team
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class BugTests
{
  // Тест 1: нач. состояние — Open
  [TestMethod]
  public void InitialState_IsOpen()
  {
    var bug = new Bug();
    Assert.AreEqual(State.Open, bug.CurrentState);
  }

  // Тест 2: после Assign -> Triage
  [TestMethod]
  public void Assign_MovesToTriage()
  {
    var bug = new Bug();
    bug.Assign();
    Assert.AreEqual(State.Triage, bug.CurrentState);
  }

  // Тест 3: Triage -> StartFix -> Fixing
  [TestMethod]
  public void StartFix_MovesToFixing()
  {
    var bug = new Bug();
    bug.Assign();
    bug.StartFix();
    Assert.AreEqual(State.Fixing, bug.CurrentState);
  }

  // Тест 4: Fixing -> Verify -> Resolved
  [TestMethod]
  public void Verify_MovesToResolved()
  {
    var bug = new Bug();
    bug.Assign();
    bug.StartFix();
    bug.Verify();
    Assert.AreEqual(State.Resolved, bug.CurrentState);
  }

  // Тест 5: Resolved -> Close -> Closed
  [TestMethod]
  public void Close_MovesToClosed()
  {
    var bug = new Bug();
    bug.Assign();
    bug.StartFix();
    bug.Verify();
    bug.Close();
    Assert.AreEqual(State.Closed, bug.CurrentState);
  }

  // Тест 6: NotABug -> Closed
  [TestMethod]
  public void NotABug_MovesToClosed()
  {
    var bug = new Bug();
    bug.Assign();
    bug.NotABug();
    Assert.AreEqual(State.Closed, bug.CurrentState);
  }

  // Тест 7: NotReproducible -> Closed
  [TestMethod]
  public void NotReproducible_MovesToClosed()
  {
    var bug = new Bug();
    bug.Assign();
    bug.NotReproducible();
    Assert.AreEqual(State.Closed, bug.CurrentState);
  }

  // Тест 8: Duplicate -> Closed
  [TestMethod]
  public void Duplicate_MovesToClosed()
  {
    var bug = new Bug();
    bug.Assign();
    bug.Duplicate();
    Assert.AreEqual(State.Closed, bug.CurrentState);
  }

  // Тест 9: WontFix -> Closed
  [TestMethod]
  public void WontFix_MovesToClosed()
  {
    var bug = new Bug();
    bug.Assign();
    bug.WontFix();
    Assert.AreEqual(State.Closed, bug.CurrentState);
  }

  // Тест 10: NeedsMoreInfo -> Open
  [TestMethod]
  public void NeedsMoreInfo_MovesToOpen()
  {
    var bug = new Bug();
    bug.Assign();
    bug.NeedsMoreInfo();
    Assert.AreEqual(State.Open, bug.CurrentState);
  }

  // Тест 11: VerifyFail -> Reopened
  [TestMethod]
  public void VerifyFail_MovesToReopened()
  {
    var bug = new Bug();
    bug.Assign();
    bug.StartFix();
    bug.Verify();
    bug.VerifyFail();
    Assert.AreEqual(State.Reopened, bug.CurrentState);
  }

  // Тест 12: Reopened -> Assign -> Triage
  [TestMethod]
  public void ReopenedAssign_MovesToTriage()
  {
    var bug = new Bug();
    bug.Assign();
    bug.StartFix();
    bug.Verify();
    bug.VerifyFail();
    bug.Assign();
    Assert.AreEqual(State.Triage, bug.CurrentState);
  }

  // Тест 13: Closed -> Reopen -> Reopened
  [TestMethod]
  public void Reopen_FromClosed_MovesToReopened()
  {
    var bug = new Bug();
    bug.Assign();
    bug.StartFix();
    bug.Verify();
    bug.Close();
    bug.Reopen();
    Assert.AreEqual(State.Reopened, bug.CurrentState);
  }

  // Тест 14: Reopened -> Close -> Closed
  [TestMethod]
  public void Close_FromReopened_MovesToClosed()
  {
    var bug = new Bug();
    bug.Assign();
    bug.StartFix();
    bug.Verify();
    bug.VerifyFail();
    bug.Close();
    Assert.AreEqual(State.Closed, bug.CurrentState);
  }

  // Тест 15: невалидный переход исключение
  [TestMethod]
  [ExpectedException(typeof(InvalidOperationException))]
  public void InvalidTransition_ThrowsException()
  {
    var bug = new Bug();
    bug.StartFix(); // нельзя из Open
  }
}
