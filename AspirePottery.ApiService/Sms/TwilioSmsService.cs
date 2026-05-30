namespace AspirePottery.ApiService.Sms;

/// <summary>
/// Production SMS service backed by Twilio.
///
/// To activate, add the following to your AppHost for the cloud environment
/// and ensure the apiservice receives the configuration:
///
///   appsettings.json (or secrets / environment variables):
///   {
///     "Sms": {
///       "AccountSid":  "ACxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
///       "AuthToken":   "your_auth_token",
///       "FromNumber":  "+15551234567"
///     }
///   }
///
/// Add the Twilio NuGet package to ApiService:
///   dotnet add AspirePottery.ApiService package Twilio
///
/// Then replace the stub body below with:
///   TwilioClient.Init(_accountSid, _authToken);
///   await MessageResource.CreateAsync(
///       to:   new PhoneNumber(toPhone),
///       from: new PhoneNumber(_fromNumber),
///       body: message);
/// </summary>
public class TwilioSmsService(IConfiguration config, ILogger<TwilioSmsService> logger) : ISmsService
{
    private readonly string _accountSid  = config["Sms:AccountSid"]  ?? throw new InvalidOperationException("Sms:AccountSid is required");
    private readonly string _authToken   = config["Sms:AuthToken"]   ?? throw new InvalidOperationException("Sms:AuthToken is required");
    private readonly string _fromNumber  = config["Sms:FromNumber"]  ?? throw new InvalidOperationException("Sms:FromNumber is required");

    public Task SendAsync(string toPhone, string message, CancellationToken cancellationToken = default)
    {
        // TODO: replace with real Twilio call (see class summary above)
        logger.LogWarning(
            "TwilioSmsService is a stub. Would have sent to {Phone}: {Message}",
            toPhone, message);

        return Task.CompletedTask;
    }
}
