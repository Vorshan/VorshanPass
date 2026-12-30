# Skills — sources & licenses

| Skill | Origin | License |
|---|---|---|
| `security-audit` | [cloudflare/security-audit-skill](https://github.com/cloudflare/security-audit-skill) (vendored copy) | MIT |
| `impeccable` | [pbakaus/impeccable](https://github.com/pbakaus/impeccable) (`.agents` build, vendored copy) | Apache-2.0 |
| ~~`vorshanpass-stack-security`~~ | removed 2026-12-28 (user decision); use the vendored `security-audit` + ad-hoc stack checks | — |
| ~~`vorshanpass-design-language`~~ | migrated into root `DESIGN.md` (impeccable canonical format) on 2026-12-28; folder removed | — |
| `e2e-browser-testing` | adapted from Anthropic [webapp-testing](https://github.com/anthropics/skills) (Apache-2.0), restructured for this repo | internal |
| `load-testing` | written for this project (k6 patterns) | internal |
| `project-changelog` | converted from the project's former `.dsh` skill | internal |

> The project's design language now lives in root `DESIGN.md`, written in the impeccable canonical format
> (frontmatter tokens + Overview → Do's and Don'ts sections). Regenerate/refresh it with `/impeccable document`.
> Notes: DESIGN.md is a manual migration from scanned code; running `/impeccable document` later will also produce
> `.impeccable/design.json` (sidecar) for live-mode panel rendering. PRODUCT.md is still pending (`/impeccable init`).

Vendored copies are pristine — update by re-cloning upstream and copying again:

```bash
cd ~/src/security-audit-skill && git pull   # then: cp -rL skills/security-audit ../../Source/VorshanStudios/VorshanPass/.agents/skills/
cd ~/src/impeccable && git pull             # then: cp -rL .agents/skills/impeccable <repo>/.agents/skills/
```

Upstream LICENSE files are included in each vendored folder (MIT / Apache-2.0).
