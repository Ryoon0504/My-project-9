# Story 004: 핸들 눌러 합체와 핸들 표시

> **Epic**: HangulLearn
> **Status**: Ready
> **Layer**: Core
> **Type**: Visual/Feel
> **Estimate**: S
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: [set by /dev-story when implementation begins]

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 4`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.3.22f1 | **Risk**: HIGH
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md`, scoped to this story:*

- [ ] 묶음 양끝에 핸들이 보이고, 손이 가까이 가면 1.3배로 커진다.
- [ ] 한쪽 핸들만 잡으면 노란색, 양쪽을 모두 잡으면 초록색이 된다.
- [ ] 단어표에 있는 단어인 묶음을 양끝 핸들로 잡고 두 손 거리를 처음의 60% 이하로 좁히면 물체로 바뀐다.
- [ ] 누르는 동안 묶음은 두 손 사이에 정렬되고 가로로 줄어든다(60%보다 작아지지 않는다).
- [ ] 단어표에 없는 묶음은 눌러도 바뀌지 않는다.
- [ ] 합체 직후 두 손이 물체를 계속 쥐고 있고, 한 손을 놓아도 다른 손이 계속 잡는다.
- [ ] 합체하면 "'단어' 완성! 물체로 합쳐졌습니다." 문구가 나온다.
- [ ] 실제 헤드셋에서 합체와 핸들 표시를 확인하고 60% 값이 적절한지 판단한다.

---

## Implementation Notes

- 이미 구현됨(`TryMerge`, `HoldSqueezePose`, `SqueezeRatio = 0.6f`, `GrabHandles`). 남은 일은 헤드셋 확인과 값 조정이다.
- 결과 물체는 현재 임시 큐브다. 실제 모델은 Story 006에서 다룬다.

---

## Out of Scope

- Story 006: 단어별 물체 모델
- Story 008: 물체를 다시 타일로 분리

---

## Files

- `Assets/HangulLearn/Scripts/TileGrabInteractable.cs`
- `Assets/HangulLearn/Scripts/GrabHandles.cs`
- `Assets/HangulLearn/Tests/Editor/TileGrabInteractableTests.cs`

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**: a retained screenshot in `production/qa/evidence/` + sign-off in `production/qa/evidence/squish-merge-evidence.md`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/hangullearn/story-002-two-hand-attach.md`
- Unlocks: `production/epics/hangullearn/story-006-object-models.md`, `production/epics/hangullearn/story-008-object-to-tiles.md`
