using Microsoft.Extensions.Configuration;

using Newtonsoft.Json;

using NodaTime;
using NodaTime.Serialization.JsonNet;

namespace PluralKit.Core;

public static class InitUtils
{
    public static void InitStatic()
    {
        Database.InitStatic();
    }

    public static IConfigurationBuilder BuildConfiguration(string[] args)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory());

        string? configFile = null;
        for (var i = 0; i < args.Length; i++)
        {
            if ((args[i] == "--config" || args[i] == "-c") && i + 1 < args.Length)
            {
                configFile = args[i + 1];
                break;
            }
        }

        if (configFile != null)
        {
            builder.AddJsonFile(configFile, optional: false, reloadOnChange: true);
        }
        else
        {
            builder.AddJsonFile("config.json", optional: true, reloadOnChange: true);

            var currentDir = Directory.GetCurrentDirectory();
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.Equals(currentDir.TrimEnd('/', '\\'), baseDir.TrimEnd('/', '\\'), StringComparison.OrdinalIgnoreCase))
            {
                var baseConfig = Path.Combine(baseDir, "config.json");
                if (File.Exists(baseConfig))
                    builder.AddJsonFile(baseConfig, optional: true, reloadOnChange: true);

                var parentConfig = Path.Combine(baseDir, "..", "config.json");
                if (File.Exists(parentConfig))
                    builder.AddJsonFile(Path.GetFullPath(parentConfig), optional: true, reloadOnChange: true);
            }

            builder.AddJsonFile("pluralkit.conf", optional: true, reloadOnChange: true);
        }

        return builder
            .AddEnvironmentVariables()
            .AddCommandLine(args);
    }

    public static JsonSerializerSettings BuildSerializerSettings() =>
        new JsonSerializerSettings().BuildSerializerSettings();

    public static JsonSerializerSettings BuildSerializerSettings(this JsonSerializerSettings settings)
    {
        settings.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
        return settings;
    }
}