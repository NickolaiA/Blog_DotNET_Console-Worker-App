using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public sealed class App : BackgroundService
{
    private readonly ILogger<App> _logger;
    private readonly IEmailService _email;
    private readonly AppSettings _settings;

    public App(ILogger<App> logger, IEmailService email, IOptions<AppSettings> settings)
    {
        _logger = logger;
        _email = email;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Worker starting in {Environment}",
            Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production");

        if (!string.IsNullOrWhiteSpace(_settings.TestRecipient))
        {
            try
            {
                await _email.SendAsync(
                    _settings.Smtp.From,
                    _settings.TestRecipient,
                    "Hello from worker",
                    "This is a test email sent by the worker.");
                _logger.LogInformation("Test email sent to {Recipient}", _settings.TestRecipient);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send test email");
            }
        }
        else
        {
            _logger.LogWarning("No TestRecipient configured; skipping email send.");
        }

        _logger.LogInformation("Worker finished; shutting down.");
    }
}
