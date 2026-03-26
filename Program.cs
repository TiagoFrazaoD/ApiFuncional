using APIFuncional.Configuration;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddApiConfig()
        .AddCorsConfig()
        .AddDbOpenAPiConfig()
        .AddDbContextConfig()
        .AddIdentityConfig();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Theme = ScalarTheme.BluePlanet;
    });

    app.UseCors("Development");
}
else 
{     
    app.UseCors("Production"); 
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();