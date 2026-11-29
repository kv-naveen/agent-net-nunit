using NUnit.Framework;

namespace ReportPortal.NUnitExtension.Mtp.Tests;

[TestFixture]
public class MtpSmokeTests
{
    [Test]
    public void Passing_test_is_discovered_and_executed_by_mtp()
    {
        Assert.That(2 + 2, Is.EqualTo(4));
    }

    [Test]
    public void Second_passing_test_is_reported_independently()
    {
        Assert.That("ReportPortal", Does.StartWith("Report"));
    }

    [Test]
    public void Failing_test_is_available_for_failure_reporting()
    {
        Assert.That(2 + 2, Is.EqualTo(5));
    }
}
