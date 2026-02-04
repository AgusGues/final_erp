using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace ERP_SYSTEM.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public ErrorHandlingMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            try { await _next(context); }
            catch (System.Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = 500;
                var result = JsonSerializer.Serialize(new { Status = "fail", Message = ex.Message });
                await context.Response.WriteAsync(result);
            }
        }
    }
}
