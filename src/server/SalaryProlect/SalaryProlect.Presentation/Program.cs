using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Persistence.Extensions;
using SalaryProlect.Application.Extensions;
using SalaryProlect.Application.Infrastructure.Authentication;
using SalaryProlect.Presentation.Extensions;
using SalaryProlect.Presentation.Middlewares;
using SalaryProlect.Presentation.Utils.SwaggerFilters;
using Swashbuckle.AspNetCore.Annotations;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services
    .AddPersistence(builder.Configuration)
    .AddApplication(builder.Configuration)
    .AddPresentation(builder.Configuration);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});;

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
    c.DocumentFilter<RemoveApiPrefixFilter>();
    c.EnableAnnotations();

});

builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

    });
    
}

app.UseRouting();

app.ApplyMigrations();

app.UseCors("AllowFrontendApp");

app.UseAuthorization();

app.Use((context, next) =>
{
    var actionLogService = context.RequestServices.GetRequiredService<IActionLogService>();   
    return new ActionLoggingMiddleware(next).InvokeAsync(context, actionLogService);
});

app.MapControllers();

app.Run();