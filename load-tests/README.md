# Load tests

Three ASP.NET Core applications built on YetAnotherBusWrapper, the Azure
infrastructure they run on, and two k6 tests. Terms follow the
[glossary](../GLOSSARY.md).

- The **smoke test** runs from your machine. It checks that one message
  reaches its consumer through the queue, and one through the topic.
- The **performance test** runs from Azure Container Instances. It sends 50
  requests per second for 1 hour, split evenly between the queue and the
  topic.

The performance test fails when 1% of requests fail or the p95 request
duration reaches 500 ms. Its rate and duration are constants in
`k6/performance-test.js`.

## Prerequisites

- PowerShell 7 and the .NET 10 SDK.
- Azure CLI with Bicep (`az bicep install`), signed in with `az login`. Your
  account must be able to create resource groups and role assignments.
- k6 2.4.0 or later for the smoke test, on `PATH` or passed with `-K6Path`.

Behind a proxy, allow `login.microsoftonline.com`, `management.azure.com`,
`aka.ms`, `downloads.bicep.azure.com`, `api.ipify.org`, `api.nuget.org`,
`*.azurewebsites.net` and `*.file.core.windows.net`.

## Deploy

Review `infra/main.bicepparam`, then run:

```powershell
./deploy/deploy-infra.ps1
./deploy/deploy-apps.ps1
```

Only your public IP address can reach the applications, plus the k6 subnet
for the Sender API. There is no other access control on the endpoints. If
your IP address changes, run `deploy-infra.ps1` again, or pass an address
with `-ClientIpAddress`.

The applications authenticate to Service Bus with managed identity and
create the queue, topic and subscription when they start.

Each application runs on its own App Service plan. Remove the environment
when you finish, because the plans cost money while they exist.

## Run the tests

```powershell
./deploy/run-smoke-test.ps1
./deploy/run-performance-test.ps1
```

If the performance test script stops early, k6 keeps running in Azure.
Collect the results with:

```powershell
./deploy/run-performance-test.ps1 -Resume
```

The script writes these files to `k6/results`, prefixed with the run name:

- `.log`, `-summary.json` and `-dashboard.html`: the k6 output.
- `-gc-before.json` and `-gc-after.json`: heap statistics of each
  application around a forced garbage collection.

## Look for memory leaks

Compare the `after` heap figures in `-gc-before.json` and `-gc-after.json`.
They exclude memory that was only waiting to be collected, so clear growth
points to objects that are still referenced. Warm-up causes a small rise.

For trends during the test, run `queries/performance-test-summary.kql` in
the Log Analytics workspace, with `startTime` and `endTime` set to the test
period. It compares the first and last 15 minutes: memory, CPU, timers,
throughput, latency and Service Bus backlog.

You can also force a collection at any time with `POST /diagnostics/gc` on
any of the applications.

## Remove the environment

```powershell
./deploy/remove-infra.ps1
```

The script lists the resources and asks for confirmation. `-Force` skips the
question. Local files in `k6/results` stay.
