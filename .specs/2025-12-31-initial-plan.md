# Order Status Tracker - Implementation Plan

## Project Overview

Build a small order status tracker with an Angular frontend and C# Web API backend. The application allows users to enter an order number and view order details including status history.

---

## Architecture

```
huber-order-tracker/
├── frontend/                           # Angular application
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   │   ├── order-search/
│   │   │   │   │   ├── order-search.component.ts       # Container: input + displays results
│   │   │   │   │   └── order-search.component.spec.ts
│   │   │   │   ├── order-summary/
│   │   │   │   │   ├── order-summary.component.ts      # Child: receives orderId, calls getOrder()
│   │   │   │   │   └── order-summary.component.spec.ts
│   │   │   │   └── order-history/
│   │   │   │       ├── order-history.component.ts      # Child: receives orderId, calls getOrderHistory()
│   │   │   │       └── order-history.component.spec.ts
│   │   │   ├── services/
│   │   │   │   ├── order.service.ts
│   │   │   │   └── order.service.spec.ts               # Unit tests
│   │   │   ├── models/
│   │   │   │   └── order.models.ts
│   │   │   └── app.routes.ts
│   │   └── styles.scss
│   ├── eslint.config.js                # ESLint configuration
│   ├── .prettierrc                     # Prettier configuration
│   └── package.json
├── backend/
│   ├── HuberOrderTracker.Api/          # Web API project
│   │   ├── Controllers/
│   │   │   └── OrdersController.cs
│   │   ├── Models/
│   │   │   ├── Order.cs
│   │   │   └── OrderStatusHistory.cs
│   │   ├── Services/
│   │   │   ├── IOrderService.cs        # Interface for testability
│   │   │   └── OrderService.cs
│   │   ├── Data/
│   │   │   ├── OrderContext.cs
│   │   │   └── SeedData.cs
│   │   └── HuberOrderTracker.Api.csproj
│   ├── HuberOrderTracker.Api.Tests/    # xUnit test project
│   │   ├── Controllers/
│   │   │   └── OrdersControllerTests.cs
│   │   ├── Services/
│   │   │   └── OrderServiceTests.cs
│   │   └── HuberOrderTracker.Api.Tests.csproj
│   ├── .editorconfig                   # Code style configuration
│   ├── .csharpierrc                    # CSharpier configuration
│   ├── .config/
│   │   └── dotnet-tools.json           # Local tool manifest (CSharpier)
│   └── HuberOrderTracker.Api.sln
└── README.md
```

---

## Development Environment

| Service  | Port | URL                         |
| -------- | ---- | --------------------------- |
| Backend  | 5000 | `http://localhost:5000`     |
| Frontend | 4200 | `http://localhost:4200`     |
| API Base | -    | `http://localhost:5000/api` |

-   Backend CORS configured to allow `http://localhost:4200`
-   Frontend environment files configure API base URL

---

## TDD Methodology: Red-Green-Refactor

All features will be developed using Test-Driven Development:

1. **RED**: Write a failing test that defines the expected behavior
2. **GREEN**: Write the minimum code necessary to make the test pass
3. **REFACTOR**: Clean up the code while keeping all tests green

### Testing Frameworks

| Layer               | Framework       | Tools                                    |
| ------------------- | --------------- | ---------------------------------------- |
| Backend Unit Tests  | xUnit           | Moq for mocking, FluentAssertions        |
| Backend Integration | xUnit           | WebApplicationFactory                    |
| Frontend Unit Tests | Jasmine + Karma | Angular TestBed, HttpClientTestingModule |

### Test Coverage Goals

-   Service layer: 100% coverage of business logic
-   Controllers: All endpoints tested (success + error cases)
-   Angular services: All HTTP calls mocked and tested
-   Components: User interactions and state changes tested

---

## Code Quality: Linting

### Backend: StyleCop.Analyzers

-   NuGet package added to both API and Test projects
-   Runs automatically during build (errors appear as compiler warnings/errors)
-   Configured via `.editorconfig` for consistent code style
-   Rules enforced: naming conventions, documentation, formatting, maintainability

### Frontend: ESLint

-   Configured via `ng add @angular-eslint/schematics`
-   Uses `eslint.config.js` (flat config format)
-   Angular-specific rules from `@angular-eslint`
-   TypeScript rules from `@typescript-eslint`
-   Run with: `ng lint`

### Linting Commands

| Project  | Lint Command                | Auto-fix Command |
| -------- | --------------------------- | ---------------- |
| Backend  | `dotnet build` (integrated) | `dotnet format`  |
| Frontend | `ng lint`                   | `ng lint --fix`  |

