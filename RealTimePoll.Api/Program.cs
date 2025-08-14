using RealTimePoll.Api.Hubs;
using RealTimePoll.Infrastructure.DependencyInjection;
using RealTimePoll.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Thêm HttpContextAccessor cho cookie management
builder.Services.AddHttpContextAccessor();

// Đăng ký UserService
builder.Services.AddScoped<UserService>();

// CORS cho phép frontend kết nối (tuỳ chỉnh origin của bạn)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .SetIsOriginAllowed(_ => true); // Cho phép mọi origin (dev)
    });
});

builder.Services.AddSignalR();

// Đăng ký Infrastructure (repo + PollService)
builder.Services.AddInfrastructure();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

app.MapControllers();
app.MapHub<PollHub>("/pollHub");

app.Run();
