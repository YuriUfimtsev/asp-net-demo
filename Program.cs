using FluentValidation;
using Helpdesk;
using Microsoft.EntityFrameworkCore;

if (args is ["--explain-di"])
{
    ConstructorDemo.Run();
    return;
}

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<HelpdeskDb>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Helpdesk")));
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<IValidator<CreateTicket>, CreateTicketValidator>();
builder.Services.Configure<QueueReportOptions>(builder.Configuration.GetSection("QueueReport"));
builder.Services.AddHostedService<QueueReporter>();

var app = builder.Build();
app.UseRouting();
app.UseMiddleware<RequestLogMiddleware>();
app.MapControllers();
await app.RunAsync();
