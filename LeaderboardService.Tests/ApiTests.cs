[assembly: Parallelizable(ParallelScope.Fixtures)]

namespace LeaderboardService.Tests;

public abstract class ApiTests
{
    protected TestApi Api { get; private set; } = null!;

    [SetUp]
    public void StartApi()
    {
        Api = new TestApi();
    }

    [TearDown]
    public void StopApi()
    {
        Api.Dispose();
    }
}
