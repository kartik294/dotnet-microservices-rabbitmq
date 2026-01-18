# .NET Microservices with RabbitMQ

This repository contains a hands-on microservices prototype built using .NET and RabbitMQ to understand event-driven architecture.

## Services
- **AuthService** – Authentication & JWT (HTTP)
- **UserService** – User data service (HTTP)
- **PaymentService** – Publishes payment events to RabbitMQ
- **OrderService** – Consumes payment events from RabbitMQ

## Architecture
- Synchronous communication: HTTP
- Asynchronous communication: RabbitMQ (Publisher–Consumer)

## Event Flow
1. PaymentService processes payment
2. Publishes `PaymentCompleted` event to RabbitMQ
3. OrderService consumes event and updates order status

## Tech Stack
- .NET 8
- RabbitMQ
- REST APIs
- Event-driven microservices

## How to Run
1. Start RabbitMQ (local or Docker)
2. Run OrderService
3. Run PaymentService
4. Call Payment API

## Learning Focus
- Microservice boundaries
- Async communication
- RabbitMQ integration
- Real-world debugging (ports, DTOs, dependencies)

> This project is a learning-focused prototype, not a production system.
