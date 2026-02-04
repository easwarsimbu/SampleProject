namespace StatsApi;

public static class AppMetadata
{
    public static string Version => Environment.GetEnvironmentVariable("APP_VERSION") ?? "1.0.0";
    public static string GitSha => Environment.GetEnvironmentVariable("GIT_SHA") ?? "dev";
}
