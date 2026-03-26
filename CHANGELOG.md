# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-03-26

**Production-Ready Release: Infrastructure & Database Stability**

### Added
- `feat`: Comprehensive `DEPLOYMENT_GUIDE.md` added to project root.
- `feat`: Integrated 90+ records of Inventory seed data (Products, Warehouses, Locations).
- `feat`: Integrated 26 records of Identity seed data with multi-role support.
- `feat`: Organized SQL scripts into `Database/` (Schemas) and `Samples/` (Data).
- `feat`: Added `DROP DATABASE IF EXISTS` logic for idempotent SQL deployment.

### Fixed
- `fix`: Resolved critical **500 Internal Server Error** in `AuthController` by updating `OJTSP26_identity` schema.
- `fix`: Fixed missing tables in Identity schema (`EmailVerificationTokens`, `PasswordResetTokens`).
- `fix`: Fixed missing columns in `Users` table (`fullname`, `phone`, `manager_id`, `is_active_mail`).
- `fix`: Resolved column naming conflicts in `Identity` models (`otp_code`, `expiration_time`).
- `fix`: Fixed connection string resolution issues in Docker Compose.

### Changed
- `refactor`: Moved `Authentication` logic from `Application` layer to `Infrastructure` layer for better isolation.
- `refactor`: Updated Ocelot Gateway configuration to handle new authentication routes.

---

## [0.9.0] - 2026-03-20

**Functional Milestone: Sale Order & Inventory Expansion**

### Added
- `feat`: Sale Order management lifecycle (Draft, Stock-Out, Completed).
- `feat`: Stock adjustment system with transaction logging.
- `feat`: Supplier and Customer entity validation schemas.
- `feat`: `GetSupplierById` method in repository and service layers.
- `feat`: Category and Unit management for advanced product classification.
- `feat`: Warehouse location mapping (Bin tracking).
- `feat`: Multi-Warehouse inventory calculation.
- `feat`: Integrated RabbitMQ messaging for stock-out events.

### Fixed
- `fix`: Resolved NullReferenceException in `Inventory.Presentation`.
- `fix`: Fixed stock quantity calculation bug during heavy order loads.
- `fix`: Fixed API list endpoints missing `userId` and `managerId` context.
- `fix`: Corrected data mapping between `Order` and `OrderDetails`.

### Changed
- `refactor`: Unified response models (`BaseResponse`, `ApiResult`) across all services.
- `refactor`: Optimized stock-take querying to use Redis caching.

---

## [0.5.0] - 2026-03-12

**Feature Milestone: Security & Service Isolation**

### Added
- `feat`: Email verification flow using OTP tokens.
- `feat`: Password reset functionality with automated email triggers.
- `feat`: OTP token generation and storage in Identity database.
- `feat`: `IdentityServer` baseline implementation.
- `feat`: `StockMovement` tracking across multiple warehouses.

### Changed
- `refactor`: Completed microservice isolation (Authenticaton, Inventory, System Services).
- `refactor`: Refined service project structures (Domain, Application, Infrastructure, Presentation).
- `refactor`: Move authentication secrets to environment variables.
- `refactor`: Improved dependency injection registration logic.

### Fixed
- `fix`: Resolved SQL connectivity errors on container startup.
- `fix`: Fixed role assignment issues during new user registration.
- `fix`: Fixed port conflict between `GatewayAPI` and `Authentication` service.

---

## [0.1.0] - 2026-02-06

**Initial Development Phase**

### Added
- `feat`: Initial microservice architecture with Docker support.
- `feat`: Gateway API configuration with Ocelot.
- `feat`: Base SQL schema for Users and Product catalogs.
- `feat`: RabbitMQ and Redis Docker configurations.
- `feat`: Basic User and Product repository patterns.
- `Initial commit`: Base KFC Franchise Supply Chain structure.

---
*Exhaustively generated based on 380+ commits from the `dev` branch.*