---

## Code Formatting

### Backend: CSharpier

-   Installed as local dotnet tool via `.config/dotnet-tools.json`
-   Opinionated C# formatter (similar to Prettier for JS)
-   Configuration in `.csharpierrc`
-   Auto-format on build via MSBuild target in `.csproj`
-   Run manually: `dotnet csharpier .`

### Frontend: Prettier

-   Installed as dev dependency
-   Configuration in `.prettierrc`
-   Integrated with ESLint via `eslint-config-prettier` (disables conflicting rules)
-   Auto-format on build via npm script in `package.json`
-   Run manually: `npm run format`

### Formatting Commands

| Project  | Format Command       | Check Command (CI)           |
| -------- | -------------------- | ---------------------------- |
| Backend  | `dotnet csharpier .` | `dotnet csharpier . --check` |
| Frontend | `npm run format`     | `npm run format:check`       |

### Auto-Format on Build

Both projects are configured to automatically format code during the build process:

**Backend (.csproj)**:

```xml
<Target Name="CSharpier" BeforeTargets="Build">
  <Exec Command="dotnet csharpier . --check" />
</Target>
```

**Frontend (package.json)**:

```json
{
    "scripts": {
        "prebuild": "prettier --write src/**/*.{ts,html,scss}",
        "format": "prettier --write src/**/*.{ts,html,scss}",
        "format:check": "prettier --check src/**/*.{ts,html,scss}"
    }
}
```

---

## Implementation Steps

### Phase 1: Backend Project Setup

1. **Create solution and projects**

    - Create .NET 10 Web API project (`HuberOrderTracker.Api`)
        - If .NET 10 is not installed, use `winget` to install it
    - Create xUnit test project (`HuberOrderTracker.Api.Tests`)
    - Add project references and NuGet packages (Moq, FluentAssertions, StyleCop.Analyzers)
    - Install CSharpier as local dotnet tool (`dotnet tool install csharpier`)
    - Configure `.editorconfig` for code style rules
    - Configure `.csharpierrc` for formatting rules
    - Add CSharpier build target to `.csproj` files
    - Configure CORS for local Angular development

2. **Define data models** (no tests needed - these are POCOs)
    - `Order`: Id, OrderNumber, CustomerName, TotalAmount, CurrentStatus, CreatedDate
    - `OrderStatusHistory`: Id, OrderId, Status, StatusDate, Notes
    - `IOrderService` interface

### Phase 2: Backend TDD - OrderService

3. **TDD: OrderService.GetOrderAsync()**

    - **RED**: Write test `GetOrderAsync_WithValidId_ReturnsOrder` → fails (no implementation)
    - **GREEN**: Implement `GetOrderAsync` with in-memory data → test passes
    - **REFACTOR**: Extract data seeding, clean up

4. **TDD: OrderService.GetOrderAsync() - Not Found**

    - **RED**: Write test `GetOrderAsync_WithInvalidId_ReturnsNull` → fails
    - **GREEN**: Add null handling logic → test passes
    - **REFACTOR**: Ensure consistent return patterns

5. **TDD: OrderService.GetOrderHistoryAsync()**
    - **RED**: Write test `GetOrderHistoryAsync_WithValidId_ReturnsHistory` → fails
    - **GREEN**: Implement `GetOrderHistoryAsync` → test passes
    - **RED**: Write test `GetOrderHistoryAsync_WithInvalidId_ReturnsEmptyList` → fails
    - **GREEN**: Add empty list handling → test passes
    - **REFACTOR**: Clean up data access patterns

### Phase 3: Backend TDD - OrdersController

6. **TDD: GET /api/orders/{orderId}**

    - **RED**: Write test `GetOrder_WithInvalidFormat_Returns400BadRequest` → fails
    - **GREEN**: Add regex validation for "ORD-XXX" format → test passes
    - **RED**: Write test `GetOrder_WithValidId_Returns200WithOrder` → fails
    - **GREEN**: Implement controller action with service injection → test passes
    - **RED**: Write test `GetOrder_WithNonExistentId_Returns404` → fails
    - **GREEN**: Add NotFound handling → test passes
    - **REFACTOR**: Extract validation logic, clean up controller

