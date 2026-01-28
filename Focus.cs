using TUnit.Core.Interfaces;

using TUnitFocus;

[assembly: FocusAssembly]

namespace TUnitFocus;

public class FocusAttribute : Attribute;

public class FocusAssemblyAttribute : SkipAttribute
{
  static TestContext[] FocusedTests = [];

  public FocusAssemblyAttribute() : base("This test is not focused")
  {
  }

  [After(TestDiscovery)]
  public static void AfterTestDiscovery(TestDiscoveryContext context)
  {
    FocusedTests = context.AllTests.Where(HasFocusAttribute).ToArray();
  }

  public override Task<bool> ShouldSkip(TestRegisteredContext context)
  {
    // Run all tests if no tests are focused
    if (FocusedTests.Length == 0)
    {
      return Task.FromResult(false);
    }

    // Run because it's a dependency of a focused test
    if (IsDependencyOfFocusedTest(context.TestContext))
    {
      return Task.FromResult(false);
    }

    return Task.FromResult(!HasFocusAttribute(context.TestContext));
  }

  static bool HasFocusAttribute(TestContext test)
    => test.Metadata.TestDetails.Attributes.HasAttribute<FocusAttribute>();

  static bool IsDependencyOfFocusedTest(TestContext test)
    => FocusedTests.SelectMany(x => x.Dependencies.DependsOn.Select(y => y.TestId))
                   .Contains(test.Metadata.TestDetails.TestId);
}
