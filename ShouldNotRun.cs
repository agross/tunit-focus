namespace TUnitFocus;

public class ShouldNotRun
{
  public static int NumberOfCalls = 0;

  [Test]
  public void ShouldNotBeCalled()
  {
    NumberOfCalls++;
  }
}
