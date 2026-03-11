# Project Health Monitor API

A minimal but production-style ASP.NET Core Web API that calculates and exposes project health information based on progress and budget utilization metrics.

## Features Included
- **REST Endpoints**: `POST /api/project/progress` and `POST /risk/evaluate`
- **Clean Layers**: Controllers, Services, DTOs, Middleware.
- **Validation**: Data Annotations and `IValidatableObject` implementation on DTOs.
- **Async Processing**: Simulated async external service call in `RiskEvaluationService`.
- **Global Error Handling**: Custom `GlobalExceptionMiddleware` to intercept unhandled exceptions and return JSON.
- **Swagger**: Easily test API endpoints via Swagger UI.
- **Dependency Injection**: Services injected via scoped lifetimes.

## Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later (Built using .NET 10.0 but compatible conceptually).

## Getting Started

1. **Clone/Navigate to Project**
   Navigate to the directory containing the project:
   ```bash
   cd ProjectHealthMonitor
   ```

2. **Restore Packages & Build**
   ```bash
   dotnet restore
   dotnet build
   ```

3. **Run the API**
   ```bash
   dotnet run
   ```

4. **Explore the API (Swagger UI)**
   Once the application is running, open a browser and navigate to:
   - `https://localhost:<port>/swagger` (or `http://localhost:<port>/swagger`)
   Check the console output for the specific port that ASP.NET Core has selected.

## Endpoints

### 1. Evaluate Project Progress
**URL**: `/api/project/progress`
**Method**: `POST`

**Request Body Example**:
```json
{
  "projectName": "Downtown Highrise",
  "siteEngineerName": "John Doe",
  "totalFloorsPlanned": 20,
  "floorsCompleted": 9,
  "totalBudget": 5000000.0,
  "amountSpent": 3000000.0
}
```

### 2. Evaluate Project Risk
**URL**: `/risk/evaluate`
**Method**: `POST`

**Request Body Example**:
```json
{
  "projectName": "Highway Expansion",
  "siteEngineerName": "Jane Smith",
  "totalFloorsPlanned": 10,
  "floorsCompleted": 2,
  "totalBudget": 1000000.0,
  "amountSpent": 600000.0
}
```

## Health Logic Explained
- **On Track**: Completion % ≥ Budget Utilization %
- **Over Budget Risk**: Budget Utilization % > Completion % + 15%
- **Critical Delay**: Completion % < 30% AND Budget Utilization % > 50%
- **Needs Monitoring**: Everything else.
