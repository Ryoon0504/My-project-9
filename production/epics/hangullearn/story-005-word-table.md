# Story 005: 단어표와 타일 재사용

> **Epic**: HangulLearn
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Config/Data
> **Estimate**: S
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: [set by /dev-story when implementation begins]

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 5`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.3.22f1 | **Risk**: HIGH
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md`, scoped to this story:*

- [ ] 단어표에 25개 단어가 있고, 각 단어에 뜻과 자모 순서가 있다.
- [ ] 단어표의 자모 순서는 단어를 자모로 푼 결과와 일치한다.
- [ ] 묶음의 자모 순서가 단어표의 어느 단어와든 같으면 그 단어로 인식된다.
- [ ] 타일은 처음 놓인 단어에 묶이지 않고, 다른 단어의 자모로도 쓸 수 있다.
- [ ] 단어를 추가·수정할 때 단어표 한 곳만 고치면 된다.

---

## Implementation Notes

- 이미 구현됨(`WordTable`, `JamoSequence`, `WordFor`). 테스트로 확인되어 있다.

---

## Out of Scope

- Story 007: 여러 단어를 조합할 수 있는 타일 공급

---

## Files

- `Assets/HangulLearn/Data/WordTable.cs`
- `Assets/HangulLearn/Scripts/JamoSequence.cs`
- `Assets/HangulLearn/Tests/Editor/WordTableTests.cs`

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

---

## Test Evidence

**Story Type**: Config/Data
**Required evidence**: smoke check pass (`production/qa/smoke-*.md`)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: None
- Unlocks: `production/epics/hangullearn/story-007-multi-word-supply.md`
