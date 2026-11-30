# Adoption Plan

> **Generated**: 2025-11-07
> **Project phase**: Concept (configured) / Production (observed: 13 project C# files in `Assets/HangulLearn`)
> **Engine**: Not configured (project is Unity)
> **Template version**: v1.0+
> **Rigor**: minimal

Work through these steps in order. Check off each item as you complete it.
Re-run `/adopt` anytime to check remaining gaps.

---

## Step 1: Fix Blocking Gaps

None found. v1.0 config migration not needed (`migrate-v1-config.sh --dry-run`: legacy files mirror `project.yaml`).

---

## Step 2: Fix High-Priority Gaps

### 2a. Engine not configured
`project.yaml` has no `engine` block and `.claude/docs/technical-preferences.md` shows `[TO BE CONFIGURED]` for Engine, Language, Rendering and Physics, so engine-aware skills have nothing to read.
**Fix**: `/setup-engine` (Unity, C#, URP, XR Interaction Toolkit)
**Time**: 30 min
- [ ] Engine, language, rendering and physics recorded

### 2b. No game brief
`design/game-brief.md` is absent, so `/create-stories` has no MVP list or build order to read. Tile grab, two-hand attach, pull-split, handle squish-to-object and the word table already exist in code; game goal and scoring are intentionally undecided.
**Fix**: `/reverse-document design Assets/HangulLearn`
**Time**: 1 session
- [ ] `design/game-brief.md` written from the built game

---

## Step 3: Bootstrap Infrastructure

Not on the minimal path — the brief's build order is the plan. Next: `/create-stories` (or `/dev-story` once stories exist).

---

## Step 4: Medium-Priority Gaps

### 4a. Naming conventions not configured
No `naming.*` in `project.yaml` or technical preferences.
**Fix**: set during `/setup-engine`
**Time**: 5 min
- [ ] Naming conventions recorded

### 4b. Performance budgets not configured
No `performance.*` (e.g. VR frame-rate target) in `project.yaml` or technical preferences.
**Fix**: set during `/setup-engine`
**Time**: 5 min
- [ ] Performance budgets recorded

---

## Step 5: Optional Improvements

### 5a. Forbidden patterns / allowed libraries empty
Starts empty by design in `.claude/docs/technical-preferences.md`; fill in as rules emerge.
- [ ] Reviewed (optional)

---

## What to Expect from Existing Stories

No stories exist yet. Stories created by `/create-stories` will follow the template format.

---

## Re-run

Run `/adopt` again after completing Step 2 to verify all high gaps are resolved.
