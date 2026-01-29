namespace TUnitFocus;

[Focus]
public class ClassFocusNoDeps
{
  public static int NumberOfCalls;

  [Test]
  public void ShouldRun()
  {
    NumberOfCalls++;
  }
}

public class MethodFocusNoDeps
{
  public static int NumberOfCalls;

  [Test]
  [Focus]
  public void ShouldRun()
  {
    NumberOfCalls++;
  }

  [Test]
  public void ShouldNotRun()
  {
    NumberOfCalls++;
  }
}

public class DependencyOfEverything
{
    public static int NumberOfCalls;

    [Test]
    public void RunsBecauseEveryoneDepends()
    {
        NumberOfCalls++;
    }
}

[DependsOn<DependencyOfEverything>]
[Focus]
public class ClassFocusWithClassDependency
{
    [Test]
    public async Task RunsAfterDep()
    {
        await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(1);
    }
}

[Focus]
public class ClassFocusWithMethodDependency
{
    [Test]
    [DependsOn<DependencyOfEverything>]
    public async Task RunsAfterDep()
    {
        await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(1);
    }
}

[DependsOn<DependencyOfEverything>]
public class TestFocusWithClassDependency
{
    [Test]
    [Focus]
    public async Task RunsAfterDep()
    {
        await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(1);
    }

    [Test]
    public void ShouldNotRun()
    {
        Assert.Fail("Not focused");
    }
}

public class TestFocusWithMethodDependency
{
    [Test]
    [Focus]
    [DependsOn<DependencyOfEverything>]
    public async Task RunsAfterDep()
    {
        await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(1);
    }

    [Test]
    public void ShouldNotRun()
    {
        Assert.Fail("Not focused");
    }
}

[DependsOn<DependencyOfEverything>]
public class TransitiveUnfocused
{
    public static int NumberOfCalls;

    [Test]
    public async Task Runs()
    {
        NumberOfCalls++;
        await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(1);
    }
}

[Focus]
[DependsOn<TransitiveUnfocused>]
public class TransitiveFocused1
{
    [Test]
    public async Task RunsAfterDeps()
    {
        using (Assert.Multiple())
        {
            await Assert.That(TransitiveUnfocused.NumberOfCalls).IsEqualTo(1);
            await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(1);
        }
    }
}

[Focus]
public class TransitiveFocused2
{
    [Test]
    [DependsOn<TransitiveUnfocused>]
    public async Task RunsAfterDeps()
    {
        using (Assert.Multiple())
        {
            await Assert.That(TransitiveUnfocused.NumberOfCalls).IsEqualTo(1);
            await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(1);
        }
    }
}
