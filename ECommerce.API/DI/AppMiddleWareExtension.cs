using Serilog;

namespace ECommerce.API.DI
{
    public static class AppMiddleWareExtension
    {
        public static WebApplication AddAppMeddleWare(this WebApplication app)
        {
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