7. **TDD: GET /api/orders/{orderId}/history**

    - **RED**: Write test `GetOrderHistory_WithInvalidFormat_Returns400BadRequest` → fails
    - **GREEN**: Add regex validation for "ORD-XXX" format → test passes
    - **RED**: Write test `GetOrderHistory_WithValidId_Returns200WithHistory` → fails
    - **GREEN**: Implement controller action → test passes
    - **RED**: Write test `GetOrderHistory_WithNonExistentId_Returns404` → fails
    - **GREEN**: Add NotFound handling → test passes
    - **REFACTOR**: Consistent response patterns, shared validation

8. **Add global error handling**
    - Exception middleware for 500 errors
    - Consistent error response format

### Order ID Validation

-   Format: `ORD-XXX` where XXX is one or more digits (e.g., ORD-001, ORD-123)
-   Regex pattern: `^ORD-\d+$`
-   Invalid format returns HTTP 400 Bad Request with error message
-   Valid format but non-existent order returns HTTP 404 Not Found

### Phase 4: Frontend Project Setup

9. **Create Angular application**

    - Use Angular 21 (latest) with `ng new`
        - If Angular 21 is not installed, use `npm` to install it
    - Standalone components (default in Angular 21)
    - Add ESLint: `ng add @angular-eslint/schematics`
    - Add Prettier: `npm install -D prettier eslint-config-prettier`
    - Configure `.prettierrc` for formatting rules
    - Add format scripts to `package.json`
    - Configure routing
    - Verify default tests pass with `ng test`
    - Verify linting passes with `ng lint`
    - Verify formatting passes with `npm run format:check`

10. **Define TypeScript models** (no tests needed - interfaces)
    - `Order` interface mirroring backend DTO
    - `OrderStatusHistory` interface

### Phase 5: Frontend TDD - OrderService

11. **TDD: OrderService.getOrder()** → `GET /api/orders/{orderId}`

    -   **RED**: Write test `getOrder should call GET /api/orders/{orderId}` → fails
    -   **GREEN**: Implement `getOrder(orderId)` with HttpClient GET → test passes
    -   **RED**: Write test `getOrder should return Order object` → fails
    -   **GREEN**: Map response to Order interface → test passes
    -   **RED**: Write test `getOrder should propagate HTTP errors` → fails
    -   **GREEN**: Add error handling with catchError → test passes
    -   **REFACTOR**: Clean up observable patterns

12. **TDD: OrderService.getOrderHistory()** → `GET /api/orders/{orderId}/history`
    -   **RED**: Write test `getOrderHistory should call GET /api/orders/{orderId}/history` → fails
    -   **GREEN**: Implement `getOrderHistory(orderId)` with HttpClient GET → test passes
    -   **RED**: Write test `getOrderHistory should return OrderStatusHistory array` → fails
    -   **GREEN**: Map response to OrderStatusHistory[] → test passes
    -   **RED**: Write test `getOrderHistory should propagate HTTP errors` → fails
    -   **GREEN**: Add error handling with catchError → test passes
    -   **REFACTOR**: Consistent error handling patterns

### Phase 6: Frontend TDD - Components

**Single-page architecture**: OrderSearchComponent is the container that displays OrderSummaryComponent and OrderHistoryComponent as children when an order is searched.

13. **TDD: OrderSearchComponent** (container)

    -   **RED**: Write test `should have order number input field` → fails
    -   **GREEN**: Add input field to template → test passes
    -   **RED**: Write test `should have View Order button` → fails
    -   **GREEN**: Add button to template → test passes
    -   **RED**: Write test `should show error for empty input` → fails
    -   **GREEN**: Add empty validation → test passes
    -   **RED**: Write test `should show error for invalid format (not ORD-XXX)` → fails
    -   **GREEN**: Add regex validation `^ORD-\d+$` → test passes
    -   **RED**: Write test `should pass orderId to child components on valid submit` → fails
    -   **GREEN**: Set orderId state, render child components → test passes
    -   **RED**: Write test `should clear previous results on new search` → fails
    -   **GREEN**: Reset state before new search → test passes
    -   **RED**: Write test `should hide child components on validation error` → fails
    -   **GREEN**: Clear orderId on error → test passes
    -   **REFACTOR**: Clean up component, add styling

14. **TDD: OrderSummaryComponent** → `@Input() orderId` → `OrderService.getOrder()`

    -   **RED**: Write test `should call getOrder() when orderId input changes` → fails
    -   **GREEN**: Inject OrderService, call getOrder() on ngOnChanges → test passes
    -   **RED**: Write test `should display order summary when loaded` → fails
    -   **GREEN**: Bind order data to template → test passes
    -   **RED**: Write test `should show loading spinner while fetching` → fails
    -   **GREEN**: Add loading state → test passes
    -   **RED**: Write test `should show error message on API failure` → fails
    -   **GREEN**: Add error handling UI → test passes
    -   **REFACTOR**: Clean up component, add styling

