using Employee_Management_API.Custom_MiddleWare;


namespace Employee_Management_API.Custom_MiddleWare
{
    public static class UseMiddleWareExtension
    {
        public static IApplicationBuilder MiddleWareExtension(this IApplicationBuilder app)
        {
             app.UseMiddleware<ExceptionHandlerMiddleware>();
            app.UseMiddleware<RequestLoggingMiddleware>();
            return app;
        }
    }
}
