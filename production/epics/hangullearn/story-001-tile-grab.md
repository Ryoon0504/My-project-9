# Story 001: 타일 잡기

> **Epic**: HangulLearn
> **Status**: Ready
> **Layer**: Core
> **Type**: Visual/Feel
> **Estimate**: S
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: [set by /dev-story when implementation begins]

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 1`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.3.22f1 | **Risk**: HIGH
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md`, scoped to this story:*

- [ ] 책상 위 자모 타일(10cm)을 한 손으로 잡을 수 있다.
- [ ] 잡는 순간 글자 면이 사용자 쪽을 향한다.
- [ ] 잡은 타일은 손의 위치와 회전을 따라간다.
- [ ] 왼손과 오른손 모두 같은 방식으로 잡힌다.
- [ ] 실제 헤드셋에서 위 네 가지를 확인한다.

---

## Implementation Notes

- 이미 구현됨(`TileGrabInteractable`). 남은 일은 실제 헤드셋 확인이다.
- 이전에 "왼손으로 안 잡힌다"는 보고가 있었고 원인은 확인되지 않았다. 헤드셋에서 재현되면 이 스토리에서 다룬다.

---

## Out of Scope

- Story 002: 타일끼리 결합

---

## Files

- `Assets/HangulLearn/Scripts/TileGrabInteractable.cs`
- `Assets/HangulLearn/Tests/Editor/TileGrabInteractableTests.cs`

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**: a retained screenshot in `production/qa/evidence/` + sign-off in `production/qa/evidence/tile-grab-evidence.md`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: None
- Unlocks: `production/epics/hangullearn/story-002-two-hand-attach.md`
