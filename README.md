# Task & Team Management System API

A mini Task and Team Management System built with **ASP.NET Core (.NET 8)** using **CQRS**, **JWT Authentication**, and **Event-Driven Architecture**.  
The system supports role-based access, task workflows, real-time notifications simulation, and centralized logging.

#Tools
- Visual Studio 2022
- MS SQL Server 2022
---

 Features Overview

### User Roles
- **Admin**
  - Manage users and teams (CRUD)
- **Manager**
  - Create and update tasks
- **Employee**
  - View assigned tasks
  - Update task status only

---

 Core Entities

### User
- `Id`
- `FullName`
- `Email`
- `Role` (Admin / Manager / Employee)
- `PasswordHash`

### Team
- `Id`
- `Name`
- `Description`

### Task
- `Id`
- `Title`
- `Description`
- `Status` (Todo / InProgress / Done)
- `AssignedToUserId`
- `CreatedByUserId`
- `TeamId`
- `DueDate`

### Notification
- `Id`
- `UserId`
- `Message`
- `CreatedAt`
- `IsRead`

---

## 🔧 Technology Stack (Required)

- **ASP.NET Core Web API (.NET 8)**
- **Entity Framework Core**
- **MS SQL Server**
- **JWT Authentication**
- **CQRS Pattern**
- **FluentValidation**
- **Swagger / OpenAPI**
- **Centralized File Logging (Serilog)**
- **RabbitMQ (Event Messaging – No Docker)**

---

 Authentication & Security

- JWT-based authentication


##CQRS Architecture

- **Commands**
  - CreateTaskCommand
  - UpdateTaskCommand
  - UpdateTaskStatusCommand
- **Queries**
  - GetTaskByIdQuery
  - GetTasksWithFilterQuery

Command and Query handlers are separated to keep the system loosely coupled and maintainable.

---

## Event-Driven Messaging 

### How It Works
- When a task is **created or updated**, an event is published to **RabbitMQ**
- Example events:
  - `TaskCreatedEvent`
  - `TaskUpdatedEvent`
- A background consumer listens to the queue
- When an event is consumed, it is logged to a file

### Queue Used
- `task-events-queue`

### Event Consumer
- Implemented using `BackgroundService`
- Logs event data as soon as message is consumed

---

## Real-Time Notification Simulation 

### Notification Logic
- When a task is assigned → Notification saved
- When a task is marked **Done** → Notification saved

### Storage
- Notifications are stored in the `Notifications` table
- Can be extended to SignalR in the future

---

## Task Search, Filter, Pagination

Supported filters:
- Status
- Assigned User
- Team
- Due Date range

Supports:
- Pagination (`pageNumber`, `pageSize`)
- Sorting (`orderBy`, `asc/desc`)

---

## Validation & Error Handling

### Validation
- Implemented using **FluentValidation**
- Validates request DTOs before processing

### Global Exception Handling
- Custom middleware handles all exceptions
- Returns consistent error responses

---

## Logging

- Centralized logging using **Serilog**
- Logs stored in file system:
