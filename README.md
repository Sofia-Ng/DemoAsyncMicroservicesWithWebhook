# Demo Async Microservices with Webhook

A professional demo project built with **.NET 8** that showcases an **asynchronous microservices architecture** using **RabbitMQ** and **Webhooks**.  
This project demonstrates how multiple microservices can communicate through event-driven messaging, ensuring loose coupling and high scalability.

---

## Overview

The system consists of several independent microservices (Order API, Product API, Email Notification Webhook, etc.) communicating asynchronously via **RabbitMQ**.  
When a new order event is published, other services react to it without direct dependencies — illustrating a clean, event-driven design commonly used in modern distributed systems.

---

## Architecture Highlights

- **.NET 8 Microservices** – Each service runs independently with its own controller and data flow.  
- **RabbitMQ Integration** – Enables asynchronous communication between services through event publishing and consuming.  
- **Webhook Notification** – The EmailNotificationWebhook service demonstrates outbound event delivery via HTTP Webhook.  
- **Docker Compose Support** – Easily run all services and dependencies (including RabbitMQ) in containers.  
- **Scalable Design** – Ready to extend with new services, message types, or event consumers.

---

## Technologies Used

- **C# / .NET 8**
- **RabbitMQ**
- **MassTransit**
- **ASP.NET Core Web API**
- **Docker & Docker Compose**
- **Entity Framework Core (optional, if used in DB layer)**

---

## Learning Objectives

This project was designed to:
- Explore **asynchronous communication patterns** in distributed systems.  
- Practice **event-driven microservices** using RabbitMQ.  
- Demonstrate **Webhook integration** for external notifications.  
- Build a **scalable and maintainable architecture** for future real-world applications.

---

## How to Run

1. Clone the repository  
   ```bash
   git clone https://github.com/Sofia-Ng/DemoAsyncMicroservicesWithWebhook.git
   cd DemoAsyncMicroservicesWithWebhook
