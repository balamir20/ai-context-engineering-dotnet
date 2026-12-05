using DealerPortal.Api.Security;
using DealerPortal.Application.Abstractions;
using DealerPortal.Application.Orders.Commands.CancelOrder;
using DealerPortal.Application.Orders.Commands.CreateOrder;
using DealerPortal.Infrastructure.Persistence;
using DealerPortal.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentDealer, CurrentDealer>();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddDbContext<DealerPortalDbContext>(o => o.UseInMemoryDatabase("DealerPortal"));
builder.Services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<DealerPortalDbContext>());
builder.Services.AddScoped<OrderService>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CancelOrderCommand>());
builder.Services.AddScoped<IValidator<CancelOrderCommand>, CancelOrderValidator>();
builder.Services.AddScoped<IValidator<CreateOrderCommand>, CreateOrderValidator>();
builder.Services.AddAuthentication("Demo").AddScheme<AuthenticationSchemeOptions, DemoAuthenticationHandler>("Demo", _ => { });
builder.Services.AddAuthorization();

var app = builder.Build();
// The sample uses fixed demonstration tokens. Do not expose it as a production API.
if (!app.Environment.IsDevelopment())
    throw new InvalidOperationException("DealerPortal is a local development sample. Use Development environment.");
using (var scope = app.Services.CreateScope())
    await SeedData.InitializeAsync(scope.ServiceProvider.GetRequiredService<DealerPortalDbContext>());
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
