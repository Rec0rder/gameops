namespace GameOps.Api.Logging;

internal static partial class GameOpsLog
{
    [LoggerMessage(LogLevel.Information, Message = "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds} ms")]
    public static partial void LogRequestProcessed(this ILogger logger, string method, PathString path, int statusCode,
        long elapsedMilliseconds);
}