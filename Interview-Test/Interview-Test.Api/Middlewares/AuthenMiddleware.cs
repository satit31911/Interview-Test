using System.Security.Cryptography;
using System.Text;

namespace Interview_Test.Middlewares;

public class AuthenMiddleware : IMiddleware
{
    private const string hashedKey = "a94ee01421fb835a28849ac919b06c727a68a179e6af9d45766951fb67a0296700d743422877404ab3e4df53baa0c20174128aac5150d821be1f4e52b9155e80";

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var apiKeyHeader = context.Request.Headers["x-api-key"].FirstOrDefault();

        if (string.IsNullOrEmpty(apiKeyHeader))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key is missing");
            return;
        }

        using (var sha512 = SHA512.Create())
        {
            var bytes = Encoding.UTF8.GetBytes(apiKeyHeader);
            var hashBytes = sha512.ComputeHash(bytes);

            var incomingHash = Convert.ToHexString(hashBytes);

            if (!string.Equals(incomingHash, hashedKey, StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized: Invalid API Key");
                return;
            }
        }

        await next(context);
    }
}