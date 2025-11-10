# 🧩 Project Management Platform (Microservices Architecture)

A modern **.NET 8 microservices-based backend** for managing projects, tasks, users, and notifications — built using **Clean Architecture**, **Entity Framework Core**, and **RabbitMQ** for reliable messaging.

---

## 🚀 Overview

This solution is a distributed **Project Management System** consisting of **three microservices** and one shared library:

| Service | Responsibility | Port | Notes |
|----------|----------------|------|-------|
| 🧱 **ProjectManagementService** | Core API — manages Projects, Tasks, and Members | `5001` | Communicates with RabbitMQ and AuditLogService |
| 🪵 **AuditLogService** | Stores all user actions and project audit trails | `5002` | Synchronous HTTP integration |
| 📩 **NotificationService** | Receives RabbitMQ events and creates user notifications | `5003` | Background consumer |
| 🧠 **Shared.Messaging** | Common RabbitMQ abstraction (interfaces, options, utilities) | — | Shared between all services |

Each service is isolated with its own **database**, **Docker container**, and **API**.

---

## 🧱 Architecture

- **Clean / Onion Architecture**
  - Domain → Infrastructure → Service → Presentation Layers  
- **Entity Framework Core (PostgreSQL)**
- **RabbitMQ** for event-driven communication
- **JWT Authentication**
- **Swagger** for API documentation
- **Docker Compose** for orchestration

### 🖼️ Architecture Diagram

---

## 🧰 Technologies

- **.NET 8**
- **Entity Framework Core**
- **PostgreSQL**
- **RabbitMQ (3-management)**
- **AutoMapper**
- **Swagger / Swashbuckle**
- **Docker & Docker Compose**

---

## ⚙️ Local Setup (Manual)

1. **Install Dependencies**
   ```bash
   dotnet restore

  Run PostgreSQL and RabbitMQ manually

PostgreSQL on localhost:5432

RabbitMQ management UI at http://localhost:15672 (user: guest / pass: guest)

Run Each Service Individually

cd ProjectManagementService
dotnet run

cd AuditLogService
dotnet run

cd NotificationService
dotnet run


2️⃣ Access Points
Service	URL
Project Management API	http://localhost:5001/swagger

Audit Log API	http://localhost:5002/swagger

Notification API	http://localhost:5003/swagger

RabbitMQ Dashboard	http://localhost:15672

🧪 Example API Endpoints
🔹 Projects
GET    /api/projects
POST   /api/projects
GET    /api/projects/{id}
DELETE /api/projects/{id}

🔹 Tasks
GET    /api/tasks
POST   /api/tasks
PUT    /api/tasks/{id}/status

🔹 Members
GET    /api/projectmembers/project/{projectId}
POST   /api/projectmembers/{projectId}/add

🧱 Folder Structure
MainSolution/
 ├─ ProjectManagementService/
 │   ├─ ProjectManagementService/      # Presentation (Controllers)
 │   ├─ ProjectManagementService.Service/
 │   ├─ ProjectManagementService.Infrastructure/
 │   ├─ ProjectManagementService.Domain/
 │
 ├─ AuditLogService/
 │   ├─ AuditLogService/
 │   ├─ AuditLogService.Service/
 │   ├─ AuditLogService.Infrastructure/
 │   ├─ AuditLogService.Domain/
 │
 ├─ NotificationService/
 │   ├─ NotificationService/
 │   ├─ NotificationService.Service/
 │   ├─ NotificationService.Infrastructure/
 │   ├─ NotificationService.Domain/
 │
 ├─ Shared.Messaging/
 │   └─ (Interfaces, Models, RMQ client)
 │
 ├─ docker-compose.yml
 └─ README.md

🧠 Key Features

✅ Clean architecture (Domain-Driven)
✅ Independent services with their own databases
✅ RabbitMQ integration for async communication
✅ Centralized Audit Logging
✅ JWT-based Authentication
✅ Swagger documentation for all APIs
✅ Docker Compose orchestration
   

## ✨ Author

Sarmen Baghmanyan
