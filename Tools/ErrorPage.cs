using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Threading.Tasks;

namespace AriaPrint.Tools
{
    public static class ErrorPage
    {
        public static async Task WriteAsync(HttpContext http, int code)
        {
            var env = http.RequestServices.GetRequiredService<IWebHostEnvironment>();
            var html = await File.ReadAllTextAsync(Path.Combine(env.WebRootPath, "error.html"));

            http.Response.StatusCode = code;
            http.Response.ContentType = "text/html; charset=utf-8";
            await http.Response.WriteAsync(html.Replace("{{CODE}}", code.ToString()));
        }
    }
}