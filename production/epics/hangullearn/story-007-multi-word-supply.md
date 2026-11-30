# Story 007: 여러 단어를 조합할 수 있는 타일 공급

> **Epic**: HangulLearn
> **Status**: Blocked — BLOCKED: 타일 공급 방식이 정해지지 않았다(기획서에 "방식 미정")
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: [set by /dev-story when implementation begins]

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 7`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.3.22f1 | **Risk**: HIGH
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md`, scoped to this story:*

- [ ] 한 판에서 단어표의 단어를 둘 이상 만들 수 있을 만큼 타일이 주어진다.
- [ ] 그 밖의 기준은 공급 방식이 정해진 뒤에 적는다. 기획서에 방식이 없어 여기서 지어내지 않는다.

**정해야 할 것**: 타일을 어떻게 줄지(예: 자모 전체를 늘어놓기, 여러 단어 분량을 섞어 주기, 쓴 타일을 다시 채우기), 한 번에 몇 개를 놓을지.

---

## Implementation Notes

- 현재 `TileWordLesson.Start`가 단어표에서 한 단어를 무작위로 골라 그 자모만 책상에 놓는다(임시 설정, 작성자 확인).
- `TileSupply.PiecesFor`가 공급을 맡는 자리다. 방식이 정해지면 이 클래스와 `TileWordLesson`의 배치를 고친다.

---

## Out of Scope

- 게임 목표(백과사전 채우기 / 물체 배치): 미정이며 이 에픽에 없다.

---

## Files

- `Assets/HangulLearn/Scripts/TileSupply.cs`
- `Assets/HangulLearn/Scripts/TileWordLesson.cs`
- `Assets/HangulLearn/Tests/Editor/TileSupplyTests.cs`

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `Assets/HangulLearn/Tests/Editor/TileSupplyTests.cs`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/hangullearn/story-005-word-table.md`
- Unlocks: None
