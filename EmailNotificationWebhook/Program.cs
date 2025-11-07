using EmailNotificationWebhook.Consumer;
using EmailNotificationWebhook.Service;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddConsole();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<WebhookConsumer>();

    x.AddHttpClient<WebhookConsumer>();

    x.UsingRabbitMq((context, config) =>
    {
        config.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        config.ReceiveEndpoint("email-webhook-queue", e =>
        {
            e.ConfigureConsumer<WebhookConsumer>(context);
        });
    });
});
var app = builder.Build();

app.MapGet("/", () => "Hello World!");


app.MapPost("/email-webhook", ([FromBody] EmailDTO email, IEmailService emailService) =>
{
    string result =  emailService.sendEmail(email);
    return Task.FromResult(result);
});

app.MapPost("/test-publish", async ([FromServices] IBus bus) =>
{
    await bus.Publish(new EmailDTO("Test title", "Test content"));
    return "Published!";
});

app.Run();
