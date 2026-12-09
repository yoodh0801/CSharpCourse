// ============================================================================
// DATA LAYER: 게임 밸런스, 무기, 스테이지 장애물(폴리곤), 상점 항목 데이터 분리
// ============================================================================
const GAME_DATA = {
  config: {
    width: 1024,
    height: 640,
    playerRadius: 16,
    playerBaseSpeed: 230,
    playerMaxHp: 100
  },

  weapons: {
    pistol: {
      id: "pistol",
      name: "PULSE PISTOL",
      damage: 25,
      fireRate: 0.24,
      bulletSpeed: 720,
      spread: 0.03,
      pellets: 1,
      color: "#38bdf8",
      recoil: 4
    },
    smg: {
      id: "smg",
      name: "VECTOR SMG",
      damage: 16,
      fireRate: 0.09,
      bulletSpeed: 780,
      spread: 0.11,
      pellets: 1,
      color: "#a855f7",
      recoil: 3
    },
    shotgun: {
      id: "shotgun",
      name: "BREACHER SHOTGUN",
      damage: 18,
      fireRate: 0.65,
      bulletSpeed: 640,
      spread: 0.24,
      pellets: 6,
      color: "#f97316",
      recoil: 11
    }
  },

  shopItems: [
    {
      id: "heal",
      name: "긴급 나노 수리",
      desc: "체력을 즉시 50 회복합니다.",
      cost: 40,
      type: "consumable"
    },
    {
      id: "maxHp",
      name: "장갑판 강화 (+25 MAX HP)",
      desc: "최대 체력을 영구적으로 25 늘리고 회복합니다.",
      cost: 70,
      type: "upgrade"
    },
    {
      id: "damage",
      name: "고에너지 탄두 (+20% DMG)",
      desc: "모든 무기의 공격력이 20% 증가합니다.",
      cost: 90,
      type: "upgrade"
    },
    {
      id: "smg",
      name: "무기 해금: VECTOR SMG",
      desc: "빠른 연사 속도를 가진 기관단총으로 교체합니다.",
      cost: 110,
      type: "weapon",
      weaponId: "smg"
    },
    {
      id: "shotgun",
      name: "무기 해금: BREACHER SHOTGUN",
      desc: "근접 6발 산탄을 발사하는 샷건으로 교체합니다.",
      cost: 140,
      type: "weapon",
      weaponId: "shotgun"
    }
  ],

  // 볼록 다각형(Convex Polygon) 장애물 정의 - SAT 충돌 판정에 직접 사용
  stages: [
    {
      stageNum: 1,
      enemyCount: 6,
      enemyHp: 50,
      enemySpeed: 105,
      rewardPerKill: 20,
      obstacles: [
        // 중앙 육각형 엄폐물
        [
          { x: 470, y: 270 }, { x: 554, y: 270 }, { x: 584, y: 320 },
          { x: 554, y: 370 }, { x: 470, y: 370 }, { x: 440, y: 320 }
        ],
        // 좌상단 회전 사각형
        [
          { x: 210, y: 140 }, { x: 290, y: 115 }, { x: 315, y: 195 }, { x: 235, y: 220 }
        ],
        // 우하단 회전 사각형
        [
          { x: 710, y: 420 }, { x: 790, y: 445 }, { x: 765, y: 525 }, { x: 685, y: 500 }
        ]
      ]
    },
    {
      stageNum: 2,
      enemyCount: 10,
      enemyHp: 70,
      enemySpeed: 125,
      rewardPerKill: 25,
      obstacles: [
        // 상단 삼각형
        [
          { x: 512, y: 110 }, { x: 582, y: 210 }, { x: 442, y: 210 }
        ],
        // 하단 역삼각형
        [
          { x: 442, y: 430 }, { x: 582, y: 430 }, { x: 512, y: 530 }
        ],
        // 좌측 기둥
        [
          { x: 220, y: 250 }, { x: 280, y: 250 }, { x: 280, y: 390 }, { x: 220, y: 390 }
        ],
        // 우측 기둥
        [
          { x: 744, y: 250 }, { x: 804, y: 250 }, { x: 804, y: 390 }, { x: 744, y: 390 }
        ]
      ]
    },
    {
      stageNum: 3,
      enemyCount: 14,
      enemyHp: 90,
      enemySpeed: 140,
      rewardPerKill: 30,
      obstacles: [
        // 다이아몬드 코어
        [
          { x: 512, y: 240 }, { x: 592, y: 320 }, { x: 512, y: 400 }, { x: 432, y: 320 }
        ],
        [
          { x: 180, y: 130 }, { x: 270, y: 130 }, { x: 240, y: 210 }, { x: 160, y: 190 }
        ],
        [
          { x: 754, y: 130 }, { x: 844, y: 130 }, { x: 864, y: 190 }, { x: 784, y: 210 }
        ],
        [
          { x: 160, y: 450 }, { x: 240, y: 430 }, { x: 270, y: 510 }, { x: 180, y: 510 }
        ],
        [
          { x: 784, y: 430 }, { x: 864, y: 450 }, { x: 844, y: 510 }, { x: 754, y: 510 }
        ]
      ]
    }
  ]
};
