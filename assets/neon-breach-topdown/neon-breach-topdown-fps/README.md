# NEON BREACH — Top-Down Tactical Shooter (SAT + Game Juice + Tween UI)

## 실행 방법
1. 압축을 해제한 뒤 `index.html` 파일을 웹 브라우저(Chrome, Edge, Safari 등)로 직접 엽니다.
2. 별도의 서버나 외부 라이브러리 설치 없이 즉시 실행됩니다.

## 프로젝트 구조 (데이터와 기능 분리)
- `index.html`: 타이틀, HUD, 상점, 결과 장면 마크업
- `css/style.css`: 다크 전술 테마 UI 및 레이아웃 스타일
- `js/data.js`: 무기 스펙, 상점 아이템, 볼록 다각형(Convex Polygon) 스테이지 장애물 데이터
- `js/sat.js`: 분리축 이론(Separating Axis Theorem) 기반 원-다각형 / 원-원 충돌 판정 및 MTV(최소 이동 벡터) 해소 엔진
- `js/tween.js`: 이징(outBack, outElastic) 기반 UI 패널 등장 및 HUD 펄스 애니메이션 엔진
- `js/audio.js`: Web Audio API 기반 절차적 효과음(사격, 피격, 처치, 구매) 합성기
- `js/main.js`: 장면 전환(`타이틀 -> 게임 -> 상점 -> 결과 -> 게임`), 게임 주스(히트스톱, 카메라 쉐이크, 탄피 배출, 파티클, 플로팅 텍스트) 및 메인 루프
