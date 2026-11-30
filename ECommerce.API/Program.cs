using ECommerce.API.DI;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging();

builder.Services.AddApiServices(builder.Configuration);

try
{
    var app = builder.Build();
    app.AddAppMeddleWare();
   


}
catch (Exception ex)
{
    Log.Logger.Error(ex, "Application has been stopped ...");
}
finally
{
    Log.CloseAndFlush();
}






//builder.Services.AddProblemDetails(options =>{

//options.CustomizeProblemDetails = (context) =>
//{
//    context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
//    context.ProblemDetails.Extensions.Add("requestID", context.HttpContext.TraceIdentifier);
//};

//});
//builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


//// Register Clean Architecture layers
//builder.Services.AddApplicationServices();
//builder.Services.AddInfrastructureServices(builder.Configuration);