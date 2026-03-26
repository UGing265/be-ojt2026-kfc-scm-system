# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-03-26

**Major Breakthrough: Production-Ready Deployment**

### Added
- Comprehensive `DEPLOYMENT_GUIDE.md` for Docker Hub and VPS deployment.
- Full Inventory seed data (90 products) and Identity seed data (26 users).
- Standardized SQL script organization (`Database/` for Schema, `Samples/` for Data).

### Changed
- Reorganized Authentication logic into dedicated infrastructure project.
- Optimized Docker image initialization to support multi-database setup.

### Fixed
- **Critical**: Resolved 500 Internal Server Error in `AuthController` by aligning SQL schema with EF Core entities.
- Updated `Users` table schema with missing columns (`fullname`, `phone`, `manager_id`).

---

## [0.9.0] - 2026-03-20

### Added
- Sale Order lifecycle management (Draft -> Stock Out).
- Stock adjustment and inventory tracking logs.
- Validation logic for Customer and Supplier entities.
- `GetSupplierById` endpoint for detailed supplier management.

### Fixed
- Fixed stock quantity calculation logic in warehouse service.
- Added missing pagination and filtering to product list API.

---

## [0.5.0] - 2026-03-12

### Added
- Email verification flow with OTP tokens.
- Password reset functionality with automated email notifications.
- Multi-Warehouse support in Inventory service.

### Changed
- Finalized microservice project isolation (Authentication, Inventory, System).
- Unified API response models across all services.

---

## [0.1.0] - 2026-02-06

### Added
- Initial microservices architecture for KFC Franchise Supply Chain.
- Ocelot API Gateway configuration.
- Base Authentication, Inventory, and System services.
- Initial SQL Server, RabbitMQ, and Redis integration.

[1.0.0]: https://gitlab.com/kfc-frachise-supply-chain-management-system/be-ojt2026/compare/v0.9.0...v1.0.0
[0.9.0]: https://gitlab.com/kfc-frachise-supply-chain-management-system/be-ojt2026/compare/v0.5.0...v0.9.0
[0.5.0]: https://gitlab.com/kfc-frachise-supply-chain-management-system/be-ojt2026/compare/v0.1.0...v0.5.0
[0.1.0]: https://gitlab.com/kfc-frachise-supply-chain-management-system/be-ojt2026/tags/0.1.0
