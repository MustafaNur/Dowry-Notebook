---
name: "Contemporary Heirloom"
description: "An editorial, warm-minimalist design system for a personal dowry planning and home preparation mobile application."
---

## Overview

**Contemporary Heirloom — A Personal Journey to Your New Home** is a calm, tactile, and deeply personal lifestyle design system crafted for iOS and Android. Rather than feeling like a utilitarian checklist, e-commerce catalog, or SaaS budget spreadsheet, the interface feels like an art-directed print journal and home curation studio.

The aesthetic blends **warm minimalism** with **contemporary editorial design** and **subtle luxury**: generous breathing room, asymmetrical editorial compositions, refined serif typography paired with clean humanist sans-serif UI controls, and a grounded palette of Warm Ivory, Deep Plum, Soft Sage, Oat Beige, and Muted Terracotta. Every interaction supports both solo curation and quiet couple collaboration.

## Colors

Warm Ivory (`#F5F0E8`) serves as the dominant canvas, evoking archival cotton paper. Deep Plum (`#44313F`) anchors primary actions, active navigation states, and key editorial titles. Soft Sage (`#A0A994`) supports calm progress indicators and acquired states, Oat Beige (`#D9CBB9`) forms soft tonal containers and hairlines, and Muted Terracotta (`#B77F68`) is reserved strictly for selective editorial highlights and milestone accents. Soft Ink (`#292725`) provides high-legibility body copy without harsh pure black.

- **Do not use all colors equally:** Ivory and Soft Ink carry ~80% of the visual weight; Deep Plum carries primary focus; Sage and Terracotta appear sparingly.
- **Accessible pairing:** Always pair surfaces with their matching `on-*` foreground token.

```yaml
colors:
  warm-ivory: "#F5F0E8"
  deep-plum: "#44313F"
  soft-sage: "#A0A994"
  oat-beige: "#D9CBB9"
  muted-terracotta: "#B77F68"
  soft-ink: "#292725"
  light:
    primary: "#44313F"
    on-primary: "#F5F0E8"
    primary-container: "#F7DAED"
    on-primary-container: "#271623"
    secondary: "#A0A994"
    on-secondary: "#161E10"
    secondary-container: "#DDE6CF"
    on-secondary-container: "#161E10"
    tertiary: "#B77F68"
    on-tertiary: "#211A0F"
    tertiary-container: "#FFDBCD"
    on-tertiary-container: "#331203"
    surface: "#F5F0E8"
    surface-container-lowest: "#FFFBFF"
    surface-container-low: "#EFE0CE"
    surface-container: "#E7DAC8"
    surface-container-high: "#D9CBB9"
    on-surface: "#292725"
    on-surface-variant: "#4F4538"
    outline: "#817566"
    outline-variant: "#D9CBB9"
    error: "#BA1A1A"
    on-error: "#FFFFFF"
    error-container: "#FFDAD6"
    on-error-container: "#410002"
```

## Typography

An editorial pairing of **Crimson Pro** for expressive, literary headings and **Lato** for warm, effortless mobile legibility, complemented by **Spline Sans Mono** for tabular budget figures, prices, and item counts.

- Use `-mobile` tokens (`display-lg-mobile`, `headline-lg-mobile`) on mobile viewports.
- Apply `tabular-nums` to all currency values, percentages, and item counters.

```yaml
typography:
  display-lg:
    fontFamily: "Crimson Pro"
    fontSize: 40px
    fontWeight: 500
    lineHeight: 44px
    letterSpacing: -0.5px
  display-lg-mobile:
    fontFamily: "Crimson Pro"
    fontSize: 30px
    fontWeight: 500
    lineHeight: 34px
    letterSpacing: -0.4px
  headline-lg:
    fontFamily: "Crimson Pro"
    fontSize: 34px
    fontWeight: 500
    lineHeight: 40px
    letterSpacing: -0.3px
  headline-lg-mobile:
    fontFamily: "Crimson Pro"
    fontSize: 26px
    fontWeight: 500
    lineHeight: 31px
    letterSpacing: -0.2px
  headline-md:
    fontFamily: "Crimson Pro"
    fontSize: 24px
    fontWeight: 500
    lineHeight: 30px
    letterSpacing: -0.1px
  headline-sm:
    fontFamily: "Crimson Pro"
    fontSize: 20px
    fontWeight: 600
    lineHeight: 26px
    letterSpacing: 0px
  title-md:
    fontFamily: "Lato"
    fontSize: 17px
    fontWeight: 700
    lineHeight: 23px
    letterSpacing: 0px
  title-sm:
    fontFamily: "Lato"
    fontSize: 15px
    fontWeight: 700
    lineHeight: 21px
    letterSpacing: 0.1px
  body-lg:
    fontFamily: "Lato"
    fontSize: 16px
    fontWeight: 400
    lineHeight: 24px
    letterSpacing: 0px
  body-md:
    fontFamily: "Lato"
    fontSize: 15px
    fontWeight: 400
    lineHeight: 22px
    letterSpacing: 0.1px
  body-sm:
    fontFamily: "Lato"
    fontSize: 13px
    fontWeight: 400
    lineHeight: 18px
    letterSpacing: 0.15px
  label-lg:
    fontFamily: "Lato"
    fontSize: 15px
    fontWeight: 600
    lineHeight: 20px
    letterSpacing: 0.2px
  label-sm:
    fontFamily: "Lato"
    fontSize: 12px
    fontWeight: 600
    lineHeight: 16px
    letterSpacing: 0.5px
  mono-md:
    fontFamily: "Spline Sans Mono"
    fontSize: 15px
    fontWeight: 500
    lineHeight: 22px
    letterSpacing: 0px
  mono-sm:
    fontFamily: "Spline Sans Mono"
    fontSize: 13px
    fontWeight: 500
    lineHeight: 18px
    letterSpacing: 0px
```

