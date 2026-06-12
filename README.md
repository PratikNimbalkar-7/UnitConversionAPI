# Unit Conversion API

## Overview

This project is an ASP.NET Core Web API that converts values between different units of measurement.

The API currently supports:

* Length Conversion
* Weight Conversion
* Temperature Conversion

The application is designed to be scalable and maintainable. Units are stored in a SQL Server database, allowing new units to be added without modifying the source code.

---

## Technologies Used

* ASP.NET Core 8 Web API
* Entity Framework Core
* SQL Server
* Repository Pattern
* Dependency Injection
* Swagger/OpenAPI
* Global Exception Handling Middleware

---

## Project Structure

```text
Controllers
│
├── ConversionController
├── UnitController
│
Data
│
├── ApplicationDbContext
│
Models
│
├── ConversionRequest
├── ConversionResponse
├── Unit
├── ConversionCategory
│
Repository
│
├── IUnitRepository
├── UnitRepository
│
Services
│
├── IConversionService
├── ConversionService
│
Middleware
│
├── GlobalExceptionMiddleware
```

---

## Database Design

### ConversionCategory

| Column | Type     |
| ------ | -------- |
| Id     | int      |
| Name   | nvarchar |

### Unit

| Column           | Type     |
| ---------------- | -------- |
| Id               | int      |
| CategoryId       | int      |
| Name             | nvarchar |
| Symbol           | nvarchar |
| ConversionFactor | decimal  |

---

## API Endpoints

### Convert Units

**POST**

```http
/api/conversion
```

Request:

```json
{
  "category": "Weight",
  "fromUnit": "Kilogram",
  "toUnit": "Pound",
  "value": 10
}
```

Response:

```json
{
  "originalValue": 10,
  "fromUnit": "Kilogram",
  "toUnit": "Pound",
  "convertedValue": 22.0462
}
```

---

### Get All Units

**GET**

```http
/api/unit
```

---

### Add Unit

**POST**

```http
/api/unit
```

Request:

```json
{
  "name": "Meter",
  "symbol": "m",
  "conversionFactor": 1,
  "categoryId": 1
}
```

---

### Update Unit

**PUT**

```http
/api/unit/{id}
```

---

### Delete Unit

**DELETE**

```http
/api/unit/{id}
```

---

## Temperature Conversion

Temperature conversion is handled separately because it cannot be calculated using a simple conversion factor.

Supported:

* Celsius → Fahrenheit
* Fahrenheit → Celsius

Formula:

```text
F = (C × 9/5) + 32

C = (F − 32) × 5/9
```

---

## Exception Handling

The application uses Global Exception Middleware to provide consistent error responses.

Example:

```json
{
  "success": false,
  "message": "Source unit 'XYZ' not found."
}
```

---

## How to Run the Application

### Prerequisites

* .NET 8 SDK
* SQL Server
* Visual Studio 2022

---

### Step 1: Clone Repository

```bash
git clone <repository-url>
```

---

### Step 2: Update Connection String

Open:

```text
appsettings.json
```

Update:

```json
"ConnectionStrings": {
  "DefaultConnection":
  "Server=YOUR_SERVER_NAME;Database=UnitConversionDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection":
  "Server=PRATIK\\SQLEXPRESS;Database=UnitConversionDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

---

### Step 3: Apply Migrations

```bash
dotnet ef migrations add InitialCreate

dotnet ef database update
```

---

### Step 4: Run Application

```bash
dotnet run
```

---

### Step 5: Open Swagger

```text
https://localhost:xxxx/swagger
```

---

## Design Decisions

### Why Repository Pattern?

Repository Pattern separates data access logic from business logic and improves maintainability.

### Why Dependency Injection?

Dependency Injection promotes loose coupling and makes the application easier to test.

### Why Global Exception Middleware?

Centralized exception handling reduces repetitive try-catch blocks and provides consistent API responses.

### Why Database-Driven Units?

The application is designed to support hundreds of units in the future. New units can be added directly to the database without modifying source code.

---

## Future Improvements

* Unit Tests using xUnit
* Fluent Validation
* Logging using Serilog
* Docker Support
* API Versioning
* Authentication & Authorization
* Admin UI for Unit Management

---

## Author

Pratik Nimbalkar
Software Engineer (.NET)
