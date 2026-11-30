# Story 002: 양손 타일 결합

> **Epic**: HangulLearn
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: [set by /dev-story when implementation begins]

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 2`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.3.22f1 | **Risk**: HIGH
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md`, scoped to this story:*

- [ ] 양손에 하나씩 든 타일(또는 묶음)의 옆면 간격이 1.5cm 이내가 되면 하나의 묶음으로 붙는다.
- [ ] 책상 위에 놓인(잡지 않은) 타일과는 붙지 않는다.
- [ ] 붙은 묶음은 한 덩어리로 잡히고 움직인다.
- [ ] 묶음의 글자는 사용자에게 보이는 순서(왼쪽부터)로 읽힌다.
- [ ] 주변의 다른 타일이 함께 끌려와 붙지 않는다.
- [ ] 실제 헤드셋에서 결합을 확인하고 1.5cm 값이 적절한지 판단한다.

---

## Implementation Notes

- 이미 구현됨(`TryAttachNearest`, `SideSnapDistance = 0.015f`). 남은 일은 헤드셋 확인과 값 조정이다.

---

## Out of Scope

- Story 003: 분리
- Story 004: 합체

---

## Files

- `Assets/HangulLearn/Scripts/TileGrabInteractable.cs`
- `Assets/HangulLearn/Tests/Editor/TileGrabInteractableTests.cs`

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `Assets/HangulLearn/Tests/Editor/TileGrabInteractableTests.cs` (exists)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/hangullearn/story-001-tile-grab.md`
- Unlocks: `production/epics/hangullearn/story-003-pull-split.md`, `production/epics/hangullearn/story-004-squish-merge.md`