15. **TDD: OrderHistoryComponent** → `@Input() orderId` → `OrderService.getOrderHistory()`

    -   **RED**: Write test `should call getOrderHistory() when orderId input changes` → fails
    -   **GREEN**: Inject OrderService, call getOrderHistory() on ngOnChanges → test passes
    -   **RED**: Write test `should display status history timeline` → fails
    -   **GREEN**: Bind history array to template → test passes
    -   **RED**: Write test `should show loading spinner while fetching` → fails
    -   **GREEN**: Add loading state → test passes
    -   **RED**: Write test `should show error message on API failure` → fails
    -   **GREEN**: Add error handling UI → test passes
    -   **REFACTOR**: Clean up component, add styling

16. **Configure routing**
    -   `/` - OrderSearchComponent (single page, no additional routes needed)

### Phase 7: Polish & Documentation

17. **Visual design refinements**

    -   Consistent color scheme
    -   Responsive layout
    -   Status badges with colors (see UI/UX Specifications)
    -   Professional typography

18. **Final verification**

    -   Run backend formatting check: `dotnet csharpier . --check`
    -   Run backend linting: `dotnet build` (StyleCop integrated)
    -   Run backend tests: `dotnet test`
    -   Run frontend formatting check: `npm run format:check`
    -   Run frontend linting: `ng lint`
    -   Run frontend tests: `ng test`
    -   Ensure all checks pass with zero warnings/errors

19. **Write README**
    -   Prerequisites (Node.js, .NET SDK)
    -   Backend setup, format, lint, and test instructions
    -   Frontend setup, format, lint, and test instructions
    -   API documentation

---

## Data Model Details

### Order Summary Response

```json
{
    "orderId": "ORD-001",
    "customerName": "John Doe",
    "totalAmount": 149.99,
    "currentStatus": "Shipped",
    "orderDate": "2025-12-28T10:30:00Z"
}
```

### Order History Response

```json
[
    {
        "status": "Order Placed",
        "timestamp": "2025-12-28T10:30:00Z",
        "notes": "Order received and confirmed"
    },
    {
        "status": "Processing",
        "timestamp": "2025-12-28T14:00:00Z",
        "notes": "Order is being prepared"
    },
    {
        "status": "Shipped",
        "timestamp": "2025-12-29T09:15:00Z",
        "notes": "Package handed to carrier"
    }
]
```

---

## UI/UX Specifications

### Page Layout

```
┌─────────────────────────────────────────────────┐
│                 Order Tracker                    │
├─────────────────────────────────────────────────┤
│  ┌─────────────────────────┐  ┌──────────────┐  │
│  │ Order Number: [_______] │  │ View Order   │  │
│  └─────────────────────────┘  └──────────────┘  │
│                                                  │
│  (Error message appears here if validation fails)│
├─────────────────────────────────────────────────┤
│                                                  │
│  ┌─ Order Summary ─────────────────────────────┐│
│  │ Order: ORD-001          Status: [Delivered] ││
│  │ Customer: John Doe                          ││
│  │ Total: $149.99                              ││
│  │ Order Date: Dec 28, 2025                    ││
│  └─────────────────────────────────────────────┘│
│                                                  │
│  ┌─ Order History ─────────────────────────────┐│
│  │ ● Order Placed    Dec 28, 10:30 AM          ││
│  │   Order received and confirmed              ││
│  │ ● Processing      Dec 28, 2:00 PM           ││
│  │   Order is being prepared                   ││
│  │ ● Shipped         Dec 29, 9:15 AM           ││
│  │   Package handed to carrier                 ││
│  └─────────────────────────────────────────────┘│
└─────────────────────────────────────────────────┘
```

### Component Visibility

| State                  | OrderSummaryComponent | OrderHistoryComponent |
| ---------------------- | --------------------- | --------------------- |
| Initial (no search)    | Hidden                | Hidden                |
| Loading                | Show spinner          | Show spinner          |
| Success                | Show data             | Show data             |
| Error (invalid format) | Hidden                | Hidden                |
| Error (not found)      | Hidden                | Hidden                |

-   Components only appear after a valid search result is returned
-   Each component shows its own loading spinner independently
-   Error messages display in the search area, not in child components

### Status Badge Colors

