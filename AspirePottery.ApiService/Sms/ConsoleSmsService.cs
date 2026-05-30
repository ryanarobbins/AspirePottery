namespace AspirePottery.ApiService.Sms;

/// <summary>
/// Local development SMS service. Messages are written to the application log,
/// which surfaces in the Aspire dashboard under the apiservice resource.
/// </summary>
public class ConsoleSmsService(ILogger<ConsoleSmsService> logger) : ISmsService
{
    public Task SendAsync(string toPhone, string message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "[SMS] To: {Phone} | Message: {Message}",
            toPhone, message);

        return Task.CompletedTask;
    }
}
