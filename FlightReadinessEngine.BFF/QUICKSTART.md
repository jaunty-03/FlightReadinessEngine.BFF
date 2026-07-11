# Quick Start Guide - Flight Readiness BFF API

## Overview
This guide will help you quickly set up and test the Flight Readiness BFF API.

## Prerequisites

1. ✅ .NET 8.0 SDK installed
2. ✅ Flight Readiness Function App running on `http://localhost:7041`
3. ✅ Visual Studio Code or Visual Studio 2022

## Step 1: Restore Dependencies

```powershell
cd c:\Users\PXX8DRY\source\repos\FlightReadinessEngine-bff\FlightReadinessEngine.BFF
dotnet restore
```

## Step 2: Build the Project

```powershell
dotnet build
```

## Step 3: Verify Function App is Running

Make sure the Function App is running:

```powershell
# Navigate to Function App directory
cd C:\Users\PXX8DRY\Source\Repos\FlightReadinessEngine-Functions

# Run the Function App
func start
```

The Function App should start on `http://localhost:7041`

## Step 4: Run the BFF API

```powershell
# Navigate back to BFF directory
cd c:\Users\PXX8DRY\source\repos\FlightReadinessEngine-bff\FlightReadinessEngine.BFF

# Run the API
dotnet run
```

The API will start on:
- HTTPS: `https://localhost:7042`
- HTTP: `http://localhost:5042`

## Step 5: Access Swagger UI

Open your browser and navigate to:
```
https://localhost:7042
```

You should see the Swagger UI with all available endpoints.

## Step 6: Test with Sample Queries

### Using Swagger UI

1. Click on **POST /api/readiness/query**
2. Click **Try it out**
3. Enter a sample query:
```json
{
  "userQuery": "Is flight AA-123 ready?"
}
```
4. Click **Execute**

### Using VS Code REST Client

1. Install the **REST Client** extension in VS Code
2. Open `FlightReadinessEngine.BFF.http`
3. Click "Send Request" above any test case

### Using PowerShell

```powershell
$body = @{
    userQuery = "Is flight AA-123 ready?"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7042/api/readiness/query" `
    -Method POST `
    -Body $body `
    -ContentType "application/json" `
    -SkipCertificateCheck
```

### Using cURL

```bash
curl -X POST https://localhost:7042/api/readiness/query \
  -H "Content-Type: application/json" \
  -d '{"userQuery": "Is flight AA-123 ready?"}' \
  -k
```

## Sample Queries to Test

### 1. Comprehensive Readiness
```json
{"userQuery": "Is flight AA-123 ready?"}
```

Expected Response:
```json
{
  "success": true,
  "intent": "comprehensive_readiness",
  "extractedFlightIds": ["AA-123"],
  "targetEndpoint": "/api/flight/comprehensive-readiness",
  "data": {
    "flightId": "AA-123",
    "finalDispatchDecision": "APPROVED_FOR_DEPARTURE",
    "criticalRiskSynthesis": "...",
    "domainClearanceChecklist": { ... },
    "masterActionItems": []
  }
}
```

### 2. Crew Readiness
```json
{"userQuery": "Check crew status for AI-101"}
```

### 3. Maintenance Check
```json
{"userQuery": "Is maintenance complete for FL-456?"}
```

### 4. Multiple Flights
```json
{"userQuery": "Compare readiness for AA-123, AI-456, FL-789"}
```

## Troubleshooting

### Problem: Cannot connect to Function App

**Error:** `Function App returned error`

**Solution:**
1. Verify Function App is running: `http://localhost:7041/api/health`
2. Check `appsettings.json` has correct `FunctionApp:BaseUrl`
3. Ensure no firewall is blocking local connections

### Problem: Invalid Intent

**Error:** `UNKNOWN_INTENT`

**Solution:**
- Ensure query includes a flight ID (e.g., "AA-123")
- Use domain keywords: crew, fuel, maintenance, etc.
- Try example queries from `/api/readiness/examples`

### Problem: SSL Certificate Error

**Error:** `SSL certificate validation failed`

**Solution:**
- Use `http://localhost:5042` instead of HTTPS
- Or trust the development certificate:
```powershell
dotnet dev-certs https --trust
```

### Problem: CORS Error (from React)

**Error:** `CORS policy blocked`

**Solution:**
1. Check `Program.cs` has your React app origin in CORS policy
2. Ensure React app is running on `http://localhost:3000` or `5173`
3. Add custom origin if needed:
```csharp
policy.WithOrigins("http://localhost:3000", "http://localhost:YOUR_PORT")
```

## Integration with React

### Step 1: Install Dependencies

```bash
npm install
```

### Step 2: Create the Component

Copy `SampleReactComponent.tsx` to your React project:
```bash
cp SampleReactComponent.tsx <your-react-app>/src/components/FlightReadinessDashboard.tsx
```

### Step 3: Use the Component

```tsx
import FlightReadinessDashboard from './components/FlightReadinessDashboard';

function App() {
  return (
    <div className="App">
      <FlightReadinessDashboard />
    </div>
  );
}
```

### Step 4: Test the Integration

1. Start the BFF API: `dotnet run`
2. Start your React app: `npm start`
3. Navigate to the dashboard
4. Enter a query: "Is flight AA-123 ready?"

## API Endpoints Reference

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/readiness/query` | POST | Process natural language query |
| `/api/readiness/health` | GET | Health check |
| `/api/readiness/examples` | GET | Get example queries |

## Configuration Files

### appsettings.json
```json
{
  "FunctionApp": {
    "BaseUrl": "http://localhost:7041",
    "TimeoutSeconds": 120
  }
}
```

### launchSettings.json
Located in `Properties/launchSettings.json`:
- Defines the ports (7042 for HTTPS, 5042 for HTTP)
- Configure launch profiles

## Next Steps

1. ✅ Test all example queries in `FlightReadinessEngine.BFF.http`
2. ✅ Integrate with React frontend using `SampleReactComponent.tsx`
3. ✅ Customize the intent classifier for your specific needs
4. ✅ Add authentication/authorization if needed
5. ✅ Deploy to production environment

## Production Deployment

### 1. Update Configuration

Update `appsettings.Production.json`:
```json
{
  "FunctionApp": {
    "BaseUrl": "https://your-function-app.azurewebsites.net",
    "TimeoutSeconds": 120
  }
}
```

### 2. Build for Production

```powershell
dotnet publish -c Release -o ./publish
```

### 3. Deploy to Azure App Service

```powershell
az webapp deploy --resource-group YourResourceGroup `
  --name YourAppName `
  --src-path ./publish
```

## Support

For detailed documentation, see [README.md](README.md)

For issues:
1. Check the logs in the console output
2. Verify Function App is accessible
3. Test with Swagger UI first
4. Review example queries

---

**Quick Reference:**
- BFF API: `https://localhost:7042`
- Swagger UI: `https://localhost:7042`
- Function App: `http://localhost:7041`
- Health Check: `https://localhost:7042/api/readiness/health`
