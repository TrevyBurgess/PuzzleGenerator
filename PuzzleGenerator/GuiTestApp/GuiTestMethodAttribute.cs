using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.VisualStudio.TestTools.UnitTesting.AppContainer;

namespace GuiTestApp
{
    /// <summary>
    /// Runs a GUI test on the app's UI thread. Reports <see cref="UnitTestOutcome.Inconclusive"/>
    /// when executed in a plain testhost (e.g. <c>dotnet test</c>), where no
    /// dispatcher or window exists — GUI tests only run inside the packaged
    /// GuiTestApp via Visual Studio Test Explorer or <c>dotnet run</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class GuiTestMethodAttribute : UITestMethodAttribute
    {
        public GuiTestMethodAttribute(
            [CallerFilePath] string callerFilePath = "",
            [CallerLineNumber] int callerLineNumber = 0)
            : base(callerFilePath, callerLineNumber)
        {
        }

        public override Task<TestResult[]> ExecuteAsync(ITestMethod testMethod)
        {
            if (DispatcherQueue is null)
            {
                return Task.FromResult(
                    new[]
                    {
                        new TestResult
                        {
                            Outcome = UnitTestOutcome.Inconclusive,
                            TestFailureException = new AssertInconclusiveException(
                                "GUI tests only run inside the packaged GuiTestApp."),
                        },
                    });
            }
            return base.ExecuteAsync(testMethod);
        }
    }
}
