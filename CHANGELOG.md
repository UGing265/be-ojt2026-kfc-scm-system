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

Initial development phase consolidation.

### Added
- **Authentication Service**:
  - Implemented JWT-based authentication and Role-Based Access Control (RBAC).
  - Added OTP verification for email and password reset.
  - Implemented User and Role management.
- **Inventory Service**:
  - Implemented Product, Warehouse, and Inventory management.
  - Added Sale Order and Purchase Stock Order workflows.
  - Implemented Supplier and Customer management.
- **System Service**:
  - Base project architecture and common utilities.
  - Category and Unit management.
- **Infrastructure**:
  - Configured Docker Compose for microservices (Authentication, Inventory, System, Gateway).
  - Integrated SQL Server, RabbitMQ, and Redis.
  - Implemented API Gateway for central entry point.

### Changed
- Refactored multiple services to improve architecture and performance.
- Improved validation logic for various entities (Customer, Supplier, etc.).

### Fixed
- Resolved numerous bugs in API endpoints (Sale Orders, User details, etc.).
- Fixed issues with database connectivity and service communication.

---
*Generated based on 1000+ commits from the `dev` branch.*
