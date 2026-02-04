# StatsApi - Production-Ready Microservice

A minimal REST API microservice built with .NET 8, designed for Kubernetes deployment with full observability, security, and CI/CD automation.

## Overview

StatsApi is a production-ready microservice that demonstrates cloud-native patterns including:
- RESTful API with health checks
- Containerization with security best practices
- Kubernetes deployment via Helm
- Automated CI/CD with Azure DevOps
- Structured JSON logging (Serilog)
- Security hardening (non-root user, read-only filesystem, dependency scanning)

## API Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/healthz` | GET | Liveness probe - returns service health status |
| `/readyz` | GET | Readiness probe - checks if service is ready to handle traffic |
| `/stats` | GET | Returns app metadata and computed statistics from in-memory dataset |
| `/swagger` | GET | Swagger UI for API documentation |

### Example Responses

**GET /healthz**
```json
{
  "status": "healthy",
  "timestamp": "2026-02-03T10:30:00Z"
}
```

**GET /stats**
```json
{
  "metadata": {
    "version": "1.0.0",
    "gitSha": "abc123def",
    "environment": "Production"
  },
  "statistics": {
    "totalOrders": 7,
    "averageAmount": 206.64,
    "totalAmount": 1446.49,
    "p95Amount": 450.00,
    "ordersByStatus": [
      { "Status": "Completed", "Count": 4 },
      { "Status": "Pending", "Count": 2 },
      { "Status": "Cancelled", "Count": 1 }
    ]
  }
}
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/get-started)
- [Kubernetes cluster](https://kubernetes.io/) (local: Docker Desktop)
- [Helm 3](https://helm.sh/docs/intro/install/)
- [Azure DevOps account](https://dev.azure.com/) (for CI/CD)

## Local Development

### Run Locally

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run the API
cd src/StatsApi
dotnet run

# Access the API
curl http://localhost:5000/healthz
curl http://localhost:5000/stats
```

### Run Tests

```bash
# Run all tests
dotnet test

```

### Build Docker Image

```bash
# Build the image
docker build -t statsapi:local .

# Run container
docker run -p 8080:8080 -e APP_VERSION=1.0.0 -e GIT_SHA=local statsapi:local

# Test the container
curl http://localhost:8080/healthz
```

## Kubernetes Deployment

### Deploy with Helm

```bash
# Deploy to dev environment
helm install stats-api ./helm/stats-api \
  --namespace dev \
  --create-namespace \
  --values ./helm/stats-api/values-dev.yaml \
  --set image.tag=latest

# Verify deployment
kubectl get pods -n dev
kubectl get svc -n dev
kubectl get ingress -n dev

# Check logs
kubectl logs -f deployment/stats-api -n dev

# Port forward for local testing
kubectl port-forward svc/stats-api 8080:80 -n dev
```

### Deploy to Production

```bash
helm upgrade --install stats-api ./helm/stats-api \
  --namespace production \
  --create-namespace \
  --values ./helm/stats-api/values.yaml \
  --set image.tag=<git-sha> \
  --set image.repository=myacr.azurecr.io/stats-api
```

### Uninstall

```bash
helm uninstall stats-api -n dev
```

## CI/CD Pipeline

The project uses **Azure DevOps Pipelines** for automated build, test, and deployment.

### Pipeline Stages

1. **Build and Test**
   - Restore .NET dependencies
   - Build solution
   - Run unit tests
   - Build Docker image
   - Push to Azure Container Registry

2. **Deploy to Dev**
   - Install Helm
   - Deploy to Kubernetes dev namespace
   - Wait for rollout completion
   - Run smoke tests

### Required Service Connections

In Azure DevOps, configure:
- **Azure Container Registry** connection (name: `AzureContainerRegistry`)
- **Kubernetes Service Connection** (name: `k8s-dev-connection`)

### Pipeline Variables

Set these variables in Azure DevOps:
- `dockerRegistry`: Your ACR URL (e.g., `myacr.azurecr.io`)
- `k8sNamespace`: Target namespace (e.g., `dev`)

### Trigger Pipeline

The pipeline automatically triggers on:
- Push to `main` or `develop` branches
- Excludes changes to documentation files

## Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Application environment | Production |
| `APP_VERSION` | Application version | 1.0.0 |
| `GIT_SHA` | Git commit SHA | unknown |

### Helm Configuration

Customize deployment via `values.yaml` or `values-dev.yaml`:
- Resource limits and requests
- Replica count and autoscaling
- Ingress hosts and TLS
- ConfigMap settings
- Security context

## Security Features

- Non-root container user (UID 1000)
- Read-only root filesystem (with writable /tmp)
- Dropped all Linux capabilities
- No privilege escalation
- Pod security context enforcement
- Pod anti-affinity for high availability

## Observability

### Structured Logging

All logs are output in JSON format (Compact JSON) for easy ingestion by log aggregators:

```json
{"@t":"2026-02-03T10:30:00Z","@mt":"Stats endpoint called","Application":"StatsApi","Version":"1.0.0"}
```

### Health Checks

- **Liveness**: `/healthz` - Checks if the app is alive
- **Readiness**: `/readyz` - Checks if the app is ready to serve traffic

## Troubleshooting

### Quick Checks

```bash
# Check pod status
kubectl get pods -n dev

# View logs
kubectl logs -f deployment/stats-api -n dev

# Describe pod for events
kubectl describe pod <pod-name> -n dev

# Check HPA status
kubectl get hpa -n dev

# Exec into pod
kubectl exec -it <pod-name> -n dev -- /bin/sh
```

## Project Structure

```
.
├── src/
│   └── StatsApi/           # Main API application
├── tests/
│   └── StatsApi.Tests/     # Unit tests
├── helm/
│   └── stats-api/          # Helm chart
│       ├── templates/      # K8s manifests
│       ├── values.yaml     # Production values
│       └── values-dev.yaml # Development values
├── Dockerfile              # Multi-stage Docker build
├── azure-pipelines.yml     # Azure DevOps CI/CD
└── README.md               # This file
```

