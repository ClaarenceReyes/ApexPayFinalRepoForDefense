using Npgsql;

namespace ApexPay;

internal static class DatabaseConfiguration
{
    public static string ConnectionString
    {
        get
        {
            string? value =
                Environment.GetEnvironmentVariable("APEXPAY_DB_CONNECTION");

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    "APEXPAY_DB_CONNECTION is missing. " +
                    "Configure it in Windows Environment Variables " +
                    "and restart Visual Studio.");
            }

            return value;
        }
    }
}