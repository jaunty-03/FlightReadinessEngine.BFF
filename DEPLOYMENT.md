# GCP Deployment Guide - Flight Readiness BFF

This guide provides step-by-step instructions for deploying the Flight Readiness BFF to Google Cloud Platform (GCP) using Cloud Run.

## Prerequisites

### Local Environment
- Google Cloud SDK installed ([Installation Guide](https://cloud.google.com/sdk/docs/install))
- Docker Desktop installed and running
- .NET 8.0 SDK installed
- Git repository access

### GCP Project Setup
```powershell
# Install Google Cloud SDK (if not already installed)
# Download from: https://cloud.google.com/sdk/docs/install

# Authenticate with GCP
gcloud auth login

# Set your project ID
$PROJECT_ID = "your-gcp-project-id"
gcloud config set project $PROJECT_ID

# Enable required APIs
gcloud services enable cloudbuild.googleapis.com
gcloud services enable run.googleapis.com
gcloud services enable containerregistry.googleapis.com
gcloud services enable artifactregistry.googleapis.com
```

## Deployment Options

Choose one of the following deployment methods:

### Option 1: Automated CI/CD with Cloud Build (Recommended)

#### 1. Set up Cloud Build Trigger

```powershell
# Connect your Git repository to Cloud Build
# Go to: https://console.cloud.google.com/cloud-build/triggers
# Click "Connect Repository" and follow the wizard

# Or use gcloud:
gcloud builds triggers create github `
  --repo-name=FlightReadinessEngine-bff `
  --repo-owner=your-github-org `
  --branch-pattern=^main$ `
  --build-config=cloudbuild.yaml `
  --substitutions=_FUNCTION_APP_URL="https://your-function-app.azurewebsites.net"
```

#### 2. Push to trigger deployment

```powershell
git add .
git commit -m "Deploy to GCP"
git push origin main

# Monitor build progress
gcloud builds list --limit=5
gcloud builds log [BUILD_ID] --stream
```

### Option 2: Manual Deployment with Cloud Build

```powershell
# Navigate to project root (where cloudbuild.yaml is located)
cd c:\Users\PXX8DRY\source\repos\FlightReadinessEngine-bff

# Submit build
gcloud builds submit --config=cloudbuild.yaml `
  --substitutions=_FUNCTION_APP_URL="https://your-function-app.azurewebsites.net"

# This will:
# 1. Build Docker image
# 2. Push to Google Container Registry
# 3. Deploy to Cloud Run
# 4. Configure environment variables
```

### Option 3: Local Build and Deploy

#### 1. Build Docker image locally

```powershell
cd FlightReadinessEngine.BFF

# Build the image
docker build -t gcr.io/$PROJECT_ID/flight-readiness-bff:latest .

# Test locally (optional)
docker run -p 8080:8080 `
  -e FUNCTION_APP_BASE_URL="https://your-function-app.azurewebsites.net" `
  -e ASPNETCORE_ENVIRONMENT="Production" `
  gcr.io/$PROJECT_ID/flight-readiness-bff:latest

# Test health endpoint
Invoke-RestMethod -Uri "http://localhost:8080/health"
```

#### 2. Push to Google Container Registry

```powershell
# Configure Docker to use gcloud as a credential helper
gcloud auth configure-docker

# Push the image
docker push gcr.io/$PROJECT_ID/flight-readiness-bff:latest
```

#### 3. Deploy to Cloud Run

```powershell
gcloud run deploy flight-readiness-bff `
  --image gcr.io/$PROJECT_ID/flight-readiness-bff:latest `
  --platform managed `
  --region us-central1 `
  --allow-unauthenticated `
  --port 8080 `
  --memory 512Mi `
  --cpu 1 `
  --min-instances 1 `
  --max-instances 10 `
  --timeout 300 `
  --set-env-vars FUNCTION_APP_BASE_URL="https://your-function-app.azurewebsites.net" `
  --set-env-vars ASPNETCORE_ENVIRONMENT="Production" `
  --set-env-vars FRONTEND_URL="https://your-frontend.com"
```

## Configuration

### Environment Variables

Set these environment variables in Cloud Run:

| Variable | Description | Example |
|----------|-------------|---------|
| `FUNCTION_APP_BASE_URL` | Azure Function App URL | `https://your-function-app.azurewebsites.net` |
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Production` |
| `FRONTEND_URL` | Allowed CORS origins (comma-separated) | `https://your-frontend.com,https://www.your-frontend.com` |

### Update Cloud Run Service Configuration

```powershell
# Update environment variables
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --update-env-vars FUNCTION_APP_BASE_URL="https://new-url.azurewebsites.net"

# Update resource limits
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --memory 1Gi `
  --cpu 2

# Update scaling
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --min-instances 2 `
  --max-instances 20
```

## Post-Deployment Verification

### 1. Get Service URL

```powershell
$SERVICE_URL = gcloud run services describe flight-readiness-bff `
  --platform managed `
  --region us-central1 `
  --format "value(status.url)"

Write-Host "Service URL: $SERVICE_URL"
```

### 2. Test Health Endpoint

```powershell
Invoke-RestMethod -Uri "$SERVICE_URL/health"

# Expected response:
# Status: Healthy
```

### 3. Test API Documentation

```powershell
# Open Swagger UI in browser
Start-Process "$SERVICE_URL/api-docs"
```

### 4. Test Dashboard Endpoint

```powershell
$response = Invoke-RestMethod -Uri "$SERVICE_URL/api/dashboard/maintenance"
$response | ConvertTo-Json -Depth 5
```

### 5. Test Agent Endpoint

```powershell
$body = @{
    userQuery = "Which aircraft have pending critical maintenance?"
} | ConvertTo-Json

$response = Invoke-RestMethod `
    -Uri "$SERVICE_URL/api/agent/query" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"

$response | ConvertTo-Json -Depth 5
```

## Monitoring and Logging

### View Logs

```powershell
# Stream logs in real-time
gcloud run services logs tail flight-readiness-bff `
  --platform managed `
  --region us-central1

# View recent logs
gcloud run services logs read flight-readiness-bff `
  --platform managed `
  --region us-central1 `
  --limit 100

# Filter logs by severity
gcloud run services logs read flight-readiness-bff `
  --platform managed `
  --region us-central1 `
  --log-filter="severity>=ERROR"
```

### View Metrics

```powershell
# Open Cloud Run metrics in browser
$SERVICE_URL_ENCODED = [System.Web.HttpUtility]::UrlEncode("flight-readiness-bff")
Start-Process "https://console.cloud.google.com/run/detail/us-central1/$SERVICE_URL_ENCODED/metrics?project=$PROJECT_ID"
```

### Set up Alerts

```powershell
# Create alert policy for high error rate
gcloud alpha monitoring policies create `
  --notification-channels=CHANNEL_ID `
  --display-name="BFF High Error Rate" `
  --condition-display-name="Error rate > 5%" `
  --condition-threshold-value=0.05 `
  --condition-threshold-duration=300s
```

## Troubleshooting

### Issue: Container fails to start

**Solution**: Check logs for startup errors

```powershell
gcloud run services logs read flight-readiness-bff `
  --platform managed `
  --region us-central1 `
  --limit 50
```

### Issue: Health check failing

**Possible causes**:
1. Port 8080 not exposed
2. Function App URL not configured
3. Health endpoint not responding

**Solution**:
```powershell
# Check environment variables
gcloud run services describe flight-readiness-bff `
  --platform managed `
  --region us-central1 `
  --format="value(spec.template.spec.containers[0].env)"

# Update FUNCTION_APP_BASE_URL
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --update-env-vars FUNCTION_APP_BASE_URL="https://correct-url.azurewebsites.net"
```

### Issue: CORS errors

**Solution**: Update FRONTEND_URL environment variable

```powershell
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --update-env-vars FRONTEND_URL="https://your-frontend.com,https://www.your-frontend.com"
```

### Issue: 502 Bad Gateway

**Possible causes**:
1. Container crashes on startup
2. Application takes too long to start
3. Function App is unreachable

**Solution**:
```powershell
# Increase timeout
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --timeout 600

# Check if Function App is reachable
Test-NetConnection -ComputerName your-function-app.azurewebsites.net -Port 443
```

## Rollback

### Rollback to previous revision

```powershell
# List revisions
gcloud run revisions list `
  --service flight-readiness-bff `
  --region us-central1

# Rollback to specific revision
gcloud run services update-traffic flight-readiness-bff `
  --region us-central1 `
  --to-revisions=flight-readiness-bff-00002-abc=100
```

## Security Best Practices

### 1. Use Secret Manager for sensitive data

```powershell
# Create secret
echo "your-secret-value" | gcloud secrets create function-app-api-key --data-file=-

# Grant Cloud Run access to secret
gcloud secrets add-iam-policy-binding function-app-api-key `
  --member=serviceAccount:$PROJECT_NUMBER-compute@developer.gserviceaccount.com `
  --role=roles/secretmanager.secretAccessor

# Mount secret as environment variable
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --update-secrets=FUNCTION_APP_API_KEY=function-app-api-key:latest
```

### 2. Enable authentication (if needed)

```powershell
# Require authentication
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --no-allow-unauthenticated
```

### 3. Use VPC Connector for private network access

```powershell
# Create VPC connector
gcloud compute networks vpc-access connectors create bff-connector `
  --region us-central1 `
  --range 10.8.0.0/28

# Attach to Cloud Run service
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --vpc-connector bff-connector
```

## Cost Optimization

### 1. Adjust instance settings

```powershell
# Reduce minimum instances to 0 for development
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --min-instances 0

# Reduce memory allocation
gcloud run services update flight-readiness-bff `
  --region us-central1 `
  --memory 256Mi
```

### 2. Set up budget alerts

```powershell
# Go to: https://console.cloud.google.com/billing/budgets
# Create budget for Cloud Run spend
```

## Additional Resources

- [Cloud Run Documentation](https://cloud.google.com/run/docs)
- [Cloud Build Documentation](https://cloud.google.com/build/docs)
- [Container Registry Documentation](https://cloud.google.com/container-registry/docs)
- [.NET on GCP](https://cloud.google.com/dotnet/docs)

## Support

For deployment issues, contact the Flight Operations Team or create an issue in the repository.
