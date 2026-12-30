---
name: VorshanPass Design System
description: Self-hosted licensing dashboard — Bootstrap-based light/dark system with one accent, a signature noise texture, and disciplined CSS-first motion.
colors:
  primary: "#0d6efd"
typography:
  display:
    fontFamily: "'DynaPuff', cursive"
    fontSize: "1.25rem"
    fontWeight: 600
  body:
    fontFamily: "Inter, ui-sans-serif, system-ui, -apple-system, sans-serif"
    fontSize: "1rem"
    fontWeight: 400
  code:
    fontFamily: "'JetBrains Mono', ui-monospace, 'SF Mono', 'Cascadia Code', monospace"
    fontSize: "0.85rem"
rounded:
  sm: "0.375rem"
  md: "0.5rem"
  lg: "1rem"
spacing:
  md: "16px"
components:
  button-primary:
    backgroundColor: "{colors.primary}"
    textColor: "#ffffff"
    rounded: "{rounded.sm}"
---

# Design System: VorshanPass

## Overview

**Creative North Star: "The Instrument Panel"** (provisional — alternatives below)

A licensing control room for operators who watch keys, activations, and reports from one console. The interface stays dense but legible: Bootstrap structure carries the hierarchy, a single accent marks anything interactive, and motion exists only to confirm that something changed. A faint film-grain texture (`noise-overlay`, 3% opacity) sits over everything — the signature that keeps flat, token-driven screens from feeling template-grade.

Light and dark are first-class: every surface resolves through `data-bs-theme` tokens, never hardcoded colors. The theme toggle animates as a circular reveal via the View Transitions API.

**Key Characteristics:**
- One accent (`primary`), applied consistently — interactive elements, focus glows, hover tints
- CSS-first motion: 0.15–0.35s transitions in `Animations.css`; framer-motion only for rare spring moments
- Theme-aware surfaces via Bootstrap tokens; no literal hex outside the documented palette
- Noise overlay + thin custom scrollbars as quiet brand marks
- DynaPuff display face against Inter body — playful identity, serious ergonomics

## Colors

One accent, two themes. `primary` is the only chromatic commitment (Bootstrap default unless intentionally overridden later); everything else resolves from Bootstrap surface tokens that flip with `data-bs-theme`.

### Primary
- **Signal Blue** (`#0d6efd` via `--bs-primary`): buttons, links, focus rings, active states. Hover tints use the primary at low alpha (row hover 6% light / 12% dark; focus glow 15%).

### Neutral
- Theme-driven surfaces and text from `--bs-body-bg`, `--bs-body-color`, `--bs-border-color`. Scrollbar thumb uses a neutral gray (`rgba(128,128,128,.3)`, hover `.5`) — the only non-theme color that stays fixed.

**The Single Accent Rule.** No surface carries more than one accent. Secondary and tertiary roles do not exist in this system; if an interaction needs emphasis, it gets the primary treatment, not a new hue.

## Typography

Display is DynaPuff (variable 400–700, used at weight 600) against Inter body with JetBrains Mono for code. The contrast — rounded display face vs neutral grotesque body — carries the brand without decoration doing the work.

### Hierarchy
- **Display** (1.25rem, 600, DynaPuff): auth screens' titles and the sidebar brand row only. Never used for data or long labels.
- **Body** (1rem, 400/500/600, Inter): everything else; weights 500–600 for emphasis inside copy.
- **Code** (0.85rem, JetBrains Mono): `code`, `pre`, `.font-mono` — API keys, endpoints, IDs. The only context where a monospace face is allowed; never for ordinary data labels.

## Layout

Bootstrap grid and container govern layout rhythm; spacing comes from the spacer scale (documented anchor: 16px table cell padding). Sidebar nav on the left with the content region beside it; tables use `.table-rounded` with horizontal scroll when dense. Mobile (<576px) converts navigation to a slide-in sidebar with backdrop and turns modals into bottom sheets.

## Elevation & Depth

Essentially flat — structure comes from borders (`--bs-border-color`) and background steps, not shadows. Shadows exist only where an element genuinely floats:

**Shadow Vocabulary:**
- Dropdown menu: `0 0.5rem 1rem rgba(0,0,0,.15)` with a 0.15s `dropdownIn` (translateY −4px, scale .96 → 1)
- Mobile sheet: `0 -2px 20px rgba(0,0,0,.3)`
- Focus indication is a glow, not elevation: `0 0 0 0.2rem rgba(primary, .15)` on inputs

**The Floating Things Rule.** A shadow appears only when an element leaves the plane (menu, sheet). Cards and panels stay borderless-shadow-free; decorative elevation reads as generated UI.

## Shapes

Three radii, applied by context: `sm` (0.375rem) for nav pills and buttons, `md` (0.5rem) for `.table-rounded` containers, `lg` (1rem) for the top corners of mobile sheets and dialogs. Scrollbar thumb takes a 3px radius. Tables clip their overflow so rounded corners survive.

## Components

**Button (primary).** Solid primary fill, white text, small radius, Bootstrap sizing/padding conventions; hover deepens per theme tokens. Disabled state follows `.btn:disabled` defaults.

**Table.** `.table-rounded` (md radius, 1px border, no bottom cell borders). Rows tint on hover with the primary at 6%/12%; row transition is a fast 0.15s background change — nothing else moves.

**Sidebar navigation.** Pill links with sm radius; hover adds a 3px translateX nudge plus a subtle light/white wash, and `.active` marks the current route. Mobile: slide-in with blurred backdrop (`blur(8px)` over `rgba(0,0,0,.3)`).

**Dropdown.** Enters with `dropdownIn` (0.15s, translateY + scale) and the floating shadow; items follow Bootstrap menu conventions.

**Modal / Dialog.** Enter is a 0.25s scale-and-rise (`cubic-bezier(0.16,1,0.3,1)`); backdrop is blurred. On mobile it becomes a bottom sheet (top radius lg, max-height 90vh).

**Toast.** Slides in from the right over 0.35s with the same spring-like easing; exits in 0.25s. Naming stays consistent with the action that triggered it.

**Utility animations.** `[data-animate]` exposes `pulse`, `spin`, and `fade-text` as declarative hooks — opacity oscillation only, used for empty-state icons and loading affordances. The spinner keeps a linear 0.8s rotation (`.animate-spin`).

**Noise overlay.** Fixed full-viewport fractal-noise SVG at 3% opacity, `pointer-events: none`, top of the stacking order. Quiet brand mark — never removed casually, never intensified.

## Do's and Don'ts

### Do:
- **Do** keep one accent: emphasize with the primary (tints, focus glows, active states), never a second hue
- **Do** resolve surfaces through Bootstrap theme tokens so light/dark both stay intentional
- **Do** keep UI-feedback motion short (≤0.35s) and CSS-first — `Animations.css` is the motion source of truth
- **Do** respect `prefers-reduced-motion` and visible focus rings; contrast ≥4.5:1 in both themes
- **Do** use DynaPuff only for display (brand/auth titles); let Inter do the reading

### Don't:
- **Don't** scatter entrance animations — one orchestrated moment per view beats fade-and-slide on every section
- **Don't** add decorative shadows to panels or cards; elevation belongs to floating elements only
- **Don't** use monospace for ordinary data labels or all-caps eyebrows above headings
- **Don't** introduce literal hex colors outside the documented palette; tokens flip with theme
- **Don't** reach for framer-motion when a CSS transition already covers the moment
