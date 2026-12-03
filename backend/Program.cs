using Microsoft.AspNetCore.Mvc;
using ImageMagick;
using backend.Services;
using backend.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IFileConverter, ImageConversionService>();
builder.Services.AddScoped<IFileConverter, DocumentConversionService>();
builder.Services.AddScoped<ConversionFactory>();

// Enable cross-origin requests (CORS) for React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("ReactFrontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/api/health", () =>
{
    return Results.Ok(new 
    {
        status = "Healthy",
        service = "File Converter API",
    });
});

app.MapPost("/api/convert", async (
    [FromForm] IFormFile file,
    [FromForm] string targetFormat,
    ConversionFactory conversionFactory
    ) =>
{
    if (file.Length == 0)
    {
        return Results.BadRequest("No file uploaded.");
    }

    try
    {
        using var inputStream = file.OpenReadStream();

        ConversionResult result =
            await conversionFactory.ConvertAsync(
                inputStream,
                file.FileName,
                targetFormat
            );

        return Results.File(
            result.Data,
            result.ContentType,
            result.FileName
        );
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
    catch (MagickException)
    {
        return Results.BadRequest(
            "Unable to process the uploaded image."
        );
    }
    catch (TimeoutException)
    {
        return Results.Problem(
            "File conversion timed out.",
            statusCode: 504
        );
    }
    catch (Exception)
    {
        return Results.Problem(
            "An error occurred during file conversion.",
            statusCode: 500
        );
    }
})
.DisableAntiforgery();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}