## Layout & Spacing

Mobile-first single-column editorial flow (`390px` base viewport) built on a strict `4px` / `8px` spacing rhythm. Generous outer margins (`24px`) and intentional vertical breathing room (`32px` between editorial sections) prevent the interface from ever feeling like a cramped checklist. Avoid uniform, repetitive card grids—alternate between full-bleed editorial moments, clean hairline-separated lists, and asymmetric two-column pairings.

```yaml
spacing:
  gutter-xs: 4px
  gutter-sm: 8px
  gutter-md: 16px
  gutter-lg: 24px
  gutter-xl: 32px
  section: 40px
  page-margin: 24px
```

## Elevation & Depth

Hierarchy relies on **tonal layering** and **hairline Oat Beige dividers** rather than drop shadows. `surface` (`#F5F0E8`) sits at the base, while `surface-container-low` (`#EFE0CE`) and `surface-container-lowest` (`#FFFBFF`) gently lift focal panels. Interactive floating navigation or sheets use ultra-soft, warm-tinted ambient elevation (`rgba(41, 39, 37, 0.06)`) with zero harsh borders.

## Shapes

Soft, architectural radii balance organic warmth with modern precision: `12px` and `16px` for editorial imagery and containers, `24px` for bottom sheets and primary hero frames, and `full` (`9999px`) for pill actions and status tags.

```yaml
rounded:
  sm: 6px
  DEFAULT: 12px
  md: 16px
  lg: 20px
  xl: 24px
  full: 9999px
```

## Motion & Micro-interaction

Motion is unhurried, tactile, and restrained—like turning a heavy paper page. State transitions land crisply in `150ms`, while editorial drawers and detail views glide in over `280ms` with a smooth decelerating curve. Nothing bounces or loops decoratively.

```yaml
motion:
  state-change:
    duration: 150ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
  surface-enter:
    duration: 280ms
    delay: 0ms
    timingFunction: cubic-bezier(0.16, 1, 0.3, 1)
  surface-exit:
    duration: 180ms
    delay: 0ms
    timingFunction: cubic-bezier(0.3, 0, 1, 1)
```

## Voice & Content Strategy

- **Tone:** Warm, grounded, poetic yet practical—never corporate, gamified, or pushy.
- **Capitalisation:** Sentence case for all UI labels, buttons, and section headers; editorial titles in Crimson Pro may use natural title case where appropriate.
- **Terminology:** Use *Heirlooms* or *Pieces* instead of "SKUs/products"; *Acquired* instead of "Bought/Checked off"; *Reserved* or *Allocated* instead of "Budgeted"; *Rooms & Chapters* instead of "Folders".
- **Formatting:** Currency uses clean whole or two-decimal tabular figures (e.g., `$1,420`). Dates are written warmly (`Oct 14` or `14 weeks to home`).

## Components

Component implementations live as individual HTML sticker sheet files in
`components/`. Each file contains the canonical, styled HTML components with
`<!-- COMPONENT: name -->` comment markers. Read each file before use.

- **Button** → `@components/button.html` — `button-primary`, `button-icon`, `button-with-icon`
- **Card** → `@components/card.html` — `card-elevated`, `card-action`, `card-interactive`, `card-interactive-2`
- **Chip** → `@components/chip.html` — `chip-action`, `chip-input`, `chip-with-icon`
- **Tabs** → `@components/tabs.html` — `tabs-horizontal`, `tabs-with-icon`
- **Typography** → `@components/typography.html` — `typography-display`, `typography-body`, `typography-label`
