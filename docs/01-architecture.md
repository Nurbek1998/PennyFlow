# Architecture Guide (Single API — Hassan Habib Style)

This project uses a simplified Clean Architecture inside a single Web API project.

All code lives inside ONE project:

* ExpenseTracker.Api

---

# 🧱 PROJECT STRUCTURE

Inside ExpenseTracker.Api:

* Controllers/
* Models/
* Services/
* Brokers/
* Middleware/

---

# 📦 MODELS (ENTITIES)

Location:

* Models/

Rules:

* Entities MUST be inside Models
* No DTOs allowed
* Entities are used directly in controllers and services

Example:

* Expense.cs
* Group.cs

---

# 🧠 IMPORTANT

This project DOES NOT use DTOs.

Controllers receive and return ENTITIES directly.

---

# 🧱 SERVICES

Location:

* Services/

Structure:

Each service MUST use partial classes:

Example:

* ExpenseService.cs
* ExpenseService.Validations.cs
* ExpenseService.Exceptions.cs

---

# 🔥 SERVICE RESPONSIBILITY

Service is the ONLY place for business logic.

Service MUST:

1. Validate input
2. Set system values (Id, Dates)
3. Call broker
4. Return result

---

# ❌ FORBIDDEN

* No logic in controllers
* No direct DB access
* No validation in controllers

---

# 🧱 BROKERS

Location:

* Brokers/

Types:

* StorageBroker → database
* LoggingBroker → logging
* SystemTypeBroker → system values

---

# 🔥 BROKER RULE

Services MUST use brokers.

DO NOT:

* Use DbContext directly in services
* Generate Guid manually
* Use DateTime directly

---

# 🧱 CONTROLLERS

Location:

* Controllers/

Responsibilities:

* Accept request
* Call service
* Return response

---

# 🔥 CONTROLLER RULE

Controllers MUST NOT:

* Contain business logic
* Contain validation
* Access database

---

# 🧱 MIDDLEWARE

Location:

* Middleware/

Responsibilities:

* Handle all exceptions globally
* Convert exceptions to HTTP responses

---

# 🔥 ERROR FLOW

1. Service throws exception
2. Middleware catches exception
3. Middleware returns HTTP response

---

# 🧱 DEPENDENCY FLOW

Controller → Service → Broker

Never break this chain.

---

# 🔥 DATA FLOW (VERY IMPORTANT)

Example:

Controller → Service → Validation → Broker → Database → Response

---

# 🧠 REAL-LIFE ANALOGY

Think like this:

Controller = Receptionist
Service = Doctor
Broker = Lab

* Receptionist takes request
* Doctor decides what to do
* Lab does real work

---

# 🚫 FORBIDDEN ARCHITECTURE VIOLATIONS

❌ Controller → Broker
❌ Controller → DbContext
❌ Service → DbContext
❌ Validation inside controller
❌ Business logic inside controller

---

# 🔥 FINAL RULES

You MUST:

* Use Models as entities
* Use Services for logic
* Use Brokers for external work
* Use Partial Classes in services
* Use TryCatch pattern

---

# 🎯 OUTPUT EXPECTATION

When generating code:

* Place files in correct folders
* Follow architecture strictly
* Do not introduce DTOs
* Follow Hassan Habib style

If any rule is broken → code is INVALID
