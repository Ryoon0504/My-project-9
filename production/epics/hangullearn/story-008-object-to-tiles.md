# Story 008: 물체를 다시 타일로 분리

> **Epic**: HangulLearn
> **Status**: Ready
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: [set by /dev-story when implementation begins]

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 8`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.3.22f1 | **Risk**: HIGH
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md`, scoped to this story:*

- [ ] 합체로 만든 물체를 양손으로 잡고 바깥쪽으로 벌리면 타일로 되돌아간다(작성자 결정: 합체의 반대 동작).
- [ ] 되돌아간 타일은 합체 전과 같은 붙은 묶음 하나로 나온다(작성자 결정). 자모와 순서가 합체 전과 같다.
- [ ] 되돌린 직후 두 손이 그 묶음을 계속 쥐고 있다.
- [ ] 한 손으로만 잡거나, 양손으로 잡고 벌리지 않으면 되돌아가지 않는다.
- [ ] 되돌린 묶음은 끝 타일을 당겨 떼거나(Story 003) 다시 눌러 합체할 수 있다(Story 004).
- [ ] 되돌린 직후 곧바로 다시 합체되거나 끝 타일이 떨어지지 않는다.

**정해야 할 것**: 얼마나 벌려야 되돌아가는지의 거리 값. 기획서에 없으므로 구현할 때 값을 제안해 작성자 확인을 받고, 헤드셋에서 조정한다.

---

## Implementation Notes

- 현재 `TryMerge`는 묶음을 `Destroy`하고 큐브를 만든다. 큐브는 어떤 자모로 만들어졌는지 기억하지 않으므로, 물체가 원래 자모를 알고 있어야 한다.
- 타일 생성은 `TileGrabInteractable.Create`를 다시 쓴다(끝 타일 분리에서 이미 사용).

---

## Out of Scope

- Story 003: 묶음에서 끝 타일을 떼는 분리(구현됨)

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
**Required evidence**: `Assets/HangulLearn/Tests/Editor/TileGrabInteractableTests.cs`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/hangullearn/story-004-squish-merge.md`
- Unlocks: None
