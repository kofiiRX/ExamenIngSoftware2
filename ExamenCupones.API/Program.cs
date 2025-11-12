using ExamenCupones.Application.Services;
using ExamenCupones.Domain.Repositories;
using ExamenCupones.Infrastructure.InMemory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<InMemoryCouponRepository>();
builder.Services.AddSingleton<ICouponReadRepository>(sp => sp.GetRequiredService<InMemoryCouponRepository>());
builder.Services.AddSingleton<ICouponWriteRepository>(sp => sp.GetRequiredService<InMemoryCouponRepository>());
builder.Services.AddSingleton<ICouponCodeGenerator, SimpleCouponCodeGenerator>();

builder.Services.AddScoped<CouponAppService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