| Status           | Color  | Hex       |
| ---------------- | ------ | --------- |
| Order Placed     | Pink   | `#E91E63` |
| Processing       | Orange | `#FF9800` |
| Shipped          | Blue   | `#2196F3` |
| Out for Delivery | Yellow | `#FFEB3B` |
| Delivered        | Green  | `#4CAF50` |
| Cancelled        | Grey   | `#9E9E9E` |

### Order History Display

-   Timeline displayed vertically
-   **Oldest entries first** (chronological order)
-   Each entry shows: status, timestamp, notes
-   Visual timeline connector between entries

### Frontend Validation

-   Validate order ID format **before** calling API
-   Regex pattern: `^ORD-\d+$`
-   Show validation error immediately without API call
-   Clear previous results when starting new search

---

## Technical Decisions

| Decision            | Choice                             | Rationale                                                  |
| ------------------- | ---------------------------------- | ---------------------------------------------------------- |
| .NET Version        | .NET 10                            | Latest LTS (Dec 2025), supported until Nov 2028            |
| Angular Version     | 21                                 | Latest stable (Nov 2025), standalone components by default |
| Backend Testing     | xUnit + Moq + FluentAssertions     | Industry standard, excellent mocking support               |
| Frontend Testing    | Jasmine + Karma                    | Angular's default, well-integrated with CLI                |
| Backend Linting     | StyleCop.Analyzers + .editorconfig | Build-integrated, enforces C# conventions                  |
| Frontend Linting    | ESLint + @angular-eslint           | Angular's recommended linter, TypeScript support           |
| Backend Formatting  | CSharpier                          | Opinionated, consistent formatting, Prettier-like for C#   |
| Frontend Formatting | Prettier                           | Industry standard, integrates with ESLint                  |
| Styling             | SCSS + minimal CSS                 | Professional look without heavy framework overhead         |
| State Management    | Component-level                    | App is simple enough; no need for NgRx                     |
| API Pattern         | REST                               | Standard, matches requirements                             |
| Data Access         | Repository pattern                 | Clean separation, easy to swap for real DB                 |

---

## Error Handling Strategy

### Backend Error Response Format

All API errors return a consistent JSON structure:

```json
{
    "error": {
        "code": "INVALID_ORDER_FORMAT",
        "message": "The input is not a valid order number. Please enter an order number in the format \"ORD-000\"."
    }
}
```

### HTTP Status Codes & Messages

| Status | Code                   | Message                                                                                        |
| ------ | ---------------------- | ---------------------------------------------------------------------------------------------- |
| 400    | `INVALID_ORDER_FORMAT` | `The input is not a valid order number. Please enter an order number in the format "ORD-000".` |
| 404    | `ORDER_NOT_FOUND`      | `We currently have no order with order number "{orderId}".`                                    |
| 500    | `INTERNAL_ERROR`       | `An unexpected error occurred. Please try again later.`                                        |

### Backend

-   Global exception middleware returns consistent JSON errors
-   Model validation with `[Required]` attributes
-   404 for non-existent orders
-   Logging for debugging

### Frontend

-   Validates order ID format before calling API (regex: `^ORD-\d+$`)
-   Displays user-friendly error messages from API responses
-   Loading spinners shown independently for each component
-   Invalid format error: `The input is not a valid order number. Please enter an order number in the format "ORD-000".`

---

## Sample Orders (Seed Data)

| Order ID | Customer      | Status       | Items   |
| -------- | ------------- | ------------ | ------- |
| ORD-001  | John Doe      | Delivered    | $149.99 |
| ORD-002  | Jane Smith    | Shipped      | $89.50  |
| ORD-003  | Bob Wilson    | Processing   | $234.00 |
| ORD-004  | Alice Brown   | Order Placed | $67.25  |
| ORD-005  | Charlie Davis | Cancelled    | $199.99 |

---

## Implementation Summary

**7 Phases, 19 Steps**

-   Phase 1-3: Backend setup and TDD (8 steps)
-   Phase 4-6: Frontend setup and TDD (8 steps)
-   Phase 7: Polish and documentation (3 steps)

**TDD Cycles**: ~16 Red-Green-Refactor cycles total

---

## Finalized Decisions

1. **Order ID format**: Accept full order ID (e.g., "ORD-001")
2. **Styling approach**: Plain SCSS for demonstration of CSS skills
3. **API URL configuration**: Use Angular environments for proper configuration
4. **Status values**: Order Placed, Processing, Shipped, Out for Delivery, Delivered, Cancelled

---

## Plan Status: APPROVED

Ready for implementation.

