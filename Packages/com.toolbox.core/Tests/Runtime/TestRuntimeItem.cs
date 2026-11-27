#nullable enable
namespace Toolbox.Core.Tests.PlayMode
{
    public class TestRuntimeItem : RuntimeItem<TestRuntimeItem>
    {
        public TestRuntimeSet? Set;

        protected override RuntimeSet<TestRuntimeItem> GetRuntimeSet()
        {
            return Set!;
        }
    }
}
