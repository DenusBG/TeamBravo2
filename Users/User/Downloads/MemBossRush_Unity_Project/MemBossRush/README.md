# 🎮 MemBossRush — Unity Project

## Архітектура проекту

### Патерни:
- **ScriptableObject Data** — всі дані босів та апгрейдів у SO
- **GameManager Singleton** — центральний менеджер стану
- **Event System** — слабке зв'язування через C# events
- **Object Pooling** — для ефектів кліків
- **State Machine** — стани гри (Menu / Battle / Victory / Shop / GameOver)

### Структура папок:
```
Assets/
├── Scripts/
│   ├── Core/           # GameManager, GameStateMachine, EventBus
│   ├── Bosses/         # BossController, BossData (SO), BossPhase
│   ├── UI/             # HUD, HealthBar, TimerUI, ShopUI, ClickEffect
│   ├── Upgrades/       # UpgradeData (SO), UpgradeManager, ShopItem
│   ├── Audio/          # AudioManager
│   └── Utils/          # ScreenShake, ObjectPool, SaveSystem
├── ScriptableObjects/
│   ├── Bosses/         # 5 SO файлів для кожного боса
│   └── Upgrades/       # SO для кожного апгрейду
└── Scenes/
    ├── MainMenu
    ├── Battle
    └── Shop
```

## Як підключити гру:
1. Відкрий Unity 2022.3 LTS
2. File → Open Project → вибери папку MemBossRush
3. Відкрий сцену `Assets/Scenes/MainMenu.unity`
4. Додай свої фото в `Assets/Sprites/Bosses/Boss_X/`
5. Заповни ScriptableObjects у `Assets/ScriptableObjects/`
6. Play!

## Фото для босів:
- `Boss_X_Normal.png` — 100%-51% HP
- `Boss_X_Damaged.png` — 50%-1% HP  
- `Boss_X_Rage.png` — під час таймера

## Залежності:
- Unity 2022.3 LTS
- TextMeshPro (вбудований)
- DOTween Free (Asset Store, безкоштовно) — для анімацій HP bar
