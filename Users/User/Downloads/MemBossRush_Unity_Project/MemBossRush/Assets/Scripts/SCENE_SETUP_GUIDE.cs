// ============================================================
// SCENE_SETUP_GUIDE.cs — НЕ скрипт, це інструкція!
// Читай як текстовий файл перед налаштуванням сцен
// ============================================================

/*
═══════════════════════════════════════════════════════════════
  MemBossRush — ГАЙД НАЛАШТУВАННЯ СЦЕН У UNITY
═══════════════════════════════════════════════════════════════

┌─────────────────────────────────────────────────────────────┐
│  СЦЕНА 1: MainMenu                                          │
└─────────────────────────────────────────────────────────────┘

Hierarchy:
  [GameSetup]              ← Порожній GO, не знищується
    - GameManager.cs       ← Перетягни скрипт
    - AudioManager.cs
    - UpgradeManager.cs
  
  [Canvas] (Screen Space - Overlay)
    - [Background]         ← Image, темний фон #1A1A1A
    - [Title]              ← TMP "MEM BOSS RUSH"
    - [BossLabel]          ← TMP поточний бос
    - [CoinsLabel]         ← TMP 💰 0
    - [PlayButton]         ← Button → MainMenuController.OnPlayButton()
    - [ResetButton]        ← Button → MainMenuController.OnResetButton()
    - [MainMenuController] ← прикріпити до Canvas або окремому GO

Inspector → GameManager:
  Bosses[0..4] = перетягни 5 BossData SO


┌─────────────────────────────────────────────────────────────┐
│  СЦЕНА 2: Battle                                            │
└─────────────────────────────────────────────────────────────┘

Hierarchy:
  [BattleSetup]
    - BossController.cs
    - ClickZone.cs         ← також як компонент UI Button
    - ScreenShake.cs       ← прикріпити до Canvas
  
  [Canvas] (Screen Space - Overlay)
    │
    ├─ [Background]             ← Image (повний екран, буде змінена BossController)
    │
    ├─ [BossImage]              ← Image по центру (500×500px приблизно)
    │     └ Raycast Target: TRUE ← для кліків
    │
    ├─ [TopBar]                 ← Горизонтальний Layout
    │   ├─ [HPBar]              ← Slider + HealthBar.cs
    │   │   ├─ Background (червоний)
    │   │   ├─ Fill Area → Fill (Image, fillImage)
    │   │   └─ HPText (TMP)
    │   └─ [TimerPanel]
    │       ├─ TimerText (TMP, шрифт Bebas Neue, 72px, #FFD700)
    │       └─ TimerFill (Image, type=Filled)
    │
    ├─ [BossNameText]           ← TMP вгорі, великий
    │
    ├─ [CoinsText]              ← TMP внизу праворуч
    │
    ├─ [ClickEffectPool]        ← ClickEffectPool.cs
    │   └─ Prefab: EffectPopup  ← TMP з анімацією підйому (Animator)
    │
    ├─ [VictoryPanel]           ← активується після перемоги
    │   ├─ "ПЕРЕМОГА!" текст
    │   ├─ CoinsEarned текст
    │   ├─ NextButton → HUD.OnNextBossButton()
    │   └─ MenuButton → HUD.OnMainMenuButton()
    │
    └─ [DefeatPanel]            ← активується при поразці
        ├─ "ПРОГРАВ!" текст
        ├─ RetryButton → HUD.OnRetryButton()
        └─ MenuButton → HUD.OnMainMenuButton()

BossController Inspector:
  Boss Image    = BossImage
  Background    = Background
  Click Zone    = BossImage (або окремий ClickZone GO)
  Screen Shake  = Canvas (зі ScreenShake.cs)

ClickZone — прикріпити до [BossImage]:
  Base Damage        = 10
  Click Effect Pool  = [ClickEffectPool]


┌─────────────────────────────────────────────────────────────┐
│  СЦЕНА 3: Shop                                              │
└─────────────────────────────────────────────────────────────┘

Hierarchy:
  [Canvas]
    ├─ [Header]
    │   ├─ CoinsText (TMP)
    │   └─ NextBossName (TMP)
    │
    ├─ [ScrollView]
    │   └─ Content              ← вертикальний Layout Group, сюди спавняться ShopItemUI
    │
    ├─ [FightButton]            ← Button → ShopUI.OnFightButton()
    └─ ShopUI.cs                ← на Canvas GO

ShopItemUI Prefab (Assets/Prefabs/ShopItemUI.prefab):
  ├─ Background (Image, #2A2A2A)
  ├─ Icon (Image, 64×64)
  ├─ NameText (TMP, Bold)
  ├─ DescText (TMP, small)
  ├─ LevelText (TMP)
  ├─ CostText (TMP, #FFD700)
  └─ BuyButton (Button)
     └─ ShopItemUI.cs


┌─────────────────────────────────────────────────────────────┐
│  BUILD SETTINGS                                             │
└─────────────────────────────────────────────────────────────┘

File → Build Settings:
  Scenes in Build:
    0: Assets/Scenes/MainMenu
    1: Assets/Scenes/Battle
    2: Assets/Scenes/Shop

Platform: PC, Mac & Linux Standalone
Architecture: x86_64


┌─────────────────────────────────────────────────────────────┐
│  КОЛЬОРОВА ПАЛІТРА (для Unity Inspector)                    │
└─────────────────────────────────────────────────────────────┘

Фон:          #1A1A1A (R:26  G:26  B:26)
HP Bar:        #FF0000 (R:255 G:0   B:0)
HP Danger:     #CC0000 (R:204 G:0   B:0)
Timer/Coins:   #FFD700 (R:255 G:215 B:0)
UI Panel:      #2A2A2A (R:42  G:42  B:42)
Text (main):   #FFFFFF (R:255 G:255 B:255)
Button hover:  #FF3333 (R:255 G:51  B:51)


┌─────────────────────────────────────────────────────────────┐
│  ШРИФТИ (Google Fonts → Window → TextMeshPro → Font Asset)  │
└─────────────────────────────────────────────────────────────┘

Заголовки/Таймер: Bebas Neue (безкоштовно, OFL)
Ігровий UI:       Press Start 2P (аркадний стиль, OFL)
Опис тексту:      Roboto або Ubuntu

*/

// Цей файл — тільки документація. Видали його перед білдом.
