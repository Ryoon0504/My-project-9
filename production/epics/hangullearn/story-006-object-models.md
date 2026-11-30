# Story 006: 단어별 물체 모델

> **Epic**: HangulLearn
> **Status**: Ready
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: L
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: [set by /dev-story when implementation begins]

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 6`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.3.22f1 | **Risk**: HIGH
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md`, scoped to this story:*

- [ ] 단어를 합체하면 임시 큐브 대신 그 단어의 물체 모델이 나온다.
- [ ] 단어표의 25개 단어 모두에 모델이 있다.
- [ ] 모델이 없는 단어는 오류 없이 임시 큐브로 나온다.
- [ ] 물체 모델도 한 손과 두 손으로 잡을 수 있다.
- [ ] 합체 직후 두 손이 물체를 계속 쥐고 있다(Story 004의 동작 유지).

---

## Implementation Notes

- 현재 `TryMerge`가 `GameObject.CreatePrimitive(PrimitiveType.Cube)`로 임시 물체를 만든다. 이 자리를 단어별 모델로 바꾼다.
- 모델 에셋은 아직 없다. 그림 방향(Art direction)이 기획서에서 `INTENT UNKNOWN`이라, 모델을 만들거나 구하기 전에 방향을 정해야 한다.

---

## Out of Scope

- Story 008: 물체를 다시 타일로 분리

---

## Files

- `Assets/HangulLearn/Scripts/TileGrabInteractable.cs`
- `Assets/HangulLearn/Data/WordTable.cs`
- `Assets/HangulLearn/Art/` (단어별 모델)

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**: a retained screenshot in `production/qa/evidence/` + sign-off in `production/qa/evidence/object-models-evidence.md`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/hangullearn/story-004-squish-merge.md`
- Unlocks: None
