using Exam1Ver6.Application.DTO;
using Exam1Ver6.Application.Handlers;
using Exam1Ver6.Application.Querry;
using Exam1Ver6.Entities.DB;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        path: Path.Combine("logs", $"Log-{DateTime.Now:yyyyMMdd}.txt"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: null)
    .CreateLogger();

builder.Host.UseSerilog();


builder.Services.AddControllers()
    .AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddTransient<IRequestHandler<GetBookedTicketQuery, GetBookedTicketResponse>, GetBookedTicketQueryHandler>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=Exam1Ver6;Trusted_Connection=True;MultipleActiveResultSets=true";
builder.Services.AddDbContext<TicketDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.ContentType = "application/problem+json";
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (exception is Exam1Ver6.Application.Handler.CustomProblemDetailsException pde)
        {
            context.Response.StatusCode = pde.Status;
            await context.Response.WriteAsJsonAsync(new
            {
                title = pde.Title,
                detail = pde.Detail,
                status = pde.Status
            });
        }
        else
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "Internal Server Error",
                detail = "An unexpected error occurred.",
                status = 500
            });
        }
    });
});

app.Run();