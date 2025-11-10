namespace ProjectManagementService.PL.Middlewares
{
    public class ApiVersionMiddleware
    {
        private readonly RequestDelegate _next;
        private const string HeaderName = "X-API-Version";

        public ApiVersionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();
            if (path is not null && (path.StartsWith("/swagger") || path == "/"))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.ContainsKey(HeaderName))
            {
                context.Request.Headers.Append(HeaderName, "1.0");
            }

            await _next(context);
        }
    }
}
