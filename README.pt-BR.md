# RabbitMQ + .NET 8 (C#) - Publishers & Consumers com Headers Exchange

Mini-lab em **.NET 8 (C#)** com **RabbitMQ**, demonstrando mensageria assíncrona
usando **publishers**, **headers exchange** e **múltiplos consumers**.

Fluxo geral:

WebApp (ASP.NET Core)  
→ publica mensagens (publishers)  
→ exchange do tipo headers  
→ filas recebem via bindings  
→ console apps consomem (consumers)

---

## Aplicações

- **WebApp**  
  Site simples para **agendar** e **cancelar** tours.  
  Atua como **publisher**, publicando eventos no RabbitMQ.

  Após rodar o projeto, acesse:
  
  https://localhost:7278/BackpackCal

- **EmailService** (console)  
  Consumer que recebe apenas mensagens:
  subject = tour **E** action = booked (x-match = all).

- **BackOffice** (console)  
  Consumer didático que recebe mensagens quando
  subject **OU** action combinam (x-match = any).

---

## Stack

- C#
- .NET 8
- RabbitMQ
- RabbitMQ.Client

---

## 1) Pré-requisitos

### 1.1 RabbitMQ rodando localmente

Management UI:

- http://localhost:15672
- Login padrão: guest / guest (apenas local)

No Windows (PowerShell como Administrador):

    rabbitmq-service start
    rabbitmq-service stop

Portas padrão:

- AMQP: 5672
- Management UI: 15672

---

## 2) Criar usuários (um por app)

Este projeto usa **um usuário RabbitMQ por aplicação**:

- webapp / webapp
- emailservice / emailservice
- backoffice / backoffice

### Opção A — Pelo painel (recomendado)

1. Acesse http://localhost:15672
2. Admin → Users → Add user
3. Crie cada usuário
4. Dê permissão no vhost “/”:

   Admin → Virtual Hosts → / → Permissions

   Configure:
   - Configure: .*
   - Write: .*
   - Read: .*

### Opção B — Via CLI (rabbitmqctl)

    rabbitmqctl add_user webapp webapp
    rabbitmqctl add_user emailservice emailservice
    rabbitmqctl add_user backoffice backoffice

    rabbitmqctl set_permissions -p / webapp ".*" ".*" ".*"
    rabbitmqctl set_permissions -p / emailservice ".*" ".*" ".*"
    rabbitmqctl set_permissions -p / backoffice ".*" ".*" ".*"

---

## 3) Rodando o projeto

Ordem recomendada:
1. WebApp
2. EmailService
3. BackOffice

### 3.1 WebApp

Na raiz do repositório:

    dotnet run --project WebApp --launch-profile https

Se houver erro de certificado HTTPS:

    dotnet dev-certs https --trust

Acesse no navegador:

https://localhost:7278/BackpackCal

---

### 3.2 EmailService

    dotnet run --project EmailService

---

### 3.3 BackOffice

    dotnet run --project BackOffice

---

## 4) Funcionamento interno

### Exchange

- Nome: webappExchange
- Tipo: headers

### Eventos publicados

**Book**
- subject = tour
- action = booked
- opcional: subject = transport

**Cancel**
- subject = tour
- action = canceled

### Bindings

**EmailServiceQueue**
- x-match = all
- Recebe apenas:
  subject = tour **E** action = booked

**BackOfficeQueue**
- x-match = any
- Recebe quando:
  subject = tour **OU** action = booked

---

## 5) Troubleshooting

### ACCESS_REFUSED

Causas comuns:
- Usuário ou senha errados
- Usuário sem permissão no vhost “/”

URIs usadas:

- WebApp: amqp://webapp:webapp@localhost:5672
- EmailService: amqp://emailservice:emailservice@localhost:5672
- BackOffice: amqp://backoffice:backoffice@localhost:5672

---

### PRECONDITION_FAILED (exchange já existe)

O RabbitMQ não permite mudar o tipo de um exchange existente.

Solução:
- Apague o exchange no Management UI
- Suba o WebApp novamente

---

### Reset lógico do RabbitMQ

Apaga exchanges, filas e bindings:

    rabbitmqctl stop_app
    rabbitmqctl reset
    rabbitmqctl start_app

---

## Créditos

Este projeto foi desenvolvido a partir de exercícios práticos do curso:

**Learning RabbitMQ: Efficient Message Queuing**  
Instrutor: **Peter Morlion**

Curso:  
https://www.linkedin.com/learning/learning-rabbitmq-efficient-message-queuing

Perfil do instrutor:  
https://www.linkedin.com/learning/instructors/peter-morlion

O código foi adaptado e estendido para fins de estudo, incluindo:
- separação de usuários por aplicação
- uso de headers exchange
- múltiplos publishers e consumers
- ajustes de encoding e fluxo
