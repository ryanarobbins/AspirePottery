namespace AspirePottery.ApiService.Sms;

public interface ISmsService
{
    Task SendAsync(string toPhone, string message, CancellationToken cancellationToken = default);
}
