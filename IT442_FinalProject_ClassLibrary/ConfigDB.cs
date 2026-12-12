using System;
using Microsoft.Extensions.Configuration;

namespace IT442_FinalProject_ClassLibrary
{
    public class ConfigDB
    {
        public static string GetMySqlConnectionString()
        {
            string? connectionString =
                Environment.GetEnvironmentVariable("MMABOOKS_CONNECTION");

            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                return connectionString;
            }

            string folder = AppContext.BaseDirectory;

            var builder = new ConfigurationBuilder()
                .SetBasePath(folder)
                .AddJsonFile("mySqlSettings.json",
                             optional: false,
                             reloadOnChange: true);

            return builder.Build().GetConnectionString("mySql")
                ?? throw new InvalidOperationException(
                    "MySQL connection string was not found.");
          }
      }
}
