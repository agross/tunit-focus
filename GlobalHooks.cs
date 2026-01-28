namespace TUnitFocus;

public class GlobalHooks
{
  [After(TestSession)]
  public static async Task After()
  {
    await Assert.That(ShouldNotRun.NumberOfCalls).IsEqualTo(0);
    await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(0);
    await Assert.That(TransitiveUnfocused.NumberOfCalls).IsEqualTo(0);
  }
}
