# Story 003: 끝 타일 당겨 분리

> **Epic**: HangulLearn
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: [set by /dev-story when implementation begins]

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 3`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.3.22f1 | **Risk**: HIGH
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md`, scoped to this story:*

- [ ] 묶음을 한 손으로 잡고 다른 손으로 끝 타일을 잡아 6cm 이상 당기면 그 타일만 떨어진다.
- [ ] 떨어진 타일은 당긴 손에, 나머지 묶음은 원래 손에 남는다.
- [ ] 6cm 미만으로 당기면 분리되지 않는다.
- [ ] 당기는 손이 타일 밖으로 벗어나도, 잡은 순간 끝 타일 위였다면 분리된다.
- [ ] 묶음의 가운데 타일을 잡고 당기면 분리되지 않는다.
- [ ] 양끝 핸들을 잡고 있는 동안에는 분리되지 않는다.
- [ ] 실제 헤드셋에서 분리를 확인하고 6cm 값이 적절한지 판단한다.

---

## Implementation Notes

- 이미 구현됨(`TrySplitByPull`, `PullSplitDistance = 0.06f`). 남은 일은 헤드셋 확인과 값 조정이다.

---

## Out of Scope

- Story 008: 합체한 물체를 다시 타일로 분리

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

- Depends on: `production/epics/hangullearn/story-002-two-hand-attach.md`
- Unlocks: None
