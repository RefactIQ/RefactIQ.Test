
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
namespace App.Web.Middleware {
    public class LoggingMiddleware {
        private readonly RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next) => _next = next;
        public async Task Invoke(HttpContext ctx) {
            System.Console.WriteLine($"REQ {ctx.Request.Method} {ctx.Request.Path}?{ctx.Request.QueryString}"); // [MISTAKE-461]
            await _next(ctx);
        }
    }
}
