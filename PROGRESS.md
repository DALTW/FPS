# 프로젝트 진행 현황

## 목적

현재 Unity 콘텐츠의 진행 중인 작업과 구현 스크립트를 정리하여 프로젝트 진행 상황을 파악한다. 완료한 작업의 이력은 `work-logs/` 디렉터리가 담당한다.

## 현재 진행 중인 작업

<!--
작업마다 아래 형식을 반복한다.
상태: 진행 중 / 사용자 결정 대기 / 사용자 작업 대기 / 사용자 확인 대기 / 중단
진행 중인 작업이 없으면 '- 없음.'으로 작성한다.

- 작업: 플레이어 키보드 조작 구현
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/YYYY-MM-DD-NN-작업명.md)
-->

- 작업: Enemy AI 모델 텍스처
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/2026-12-22-11-Enemy-AI-모델-텍스처.md)

## 작업 이력

<!--
작업 이력은 이 문서에 나열하지 않는다. 같은  목록이 두 곳에 있으면 어긋나기 때문이다.
-->
- 완료된 작업의 이력은 `work-logs/`에서 `TEMPLATE.md`와 위 「현재 진행 중인 작업」에 연결된 문서를 제외한 작업 문서로 확인한다.
- 각 작업의 완료 여부와 완료일은 문서 상단의 `상태`에서 확인하고, 진행 및 사용자 확인 결과는 `진행 현황`과 `사용자 작업`에서 확인한다.


## 구현 스크립트

<!--
직접 구현한 C# 파일을 아래 형식으로 기록한다.
파일 경로는 프로젝트 루트 기준의 링크로 작성하고, 역할은 핵심 책임을 한 문장으로 요약한다.
아래 파일은 형식 예시이며, 실제 목록에는 존재하는 파일만 등록한다.

| 파일 | 역할 |
|---|---|
| [Assets/Editor/WhiteCubeGalleryBuilder.cs](Assets/Editor/WhiteCubeGalleryBuilder.cs) | 화이트 큐브 전시공간의 씬, 머티리얼, 조명과 프리뷰를 생성한다. |
| [Assets/Scripts/CarController.cs](Assets/Scripts/CarController.cs) | 플레이어의 가속·제동·조향을 처리한다. |
-->

| 파일 | 역할 |
|---|---|
| [Assets/Scripts/CamRotate.cs](Assets/Scripts/CamRotate.cs) | 마우스 시점과 확대 감도를 제어하고 카메라 시야각을 전환한다. |
| [Assets/Scripts/PlayerMove.cs](Assets/Scripts/PlayerMove.cs) | 카메라 기준 수평 이동과 플레이어의 중력·점프를 처리한다. |
| [Assets/Scripts/Bullet.cs](Assets/Scripts/Bullet.cs) | 물리 총알의 초기 속도, 충돌 시 적 피해, 폭발 효과와 제거를 처리한다. |
| [Assets/Scripts/PlayerFire.cs](Assets/Scripts/PlayerFire.cs) | Raycast와 물리 총알 발사, Ray 명중 판정과 효과를 처리한다. |
| [Assets/Scripts/Enemy.cs](Assets/Scripts/Enemy.cs) | 적의 상태, 피격, 이동과 상태별 애니메이션을 처리한다. |
| [Assets/Scripts/PlayerHealth.cs](Assets/Scripts/PlayerHealth.cs) | 플레이어 체력과 HUD를 갱신하고 체력이 0이 되면 조작을 중지한다. |
| [Assets/Scripts/EnemyManager.cs](Assets/Scripts/EnemyManager.cs) | 지정한 시간 범위 안에서 무작위 간격으로 적을 생성한다. |
| [Assets/Scripts/GameManager.cs](Assets/Scripts/GameManager.cs) | 게임 상태, 처치 수와 HUD를 관리하고 목표 달성이나 사망 시 게임을 종료한다. |
| [Assets/Scripts/NPCDialogue.cs](Assets/Scripts/NPCDialogue.cs) | 대화 거리와 시선을 확인하고 NPC 대사, 입력과 조작 복구를 처리한다. |
| [Assets/Scripts/MissionResult.cs](Assets/Scripts/MissionResult.cs) | 임무 결과와 교관 대사를 표시하고 현재 씬을 다시 불러온다. |
| [Assets/Scripts/GunRecoil.cs](Assets/Scripts/GunRecoil.cs) | 왼쪽 클릭 발사 시 총 더미와 카메라의 반동 위치를 제어한다. |

