using ECommerce.API.DI;
using ECommerce.API.Middleware;
using ECommerce.Application;
using ECommerce.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();



builder.Services.AddApiServices(builder.Configuration);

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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();


}
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
