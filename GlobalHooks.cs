namespace TUnitFocus;

public class GlobalHooks
{
    [After(TestSession)]
    public static async Task After(TestSessionContext c)
    {
        // How to assert 11 total, 0 failed, 3 skipped and 8 successful tests on
        // TestSessionContext?

        using (Assert.Multiple())
        {
            // This breaks dotnet run.
            //
            // await Assert.That(ShouldNotRun.NumberOfCalls).IsEqualTo(1);
            // await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(1);
            // await Assert.That(TransitiveUnfocused.NumberOfCalls).IsEqualTo(1);
        }
    }
}
