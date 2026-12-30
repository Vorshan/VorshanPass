---
name: e2e-browser-testing
description: Add, run and maintain Playwright end-to-end (browser) tests for the VorshanPass frontend against the real backend stack. Use when asked to write UI tests, verify user flows in the browser, debug flaky E2E tests, or set up test automation.
---

# End-to-End Browser Testing

Engine: **Playwright Test** (`@playwright/test`). The project lives at `e2e/` in the repo root — a standalone project so E2E never pollutes the frontend bundle or Vite config, and can scale to API-level specs later.

> Reconnaissance-then-action pattern and server-lifecycle ideas adapted from Anthropic's official `webapp-testing` skill (Apache-2.0).

## Layout

```
e2e/
├── package.json          # @playwright/test (+ dotenv, axe plugin optional)
├── playwright.config.ts  # baseURL from env, projects, CI retries
├── tests/                # feature-based: auth/, products/, licenses/, apikeys/, theme/
│   └── *.spec.ts
├── pages/                # page objects for flows reused by >1 spec
├── fixtures/             # seeded users, test-data builders
└── utils/
```

## Running against the stack

1. Bring the stack up: `docker compose up -d api frontend` (preferred — mirrors production) or `./start.sh` for dev.
2. Env: `E2E_BASE_URL` defaults to `http://localhost:3000`; API traffic goes through the frontend proxy or directly at the API URL, configurable in `playwright.config.ts`.
3. Run: `npx playwright test` (add `--headed` / `-d` to debug). First run installs browsers: `npx playwright install chromium`.

## Conventions

- **Seed users via the register flow** (registration is enabled by default); generate a unique email per run (`e2e+<runid>@test.local`) so specs never collide or leak data between runs.
- **`data-testid` first**: every element under test gets a `data-testid`; selectors use `getByTestId()`. Role/text locators only as fallback. Never select by class names or component internals.
- **Page objects** for flows used in more than one spec (login, register, sidebar navigation).
- **Web-first assertions** (`expect(page).toBeVisible()`, `.toContainText()`); no fixed `waitForTimeout` except a documented exception; `retries: 2` in CI config.
- **Hermetic tests**: delete products/licenses/API keys created by the spec in `afterEach`.

## Debugging pattern

When a spec fails or you must explore a flow before automating it: navigate → wait for rendered/network-idle state → screenshot + inspect DOM → identify selectors from what actually rendered → codify into a spec. Inspecting before the app settles is the classic cause of flaky specs.

## Done when

`npx playwright test` passes against the running stack, new specs follow the conventions above, and no credentials or hardcoded ports exist outside config/env.
