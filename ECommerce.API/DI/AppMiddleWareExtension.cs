using Serilog;

namespace ECommerce.API.DI
{
    using Scalar.AspNetCore;
    using Serilog.Context;

    public static class AppMiddleWareExtension
    {
        public static WebApplication AddAppMeddleWare(this WebApplication app)
        {

            app.MapScalarApiReference();
            app.Use(async (context, next) =>
            {
                using var requestLog = LogContext.PushProperty("RequestId", context.TraceIdentifier);
                await next(context);
            });
            app.UseSerilogRequestLogging();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();


            }
            app.UseCors("AllowAll");
            app.UseExceptionHandler();
            app.UseStatusCodePages();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            Log.Logger.Information("Application Try to open .......");
            app.Run();
            Log.Logger.Information("Application Now Working fine .......");

            return app;
        }
    }
}
