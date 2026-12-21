# 🛒 EcommerceDDD

An experimental full-stack application showcasing cutting-edge technologies and architectural patterns for building scalable e-commerce systems.

📝 The design decisions behind this project are explained in a [blog series](https://falberthen.github.io/posts/ecommerceddd-pt1/).

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet) ![Angular](https://img.shields.io/badge/Angular-21-DD0031?logo=angular)  ![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker) [![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

![Build](https://github.com/falberthen/ecommerceddd/actions/workflows/ecommerceddd-build.yml/badge.svg) ![E2E](https://github.com/falberthen/ecommerceddd/actions/workflows/e2e-cypress.yml/badge.svg) ![GitHub Issues](https://img.shields.io/github/issues/falberthen/ecommerceddd)


⭐ **If you find this project useful, please consider giving it a star!** It helps others discover the project.  

[![GitHub stars](https://img.shields.io/github/stars/falberthen/EcommerceDDD?style=social)](https://github.com/falberthen/EcommerceDDD/stargazers)

<br/>

<p align="center">
  <img src="https://raw.githubusercontent.com/falberthen/EcommerceDDD/master/images/ecommerceddd-1.gif" width="600" alt="Demo 1"/>
</p>

<p align="center">
  <img src="https://raw.githubusercontent.com/falberthen/EcommerceDDD/master/images/ecommerceddd-2.gif" width="600" alt="Demo 2"/>
</p>

<p align="center">
  <img src="https://raw.githubusercontent.com/falberthen/EcommerceDDD/master/images/ecommerceddd-3.gif" width="600" alt="Demo 3"/>
</p>

---

## 🏗️ Architecture

### High-Level Overview

<p align="center">
  <img src="https://raw.githubusercontent.com/falberthen/EcommerceDDD/master/docs/diagrams/hl-architecture.png" alt="High-Level Architecture"/>
</p>

### Detailed Architecture

<p align="center">
  <img src="https://raw.githubusercontent.com/falberthen/EcommerceDDD/master/docs/diagrams/detailed-architecture.png" alt="Detailed Architecture"/>
</p>

---

## 📁 Project Structure

```
├── Core                    # Building blocks and abstractions
├── Core.Infrastructure     # Shared infrastructure implementations
│
├── Crosscutting
│   ├── ServiceClients      # Kiota-generated HTTP clients
│   ├── ApiGateway          # Ocelot API Gateway
│   ├── SignalR             # Real-time communication
│   └── IdentityServer      # Authentication & authorization
│
├── Services
│   ├── CustomerManagement
│   ├── InventoryManagement
│   ├── OrderProcessing
│   ├── PaymentProcessing
│   ├── ProductCatalog
│   ├── QuoteManagement
│   └── ShipmentProcessing
│
├── SPA                     # Angular frontend
└── docker-compose          # Container orchestration
```


| Layer | |
|-------|-------------|
| **Core** | Defines building blocks and abstractions used across all projects, such as the aggregate root, value object and repository contracts, shaped around event sourcing with Marten. |
| **Core.Infrastructure** | Shared infrastructure abstractions and implementations for all microservices, such as authentication, messaging with Wolverine (inbox/outbox) and event sourcing with Marten. |
| **Crosscutting** | Projects that cross-cut all microservices: `IdentityServer`, `API Gateway`, `SignalR` for real-time order updates, and `ServiceClients` with Kiota-generated HTTP clients. |
| **Services** | Backend microservices, each self-contained with its own API, Application, Domain and Infrastructure, with use cases sliced by feature inside Application. |
| **SPA** | Lightweight Angular-based Single Page Application. |

<br/>

### Microservice Structure

Each microservice is self-contained with its own API, Application, Domain and Infrastructure, with use cases sliced by feature inside Application.

```
├── EcommerceDDD.ProductCatalog
│   ├── API              # RESTful endpoints
│   ├── Application      # Use cases, commands & queries
│   ├── Domain           # Aggregates, entities, domain events
│   └── Infrastructure   # Data persistence & external integrations
```

---

## 🔗 Service Communication

#### External Communication (SPA → Backend)

- The **API Gateway** routes requests to the microservices with [Ocelot](https://github.com/ThreeMammals/Ocelot), and [Koalesce](https://github.com/falberthen/Koalesce) merges their OpenAPI documents into a single spec.
- **Kiota** generates typed TypeScript clients from this unified spec.
- The Angular SPA communicates through the **API Gateway** using the clients.
- Order status updates are pushed by the **SignalR** hub, which the SPA also reaches through the **API Gateway**.

#### Internal Communication (Service-to-Service)

- **Synchronous:** microservices call each other directly using **Kiota-generated typed HTTP clients**.
- **Asynchronous:** messaging runs on [Wolverine](https://wolverinefx.net). The `OrderSaga` in `OrderProcessing` sends commands to the `payments.commands` and `shipments.commands` **Kafka** topics. `PaymentProcessing` and `ShipmentProcessing` answer with integration events on `payments.events` and `shipments.events`. Every topic is written through the durable outbox and read through the durable inbox. The saga's domain events travel over durable local queues.

---

## 🛠️ Tech Stack

### Backend

| Technology | Version |
|------------|---------|
| .NET | 10 |
| C# | 12 |
| Koalesce | 1.0.0-beta.10 |
| Ocelot | 25.0.0 |
| Marten | 9.30.0 |
| WolverineFx (Marten + Kafka) | 6.30.3 |
| Confluent Kafka | 2.15.0 |
| Entity Framework Core | 10.0.11 |
| Npgsql (PostgreSQL) | 10.0.3 |
| Duende IdentityServer | 8.0.6 |
| ASP.NET Data Protection | 10.0.11 |
| Microsoft Kiota | 2.0.0 |
| OpenTelemetry | 1.18.0 |
| xUnit | 2.9.3 |
| NSubstitute | 6.2.0 |
| Swashbuckle.AspNetCore.SwaggerUI | 10.2.3 |
| FluentResults | 4.0.0 |
| Mailpit (local e-mail inbox) | 1.31.2 |

### Frontend

| Technology | Version |
|------------|---------|
| angular | 21.1.3 |
| typescript | 5.9.3 |
| jest | 30.2.0 |
| @ng-bootstrap/ng-bootstrap | 20.0.0 |
| bootstrap | 5.3.5 |
| @fortawesome/angular-fontawesome | 4.0.0 |
| ngx-toastr | 19.0.0 |

---

## 🔌 Getting Started

### Running with Docker

**Backend only** — starts all microservices, databases, Kafka, and infrastructure:

```bash
docker compose up
```

**Backend + Frontend** — also builds and serves the Angular SPA at `http://localhost:4200`:

```bash
docker compose --profile frontend up
```

> 💡 **Tip:** You can also set `docker-compose.dcproj` as the startup project in Visual Studio for debugging.

> 📧 **E-mails:** new accounts must confirm their e-mail before signing in, but no real e-mail is sent. Every confirmation and password-reset message lands in the [Mailpit](https://mailpit.axllent.org/) inbox at `http://localhost:8025`.

> 🔍 **Local tools:** kafka-ui at `localhost:8080`, pgAdmin at `localhost:8081` and the Aspire dashboard at `localhost:18888`.

<br/>

### Running the SPA locally (with hot-reload)

If you prefer running the frontend outside Docker for development, start the backend with `docker compose up`, then:

```bash
cd src/EcommerceDDD.Spa
npm install
ng serve
```

The app will be available at `http://localhost:4200`.

<br/>

### Advanced: Regenerating Kiota Clients

Tool services are defined in `docker-compose.override.yml`, which Docker Compose loads automatically alongside `docker-compose.yml`. After the main stack is running, use one of the commands below:

| Command | What it generates |
| --- | --- |
| `docker compose --profile tools run regenerate-clients` | Both backend and frontend clients |
| `docker compose --profile tools run regenerate-backend-clients` | Backend C# clients only (`ServiceClients/Kiota/`) |
| `docker compose --profile tools run regenerate-frontend-clients` | Frontend TypeScript client only (`EcommerceDDD.Spa/src/app/clients/`) |

---

## 📧 Support & Contributing

- **Issues**: Report bugs or request features via [GitHub Issues](https://github.com/falberthen/EcommerceDDD/issues).
- **Contributing**: Contributions are welcome! Please read [CONTRIBUTING.md](https://github.com/falberthen/EcommerceDDD/blob/master/docs/CONTRIBUTING.md) before submitting PRs.

---

## 📄 License

This project is licensed under the terms of the [LICENSE](https://github.com/falberthen/EcommerceDDD/blob/master/LICENSE) file.

---

<p align="center">
  Made with ❤️ by <a href="https://github.com/falberthen">Felipe Henrique</a>
</p>
