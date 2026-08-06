using System.Text.Json;
using System.Net;

namespace TodoAPI.MiddleWare
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _Next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _Next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _Next(context);
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = new
                {
                    Success = false,
                    Message = "Unexpected error occurred. Please try again later.",
                    StatusCode = context.Response.StatusCode
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response) );
            }
        }
    }
}
