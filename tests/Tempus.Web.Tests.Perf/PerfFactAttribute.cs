namespace Tempus.Web.Tests.Perf;

/// <summary>
/// A [Fact] that is skipped unless the environment variable TEMPUS_RUN_PERF=1 is set,
/// so performance tests never run by default (local, CI or docker build).
/// </summary>
public sealed class PerfFactAttribute : FactAttribute
{
    public PerfFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("TEMPUS_RUN_PERF") != "1")
            Skip = "Performance tests are skipped by default. Set TEMPUS_RUN_PERF=1 to run them.";
    }
}
