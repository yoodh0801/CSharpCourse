# 변경 기록
 
## 0.3.0
- 바뀜: Update의 deltaTime = 지난 프레임에 실제로 걸린 시간 (고정 0.05 아님)
- 추가: GameBase.MaxDeltaTime(0.1초)과 ClampDeltaTime — 긴 멈춤 뒤 순간이동 방지
- 추가: FrameStats — 최근 30프레임의 평균·최댓값 (링 버퍼)
- 추가: GameBase.ShowStats — 오른쪽 위에 FPS와 작업 시간(W)
- 테스트: FrameStatsTests 6개 (모두 11개)
- 데모: ShowStats 켜기, H로 무거운 프레임 실험

## 0.2.1
- 고침: 새 Screen이 '\0'로 채워져 있던 문제 (생성자에서 Clear)
- 추가: Screen.GetChar — 테스트에서 화면 읽기
- 추가: EngineInfo.Version
- 프로젝트: EngineTests(xUnit), InternalsVisibleTo
 
## 0.2.0  (3인 협동 실습)
- 추가: Screen.DrawText (#6)