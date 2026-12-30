---
name: load-testing
description: Write and run k6 load/stress scenarios for the VorshanPass API against the local Docker Compose stack, with explicit thresholds on latency and error rate, plus result interpretation. Use when asked to benchmark performance, simulate concurrent users, or verify capacity before release.
---

# Load Testing (k6)

Engine: **Grafana k6** — code-first JavaScript, container-friendly (`docker run --rm -i grafana/k6 run -`), no JVM/GUI overhead. Scripts live in `e2e/load/`.

## Scenarios to keep ready

1. **auth-loop**: register → login → token refresh; the hot path for every user.
2. **license-flow**: create product → issue license → activate → validate via API key.
3. **read-heavy**: paginated products/licenses lists; PDF report generation tested separately at low VUs (it is expensive).

## Conventions

- `K6_BASE_URL` from env (default: direct API or the frontend proxy URL — state which in the report header).
- Credentials come from a seeded user created inside the VU with unique data per iteration — never hardcoded.
- **Thresholds are mandatory**, e.g. `p(95) < 500`, `errors < 1%`. A run without thresholds is meaningless.
- Modes: smoke (1 VU / 30 s) → load (N VUs steady) → stress (spike/step ramp). Record VU count, duration, and result in the report header.
- Correlate server-side during runs: `docker stats`, container logs, and OTel/OpenObserve metrics when telemetry is configured.

## Report

`e2e/load/reports/<scenario>-<date>.md`: config (VUs/duration/thresholds), p50/p90/p95/p99, error rate, top failing endpoints, observations + next steps. Numbers, not vibes.

## Done when

Scenario scripts committed under `e2e/load/`, thresholds defined, run executed against the local stack only, report written with real measurements.
