# Mechanical System Simulation Website

[![Status](https://img.shields.io/badge/Status-Work_in_Progress-orange.svg)]()

A web-based simulation application built as a course project to model mechanical systems. This project is built using modern software design patterns, focusing on scalability, high performance, and containerization.

##  Technical Architecture

The backend follows **Clean Architecture** principles to ensure decoupling, high testability, and a clear separation of concerns. The system is split into **4 distinct layers**:

1. **Domain:** Contains core enterprise business models, entities, and rules (independent of any framework).
2. **Application:** Implements the system use cases, business logic, interfaces, and CQRS patterns.
3. **Infrastructure:** Handles external concerns like database persistence, third-party integrations, and identity tracking.
4. **Presentation (Web API):** The entry point handling HTTP requests, routing, API controllers, and real-time interaction.

##  Tech Stack & Key Features

* **Database:** PostgreSQL for reliable, relational data storage.
* **Performance Optimization:** Implements a **Hybrid Caching** strategy (combining in-memory speed with a distributed cache layer) to minimize heavy database hits during physics calculations.
* **Security:** Secured using **JWT (JSON Web Token) Authentication** with custom role-based access management.
* **Containerization:** Fully containerized using **Docker** and orchestrated with **Docker Compose** for seamless database and service provisioning.

##  Project Directory Structure

```text
MechanicalSystem/
├── src/
│   ├── MechanicalSystem.Domain/         # Core business entities
│   ├── MechanicalSystem.Application/    # Use cases & business logic
│   ├── MechanicalSystem.Infrastructure/ # Database & external services
│   └── MechanicalSystem.Presentation/   # Web API controllers & routes
├── docker-compose.yml                    # Local infrastructure (PostgreSQL, Cache)
├── Dockerfile                            # Application container setup
└── README.md                             # Project documentation
