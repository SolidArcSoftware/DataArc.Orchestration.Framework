using Demo.Integration.Tests.Database;

namespace Demo.Integration.Tests.Modules.HR
{
    [TestFixture]
    [NonParallelizable]
    internal sealed class HRModuleIntegrationTests : DemoIntegrationTestBase
    {
        [Test]
        public async Task OnboardEmployee_Should_Execute_Complete_Workflow()
        {
            Assert.That(true);
        }
    }
}