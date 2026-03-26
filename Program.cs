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
    app.MapOpenApi("/doc/{documentName}.json");

    app.MapScalarApiReference("/scalar",options =>
    {
        options.Title = "Api Funcional";        
        options.WithOpenApiRoutePattern("/doc/{documentName}.json");
        options.AddDocument("v1", "Api Funcional V1");
        options.WithTheme(ScalarTheme.Default);

        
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