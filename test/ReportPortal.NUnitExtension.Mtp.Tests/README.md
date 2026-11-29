# NUnit + Microsoft.Testing.Platform integration smoke test

This project is deliberately separate from the legacy NUnit Engine integration
tests. It uses the package versions and runner properties confirmed in the
modern Windows test project:

- NUnit 4.4.0
- NUnit3TestAdapter 5.2.0
- Microsoft.NET.Test.Sdk 18.0.1
- Microsoft.Testing.Platform 1.9.1
- Microsoft.Testing.Extensions.Retry / TrxReport 1.9.1

The project reference alone does not import the agent NuGet package's MSBuild
targets. The explicit import of ReportPortal.NUnit.targets stages
ReportPortal.addins in the test output, matching the extension-discovery
setup used by the packaged agent.

Run on Windows with the same MTP invocation used by the consumer project:

    dotnet run -- --report-trx --report-trx-filename TestResult.trx --results-directory __trx_reports --no-progress

The three sample cases intentionally include two passing tests and one failing
test. The failure is a reporting fixture, not an expected green test run.

This first pass establishes whether the MTP-hosted NUnit adapter discovers and
executes tests with the existing agent assembly and addins file present. It
does not, by itself, prove that ReportPortalListener.OnTestEvent receives
events or that a ReportPortal launch is created. Those are the next assertions
to add after observing the runner's actual event path.
