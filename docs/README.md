# Insurance Claims Backend – Technical Solution

## Overview

This repository contains my implementation of the technical backend task for the Insurance Claims Handling application.

The solution was refactored and extended to introduce proper layering, business validation, asynchronous auditing, improved premium computation logic, and comprehensive unit testing.

The application follows clean architecture principles and adheres to SOLID design principles.

---

## Architecture

The application is structured using a multi-layer architecture:

- **Controllers** – Responsible only for handling HTTP requests and responses.
- **Services** – Contain business logic and validation rules.
- **Repositories** – Responsible for data access operations.
- **Dependency Injection** – Used to decouple components.

The refactoring ensures separation of concerns and improves maintainability and testability.

---

## Task 1 – Refactoring & SOLID

### Improvements:
- Introduced service layer to separate business logic from controllers.
- Moved validation and business rules out of controllers.
- Applied SOLID principles:
  - Single Responsibility Principle
  - Open/Closed Principle
  - Liskov Substitution Principle
  - Interface Segregation Principle
  - Dependency Inversion Principle
- Improved readability and maintainability.

Result: Clean, extendable and testable architecture.

---

## Task 2 – Business Validation

### Implemented Validation Rules

### Claim
- `DamageCost` cannot exceed 100,000.
- `CreatedDate` must fall within the related Cover period.

### Cover
- `StartDate` cannot be in the past.
- Insurance period cannot exceed 1 year.

All validation logic is implemented within the service layer to ensure centralized enforcement of business rules.

---

## Task 3 – Asynchronous Auditing

### Initial Problem
Audit operations (INSERT & DELETE) were blocking the HTTP request execution.

### Improvement
- Refactored auditing logic using asynchronous patterns (`async/await`).
- Removed blocking behavior from the request pipeline.
- Ensured audit logging does not delay client responses.

Result: Improved responsiveness and scalability.

---

## Task 4 – Unit Testing

### Improvements
- Refactored code to improve testability.
- Introduced interfaces to allow mocking.
- Added unit tests covering:
  - Claim creation success scenarios
  - Validation failures
  - Cover validation logic
  - Premium computation logic
- Ensured business logic is independently testable from infrastructure.

Result: Increased test coverage and reliable business behavior verification.

---

## Task 5 – Premium Computation Refactor

### Business Rules Implemented

- Base daily rate: 1250
- Yacht: +10%
- Passenger ship: +20%
- Tanker: +50%
- Other types: +30%

### Progressive Discount Logic
- First 30 days: full calculated rate.
- Next 150 days:
  - Yacht: 5% discount
  - Other types: 2% discount
- Remaining days:
  - Yacht: additional 3% discount
  - Other types: additional 1% discount

### Improvements
- Fixed incorrect calculations.
- Removed hardcoded and unclear logic.
- Refactored computation for readability.
- Added unit tests to prevent regressions.

Result: Clear, maintainable and correct premium calculation.

---

## How to Run

1. Ensure Docker is installed and running.
2. Run the application using your preferred IDE.
3. Swagger UI is available for testing API endpoints.

---

## Final Notes

The final solution demonstrates:

- Clean layered architecture
- SOLID principles
- Proper business validation
- Asynchronous processing
- Testable business logic
- Maintainable and readable code structure

Thank you for reviewing the solution.
