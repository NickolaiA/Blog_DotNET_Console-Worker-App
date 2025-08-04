using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

await Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, cfg) =>
    {
        // Extra configuration sources can be added here if needed.
        // Defaults already include: appsettings.json, appsettings.{Environment}.json,
        // user secrets (in Development), environment variables, and command-line args.
    })
    .ConfigureLogging((ctx, logging) =>
    {
        logging.ClearProviders();
        logging.AddSimpleConsole(options =>
        {
            options.TimestampFormat = "[yyyy-MM-ddTHH:mm:ssK] ";
            options.UseUtcTimestamp = true;
        });

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            var loggerSection = ctx.Configuration.GetSection("Logging:EventLog");
            var sourceName = loggerSection.GetValue<string>("SourceName");
            var logName = loggerSection.GetValue<string>("LogName") ?? "Application";

            if (!string.IsNullOrWhiteSpace(sourceName))
            {
                // Creating an EventLog source requires admin rights the first time.
                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, logName);
                }
            }

            logging.AddEventLog();
        }
    })
    .ConfigureServices((ctx, services) =>
    {
        services.Configure<AppSettings>(ctx.Configuration.GetSection(nameof(AppSettings)));

        services.AddTransient<IEmailService, EmailService>();
        services.AddTransient<ISmtpClient, SmtpClientWrapper>();

        services.AddHostedService<App>();
    })
    .RunConsoleAsync();
