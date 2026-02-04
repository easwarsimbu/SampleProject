# Senior Software & DevOps Engineer – Technical Assessment

## Overview

**Scenario:** You’re building a small, production‑ready microservice and deploying it two ways:

1) to **Kubernetes** (the long‑term target), and  
2) to **IIS** (supporting a legacy pathway while we modernize).

We care about **quality, automation, security, and clarity**. Keep the solution pragmatic and production‑ready.

- **Timebox:** Aim for **6–8 hours** for core tasks. Clearly mark any **stretch goals**.
- **Submission:** Git repository + README + Helm chart + IIS scripts + CI workflows. Optional short video (5–10 min).
- **Final Interview:** Demo + architecture deep dive + Q&A.

---

## What to Build

A minimal **REST API** (choose **.NET 8** or **Python**) with 2 endpoints:

- `GET /healthz` → returns `200` and simple payload.  
- `GET /stats` → returns app metadata (version, git SHA) and a single **computed statistic** from an in‑memory dataset (e.g., average, percentile, count by status).

**Operational features:**

- **Containerization** with a Dockerfile.
- **Probes:** `/healthz` for liveness and `/readyz` for readiness (may reuse `/healthz` if justified).
- **Observability:** expose Prometheus metrics at `/metrics` and structured logs (JSON recommended).

---

## CI/CD Requirements (GitHub Actions preferred; Jenkins acceptable)

### Build & Test pipeline

- Build for .NET or Python.
- Run unit tests and publish coverage.
- Static analysis & dependency scanning.
- Build and tag Docker image (`app:<git-sha>`).

### Deploy pipelines

- **Kubernetes deploy** using **Helm** to a `dev` environment.
- **IIS deploy** using **PowerShell** automation (run on our side).

### Security & Quality Gates

- Must fail if:
  - unit tests fail
  - high-severity dependencies found  
- No secrets stored in the repo; use **GitHub Secrets** & **Environments**.

---

## Kubernetes Requirements

Provide a **Helm chart** including:

- Deployment  
- Service  
- Ingress  
- ConfigMap & Secret  
- HPA (CPU or memory)  
- Rolling update configuration  
- Resource `requests` & `limits`
- `values.yaml` + `values-dev.yaml`

**Security minimums:**

- runAsNonRoot (if feasible)
- readOnlyRootFilesystem (if feasible)

**Observability:**

- `/metrics` endpoint  
- Prometheus scrape annotation

---

## IIS Requirements

Provide **PowerShell** scripts that:

- Install/enable IIS features (if missing).
- Create/update:
  - Website  
  - App Pool  
  - HTTP + HTTPS bindings (self-signed certificate if needed)
- Deploy the application artifacts.
- Support either:
  - .NET running in‑proc on IIS, **or**  
  - Kestrel behind IIS using reverse proxy.
- Be **idempotent** — running twice should not break anything.

Also include a **CI step** calling these scripts (executed on a Windows runner on our end).

---

## Deliverables

Your repo must include:

- `/src` – app code  
- `/tests` – unit tests  
- `/helm/<chart>` – Helm chart  
- `/iis` – PowerShell scripts  
- `.github/workflows` – CI/CD  
- `README.md` – how to run, test, deploy  
- `ARCHITECTURE.md` – design & trade-offs  
- `RUNBOOK.md` – monitoring, scaling, troubleshooting  

Optional: 5–10 minute walkthrough video.

---

## Stretch Goals (Optional)

- Blue/Green or Canary deploys in Kubernetes.
- SBOM + container scanning (e.g., Syft/Trivy).
- OpenTelemetry traces and/or Grafana dashboard JSON.
- Automated post-deploy smoke tests.
- Branch protections & PR policies.

---

## Suggested Repository Structure

```
.
├─ src/
│  ├─ api/
│  └─ ...
├─ tests/
│  └─ unit/
├─ helm/
│  └─ app-chart/
│     ├─ Chart.yaml
│     ├─ templates/
│     │  ├─ deployment.yaml
│     │  ├─ service.yaml
│     │  ├─ ingress.yaml
│     │  ├─ hpa.yaml
│     │  ├─ configmap.yaml
│     │  └─ secret.yaml
│     ├─ values.yaml
│     └─ values-dev.yaml
├─ iis/
│  ├─ setup.ps1
│  ├─ deploy.ps1
│  └─ remove.ps1
├─ .github/
│  └─ workflows/
│     ├─ build.yml
│     ├─ deploy-k8s.yml
│     └─ deploy-iis.yml
├─ Dockerfile
├─ README.md
├─ ARCHITECTURE.md
└─ RUNBOOK.md
```

---

## Submission

Submit a Git repository containing all deliverables.  
We will execute the pipelines against our own infrastructure.

Good luck — we’re looking for **clear thinking, strong engineering craft, and robust DevOps discipline**.
