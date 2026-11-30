# Epic: HangulLearn

> **Source**: `design/game-brief.md` (minimal tier — no GDD, ADR or control manifest)
> **Created**: 2025-11-07

## Goal

VR에서 한글 자모 타일을 두 손으로 붙여 단어를 만들고, 양끝을 눌러 그 단어의 물체로 바꾸는 퍼즐 게임.

## Scope

기획서의 MVP 목록 8개. 게임 목표(백과사전 채우기 / 물체 배치)는 미정이라 이 에픽에 포함하지 않는다.

## Order

기획서의 Build order: 구현된 상호작용의 헤드셋 확인(001~005) → 물체 모델(006) → 타일 공급(007) → 물체를 타일로 분리(008).

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | 타일 잡기 | Visual/Feel | Ready | N/A |
| 002 | 양손 타일 결합 | Logic | Ready | N/A |
| 003 | 끝 타일 당겨 분리 | Logic | Ready | N/A |
| 004 | 핸들 눌러 합체와 핸들 표시 | Visual/Feel | Ready | N/A |
| 005 | 단어표와 타일 재사용 | Config/Data | Ready | N/A |
| 006 | 단어별 물체 모델 | Visual/Feel | Ready | N/A |
| 007 | 여러 단어를 조합할 수 있는 타일 공급 | Logic | Blocked | N/A |
| 008 | 물체를 다시 타일로 분리 | Logic | Ready | N/A |
