# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Created comprehensive `DEPLOYMENT_GUIDE.md` for Docker Hub and VPS deployment.
- Integrated full Inventory seed data (90 products, warehouses, locations).
- Added Identity seed data with 26 pre-configured users and roles.
- Enhanced `02_identity.sql` with missing tables (`EmailVerificationTokens`, `PasswordResetTokens`) and columns (`fullname`, `phone`, `manager_id`) for backend compatibility.

### Changed
- Reorganized SQL initialization scripts into `Database/` (Schema) and `Samples/` (Data) folders.
- Optimized Docker SQL image to run initialization scripts automatically.
- Fixed 500 Internal Server Error in Authentication service by aligning DB schema with EF Core entities.

## [1.0.0-dev] - 2026-03-26

Consolidated development history from 1000+ commits.

### Authentication & Identity
- **Features**:
  - `feat`: Implemented Login and Register endpoints.
  - `feat`: Added Email Verification with OTP tokens.
  - `feat`: Added Forgot/Reset Password flow with OTP.
  - `feat`: Implemented Role-Based Access Control (RBAC).
  - `feat`: Added `current-profile` endpoint for user context.
- **Fixes**:
  - `fix`: Resolved NullReferenceException in login service.
  - `fix`: Fixed role assignment during registration.
  - `fix`: Updated user schema to include manager tracking.
  - `fix`: Corrected token expiration logic.

### Inventory & Stock Management
- **Features**:
  - `feat`: Implemented Product management (Create, Update, Delete).
  - `feat`: Added Warehouse and Bin Location tracking.
  - `feat`: Implemented Sale Order creation and tracking.
  - `feat`: Added Purchase Stock Order for inventory replenishment.
  - `feat`: Implemented Supplier and Customer management modules.
  - `feat`: Added stock adjustment and stock-take functionality.
- **Fixes**:
  - `fix`: Resolved data mismatch in product lists.
  - `fix`: Fixed sale order status transitions.
  - `fix`: Corrected supplier validation logic.
  - `fix`: Updated API to include `userId` and `managerId` in sale order lists.

### System & Core
- **Features**:
  - `feat`: Implemented Category and Unit management for products.
  - `feat`: Added centralized Logging and Audit trails.
  - `feat`: Implemented Common response handling and error mapping.
- **Fixes**:
  - `fix`: Resolved dependency injection issues in system service.
  - `fix`: Fixed category naming conflicts.

### Infrastructure & DevOps
- **Features**:
  - `feat`: Configured Docker microservices architecture.
  - `feat`: Integrated RabbitMQ for event-driven communication.
  - `feat`: Setup Redis for session and data caching.
  - `feat`: Implemented Ocelot API Gateway.
- **Fixes**:
  - `fix`: Optimized Docker build context to ignore `node_modules`.
  - `fix`: Resolved port conflicts between services.
  - `fix`: Fixed Redis connection string issues in Docker.

### Development History Timeline (Detailed)
- **2026-03-24 to 2026-03-26**:
  - `Merge branch 'hotfix/auth-return' into 'dev'`
  - `fix: add userId and managerId in api get list Sale Order`
  - `refactor: finalize auth return flow`
- **2026-03-10 to 2026-03-20**:
  - `Add validation for Customer/supplier`
  - `feat: add GetSupplierById method to supplier repository and service`
  - `feat: implement warehouse inventory adjustment`
- **2026-02-20 to 2026-03-05**:
  - `refactor: refactor services to use Repository pattern`
  - `feat: implement base Authentication service`
  - `feat: setup Ocelot gateway configurations`
- **2026-02-06**:
  - `Initial commit: KFC Franchise Supply Chain architecture`
  - `Initial commit: Base project structure and services`

---
*Automatically summarized and detailed from 1000+ git commits.*
