# RabbitMQ + .NET 8 (C#) - Publishers & Consumers with Headers Exchange

Practical **.NET 8 (C#)** project using **RabbitMQ** to demonstrate **asynchronous messaging** with:

**Web Publisher (ASP.NET Core)** → **Headers Exchange** → **Queues** → **Console Consumers**

This repository contains **three applications**, each with its own RabbitMQ user, showcasing a clean and realistic messaging setup.

---

## Applications

### 1) WebApp (Publisher)
- ASP.NET Core web application
- Simple UI to **book** and **cancel** tours
- Publishes messages to RabbitMQ using a **Headers Exchange**

After running the app, access it at:

https://localhost:7278/BackpackCal

### 2) EmailService (Consumer)
- .NET console application
- Consumes messages where:
  - `subject = tour`
  - `action = booked`
  - Uses `x-match = all`

### 3) BackOffice (Consumer)
- .NET console application
- Consumes a broader set of messages
- Uses `x-match = any` for demonstration purposes

---

## Technology Stack

- .NET 8 (C#)
- RabbitMQ
- RabbitMQ.Client
- ASP.NET Core

---

## 1) Prerequisites

### 1.1 RabbitMQ running locally

Confirm RabbitMQ Management UI:

- http://localhost:15672  
- Default login: `guest / guest` (local access only)

On Windows (PowerShell as Administrator):

rabbitmq-service start  
rabbitmq-service stop  

Default ports:

- AMQP: `5672`
- Management UI: `15672`

---

## 2) Create RabbitMQ users (one per app)

This example uses **three users**, one per application:

- `webapp / webapp`
- `emailservice / emailservice`
- `backoffice / backoffice`

### Option A — Management UI (recommended)

1. Open http://localhost:15672  
2. Go to **Admin → Users → Add user**  
3. For each user, grant permissions on vhost `/`:
   - Configure: `.*`
   - Write: `.*`
   - Read: `.*`

### Option B — Command line (rabbitmqctl)

rabbitmqctl add_user webapp webapp  
rabbitmqctl add_user emailservice emailservice  
rabbitmqctl add_user backoffice backoffice  

rabbitmqctl set_permissions -p / webapp ".*" ".*" ".*"  
rabbitmqctl set_permissions -p / emailservice ".*" ".*" ".*"  
rabbitmqctl set_permissions -p / backoffice ".*" ".*" ".*"  

---

## 3) Running the project

Recommended order: **WebApp first**, then the consumers.

### 3.1 Run the WebApp

From the repository root:

dotnet run --project WebApp --launch-profile https  

If you get an HTTPS certificate error:

dotnet dev-certs https --trust  

Then open:

https://localhost:7278/BackpackCal

### 3.2 Run EmailService

dotnet run --project EmailService  

### 3.3 Run BackOffice

dotnet run --project BackOffice  

---

## 4) How it works (high-level)

### Exchange

- Name: `webappExchange`
- Type: `headers`

### Messages published by WebApp

**Booking a tour**
- `subject = tour`
- `action = booked`

**Booking transport (optional)**
- `subject = transport`
- `action = booked`

**Canceling a tour**
- `subject = tour`
- `action = canceled`

### Queue bindings

**EmailServiceQueue**
- `x-match = all`
- Receives messages where:
  - `subject = tour`
  - `action = booked`

**BackOfficeQueue**
- `x-match = any`
- Receives messages matching any configured header (didactic example)

---

## 5) Troubleshooting

### ACCESS_REFUSED error

- Wrong username/password in AMQP URI
- User missing permissions on vhost `/`

Check connection URIs:

- WebApp: `amqp://webapp:webapp@localhost:5672`
- EmailService: `amqp://emailservice:emailservice@localhost:5672`
- BackOffice: `amqp://backoffice:backoffice@localhost:5672`

### PRECONDITION_FAILED (exchange type mismatch)

RabbitMQ does not allow changing an exchange type once created.

Fix:
- Delete the existing exchange in the Management UI
- Restart the applications

### Reset RabbitMQ (remove all exchanges/queues)

rabbitmqctl stop_app  
rabbitmqctl reset  
rabbitmqctl start_app  

---

## Credits / Origin

This project is based on hands-on exercises inspired by the LinkedIn Learning course:

**Learning RabbitMQ: Efficient Message Queuing**  
Instructor: **Peter Morlion**

Course:  
https://www.linkedin.com/learning/learning-rabbitmq-efficient-message-queuing

Instructor profile:  
https://www.linkedin.com/learning/instructors/peter-morlion

The code was adapted and extended with:
- Separate users per application
- Headers exchange usage
- Practical publisher/consumer separation
- .NET 8 updates and local setup improvements
