namespace TUnitFocus;

public class GlobalHooks
{
    [After(TestSession)]
    public static async Task After(TestSessionContext c)
    {
        // How to assert 14 total, 0 failed, 4 skipped and 10 successful tests on
        // TestSessionContext?

        using (Assert.Multiple())
        {
            // This breaks dotnet run.
            //
            await Assert.That(ShouldNotRun.NumberOfCalls).IsEqualTo(0);
            await Assert.That(DependencyOfEverything.NumberOfCalls).IsEqualTo(1);
            await Assert.That(TransitiveUnfocused.NumberOfCalls).IsEqualTo(1);

            await Assert.That(ClassFocusNoDeps.NumberOfCalls).IsEqualTo(1);
            await Assert.That(MethodFocusNoDeps.NumberOfCalls).IsEqualTo(1);
        }
    }
}
