# huber-order-tracker

Order Status Tracker - A full-stack application with Angular frontend and .NET Web API backend.

## Project Timeline

12/30/2025 4:09 PM Create GitHub repo
12/30/2025 4:15 PM Begin planning with Claude Code
12/30/2025 5:00 PM Break for dinner

12/31/2025 8:00 AM Review and enhance plan
12/31/2025 9:00 AM Install latest versions of .NET & Angular
12/31/2025 9:05 AM Begin implementation
12/31/2025 10:30 AM Implementation complete, begin testing
12/31/2025 11:45 AM Testing complete

---

## Prerequisites

-   **.NET 10 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/10.0)
-   **Node.js 22+** - [Download](https://nodejs.org/)
-   **Angular CLI 21** - Install with `npm install -g @angular/cli`

---

## Backend Setup & Manual Testing

### Quick Start

1. **Navigate to the backend directory:**

    ```bash
    cd backend
    ```

2. **Restore dependencies:**

    ```bash
    dotnet restore
    ```

3. **Run the API:**

    ```bash
    cd HuberOrderTracker.Api
    dotnet run
    ```

    The API will start on **http://localhost:5000**

### Running Tests

```bash
# From the backend directory
dotnet test
```

Expected output: **16 tests passing**

### Code Quality Checks

```bash
# Run linting (StyleCop - integrated with build)
dotnet build

# Check formatting
dotnet csharpier check .

# Auto-format code
dotnet csharpier format .
```

---

## API Endpoints

### Base URL

```
http://localhost:5000/api
```

### Available Endpoints

#### 1. Get Order Details

```http
GET /api/orders/{orderId}
```

**Example Request:**

```bash
curl http://localhost:5000/api/orders/ORD-001
```

**Success Response (200 OK):**

```json
{
    "id": 1,
    "orderNumber": "ORD-001",
    "customerName": "John Doe",
    "totalAmount": 149.99,
    "currentStatus": "Delivered",
    "createdDate": "2025-12-28T10:30:00Z"
}
```

**Error Response - Invalid Format (400 Bad Request):**

```bash
curl http://localhost:5000/api/orders/INVALID
```

```json
{
    "error": {
        "code": "INVALID_ORDER_FORMAT",
        "message": "The input is not a valid order number. Please enter an order number in the format \"ORD-000\"."
    }
}
```

**Error Response - Not Found (404 Not Found):**

```bash
curl http://localhost:5000/api/orders/ORD-999
```

```json
{
    "error": {
        "code": "ORDER_NOT_FOUND",
        "message": "We currently have no order with order number \"ORD-999\"."
    }
}
```

#### 2. Get Order History

```http
GET /api/orders/{orderId}/history
```

**Example Request:**

```bash
curl http://localhost:5000/api/orders/ORD-001/history
```

**Success Response (200 OK):**

```json
[
    {
        "id": 1,
        "orderId": 1,
        "status": "Order Placed",
        "statusDate": "2025-12-28T10:30:00Z",
        "notes": "Order received and confirmed"
    },
    {
        "id": 2,
        "orderId": 1,
        "status": "Processing",
        "statusDate": "2025-12-28T14:00:00Z",
        "notes": "Order is being prepared"
    },
    {
        "id": 3,
        "orderId": 1,
        "status": "Shipped",
        "statusDate": "2025-12-29T09:15:00Z",
        "notes": "Package handed to carrier"
    },
    {
        "id": 4,
        "orderId": 1,
        "status": "Out for Delivery",
        "statusDate": "2025-12-30T07:00:00Z",
        "notes": "Package is out for delivery"
    },
    {
        "id": 5,
        "orderId": 1,
        "status": "Delivered",
        "statusDate": "2025-12-30T15:30:00Z",
        "notes": "Package delivered successfully"
    }
]
```

### Sample Orders (Seed Data)

| Order ID | Customer      | Status       | Total Amount |
| -------- | ------------- | ------------ | ------------ |
| ORD-001  | John Doe      | Delivered    | $149.99      |
| ORD-002  | Jane Smith    | Shipped      | $89.50       |
| ORD-003  | Bob Wilson    | Processing   | $234.00      |
| ORD-004  | Alice Brown   | Order Placed | $67.25       |
| ORD-005  | Charlie Davis | Cancelled    | $199.99      |

### Testing with PowerShell

If you prefer PowerShell over curl:

```powershell
# Get order details
Invoke-RestMethod -Uri "http://localhost:5000/api/orders/ORD-001" -Method Get

# Get order history
Invoke-RestMethod -Uri "http://localhost:5000/api/orders/ORD-001/history" -Method Get

# Test invalid format (returns error)
Invoke-RestMethod -Uri "http://localhost:5000/api/orders/INVALID" -Method Get

# Test non-existent order (returns error)
Invoke-RestMethod -Uri "http://localhost:5000/api/orders/ORD-999" -Method Get
```

---

## Frontend Setup & Development

### Quick Start

1. **Navigate to the frontend directory:**

    ```bash
    cd frontend
    ```

2. **Install dependencies:**

    ```bash
    npm install
    ```

3. **Start the development server:**

    ```bash
    npm start
    ```

    The application will start on **http://localhost:4200**

### Running Tests

```bash
# Run all tests
npm test

# Run tests in watch mode
npm test -- --watch
```

Expected output: **26 tests passing** (6 OrderService + 8 OrderSearch + 5 OrderSummary + 5 OrderHistory + 2 App)

### Code Quality Checks

```bash
# Run linting
npm run lint

# Auto-fix linting issues
npm run lint -- --fix

# Check code formatting
npm run format:check

# Auto-format code
npm run format

# Run both linting and formatting
npm run lint && npm run format
```

### Using the Application

1. **Ensure the backend API is running** on http://localhost:5000
2. **Open the frontend** at http://localhost:4200
3. **Enter an order number** in the format `ORD-001` to `ORD-005`
4. **View order details** including customer name, total amount, current status, and order date
5. **View order history** showing the complete timeline of status changes

### Sample Order Numbers

-   `ORD-001` - Delivered order for John Doe ($149.99)
-   `ORD-002` - Shipped order for Jane Smith ($89.50)
-   `ORD-003` - Processing order for Bob Wilson ($234.00)
-   `ORD-004` - New order for Alice Brown ($67.25)
-   `ORD-005` - Cancelled order for Charlie Davis ($199.99)

---

## Architecture

-   **Backend**: .NET 10 Web API with in-memory data store
-   **Frontend**: Angular 21 with standalone components
-   **Styling**: SCSS with responsive design and gradient themes
-   **Testing**: xUnit + Moq + FluentAssertions (backend), Vitest (frontend)
-   **Code Quality**: StyleCop, ESLint, Prettier, CSharpier

---

## Development Status

### ✅ Completed (All 7 Phases)

**Phase 1-3: Backend Implementation**

-   .NET 10 Web API with TDD approach
-   Data models (Order, OrderStatusHistory)
-   OrderService with in-memory seed data
-   RESTful endpoints with validation
-   Global error handling middleware
-   16 passing backend tests

**Phase 4: Frontend Project Setup**

-   Angular 21 standalone application
-   TypeScript models matching backend
-   Project structure and configuration

**Phase 5: Frontend Services**

-   OrderService with HttpClient
-   RxJS Observable-based API calls
-   6 passing service tests

**Phase 6: Frontend Components**

-   OrderSearchComponent (container)
-   OrderSummaryComponent (presentation)
-   OrderHistoryComponent (presentation)
-   Client-side validation (ORD-XXX format)
-   18 passing component tests

**Phase 7: Visual Design & Verification**

-   Gradient purple theme (#667eea to #764ba2)
-   Color-coded status badges
-   Timeline visualization for order history
-   Responsive mobile-friendly layout
-   All 42 tests passing (16 backend + 26 frontend)
-   Code quality verification complete

---

## Project Structure

```
huber-order-tracker/
├── backend/
│   ├── HuberOrderTracker.Api/          # Web API project
│   │   ├── Controllers/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── Middleware/
│   ├── HuberOrderTracker.Api.Tests/    # xUnit test project
│   └── HuberOrderTracker.Api.sln
├── frontend/                            # Angular 21 application
│   ├── src/app/
│   │   ├── models/
│   │   ├── services/
│   │   └── components/
│   └── package.json
└── .specs/                              # Project specifications
```
