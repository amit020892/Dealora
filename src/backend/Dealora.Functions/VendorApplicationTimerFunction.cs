using Dealora.Api.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Dealora.Functions;

public sealed class VendorApplicationTimerFunction(
    VendorApplicationBatchProcessor processor,
    ILogger<VendorApplicationTimerFunction> logger)
{
    [Function("ProcessVendorApplications")]
    public async Task Run(
        [TimerTrigger("0 */1 * * * *", UseMonitor = true)] TimerInfo timer,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Vendor application processing started at {Timestamp}. IsPastDue={IsPastDue}",
            DateTimeOffset.UtcNow,
            timer.IsPastDue);

        await processor.ProcessBatchAsync(cancellationToken);
    }
}
