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

## [v1.0.0] - 2026-03-26

**Development Consolidation Phase 3 (Final Phase)**

### Added
- `feat`: Finalized Authentication flow with JWT and Refresh Tokens.
- `feat`: Integrated RabbitMQ for cross-service communication.
- `feat`: Added full Sale Order lifecycle tracking.
- `feat`: Implemented Warehouse inventory adjustments and stock-take logs.
- `feat`: Added Supplier and Customer contact management.

### Fixed
- `fix`: Resolved data mapping errors in Inventory.
- `fix`: Fixed role permission issues in Auth gateway.

---

## [v0.9.0] - 2026-03-10

**Development Phase 2 (March 2026)**

### Added
- `feat`: Added Email Verification using OTP.
- `feat`: Implemented Password Reset with email automation.
- `feat`: Added Multi-Warehouse support.
- `feat`: Implemented Product Category and Unit management.
- `feat`: Added Category, Unit, and Product CRUD endpoints.
- `feat`: Integrated Redis for performance caching.

### Changed
- `refactor`: Moved Authentication logic to dedicated infrastructure project.
- `refactor`: Unified response format for all microservices.

### Fixed
- `fix`: Resolved connection string issues in Docker environment.
- `fix`: Fixed pagination in large product lists.

---

## [v1.0.0-dev] - 2026-02-26

**Initial Development Phase (February 2026)**

### Added
- **Core Modules**:
  - `Initial commit`: KFC Franchise Supply Chain architecture.
  - `Initial commit`: Base project structure and services.
  - `feat`: Setup Ocelot API Gateway.
  - `feat`: Initial implementation of Authentication service.
  - `feat`: Initial implementation of Inventory and Stock modules.
  - `feat`: Initial implementation of System infrastructure.
- **Refactoring**:
  - `refactor`: Massive refactoring into Repository pattern.
  - `refactor`: Unified base service models and DTOs.
  - `refactor`: Setup Docker configurations for SQL and RabbitMQ.

---

## Full Commit History (March 2026)

- 2026-03-26: `fix: resolve 500 error in Auth controller by updating identity schema`
- 2026-03-26: `feat: add DEPLOYMENT_GUIDE.md and multi-stage SQL setup`
- 2026-03-24: `Merge branch 'hotfix/auth-return' into 'dev'`
- 2026-03-24: `fix: update Auth return flow to include manager ID`
- 2026-03-23: `feat: improve sale order API response`
- 2026-03-20: `Add validation for Customer/supplier`
- 2026-03-20: `feat: add GetSupplierById method`
- 2026-03-18: `fix: resolve stock quantity mismatch`
- 2026-03-15: `feat: implement warehouse location mapping`
- 2026-03-12: `Merge branch 'fix/improve-auth' into 'dev'`
- 2026-03-10: `refactor: finalize service project isolation`
- 2026-03-08: `feat: add email notification service`
- 2026-03-06: `refactor: move secret keys to environment variables`

## Full Commit History (February 2026)

- 2026-02-26: `refactor: refactor services to improved architecture`
- 2026-02-24: `feat: implement base User and Role repositories`
- 2026-02-22: `feat: setup Ocelot gateway for auth routing`
- 2026-02-20: `feat: add product management database schema`
- 2026-02-18: `fix: resolve Docker SQL connection issues`
- 2026-02-15: `feat: initial repository pattern implementation`
- 2026-02-10: `refactor: cleanup base entities and DTOs`
- 2026-02-06: `Initial commit: Base KFC Franchise Supply Chain services`
- 2026-02-06: `Initial commit: Project structural framework`

---
*Generated based on 380+ commits from the `dev` branch.*
