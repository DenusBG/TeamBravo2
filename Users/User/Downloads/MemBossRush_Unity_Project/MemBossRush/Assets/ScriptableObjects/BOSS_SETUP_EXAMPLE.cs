// ============================================================
// BossDatabase_Example.cs — Приклад даних для 5 босів
// Місце: Assets/ScriptableObjects/Bosses/
// Як створити: Assets → ПКМ → Create → MemBossRush → BossData
// ============================================================

/*
╔══════════════════════════════════════════════════════════════╗
║  5 БОСІВ — ПРИКЛАД ЗАПОВНЕННЯ ScriptableObject              ║
╚══════════════════════════════════════════════════════════════╝

── БОС 1: Boss_Mykola.asset ────────────────────────────────
   bossName      = "Микола"
   bossIndex     = 0
   maxHealth     = 500
   rageTimerSec  = 45
   coinsOnKill   = 80
   introQuote    = "ТИ ВЗАГАЛІ ЗНАЄШ З КИМ РОЗМОВЛЯЄШ?!"
   deathQuote    = "Ладно ладно, ти виграв..."

── БОС 2: Boss_Denys.asset ─────────────────────────────────
   bossName      = "Денис"
   bossIndex     = 1
   maxHealth     = 900
   rageTimerSec  = 40
   coinsOnKill   = 140
   introQuote    = "Хахаха ти думаєш мене можна зупинити?"
   deathQuote    = "ЧОМУ???"

── БОС 3: Boss_Oleksiy.asset ───────────────────────────────
   bossName      = "Олексій"
   bossIndex     = 2
   maxHealth     = 1400
   rageTimerSec  = 35
   coinsOnKill   = 200
   introQuote    = "Приготуйся до болю"
   deathQuote    = "Неможливо... я ж тренувався..."

── БОС 4: Boss_Ivan.asset ──────────────────────────────────
   bossName      = "Іван"
   bossIndex     = 3
   maxHealth     = 2100
   rageTimerSec  = 30
   coinsOnKill   = 280
   introQuote    = "ЦЕ КІНЕЦЬ ДЛЯ ТЕБЕ"
   deathQuote    = "Ну ти ж читерив напевно..."

── БОС 5: Boss_Dmytro_FINAL.asset ─────────────────────────
   bossName      = "ДМИТРО ФІНАЛЬНИЙ БОС"
   bossIndex     = 4
   maxHealth     = 3500
   rageTimerSec  = 25
   coinsOnKill   = 500
   introQuote    = "НУ ЩО, ГОТОВИЙ ДО СПРАВЖНЬОГО БОЮ??!"
   deathQuote    = "...добре зіграв. Я визнаю."


╔══════════════════════════════════════════════════════════════╗
║  5 АПГРЕЙДІВ — Assets/ScriptableObjects/Upgrades/           ║
╚══════════════════════════════════════════════════════════════╝

── Upgrade_ClickDamage.asset ───────────────────────────────
   upgradeName   = "Сильніший удар"
   description   = "+20 шкоди за клік"
   upgradeType   = ClickDamage
   maxLevel      = 5
   costs[]       = { 50, 100, 200, 350, 500 }
   values[]      = { 20, 40,  70,  100, 150 }  ← total bonus damage

── Upgrade_DamageMultiplier.asset ──────────────────────────
   upgradeName   = "Лють"
   description   = "+25% до всього шкоди"
   upgradeType   = DamageMultiplier
   maxLevel      = 4
   costs[]       = { 150, 300, 500, 800 }
   values[]      = { 0.25, 0.5, 0.75, 1.0 }   ← множник (1.0 = +100%)

── Upgrade_TimerBonus.asset ────────────────────────────────
   upgradeName   = "Більше часу"
   description   = "+10 секунд на таймер"
   upgradeType   = TimerBonus
   maxLevel      = 3
   costs[]       = { 120, 250, 450 }
   values[]      = { 10, 20, 30 }              ← секунди

── Upgrade_CoinMultiplier.asset ────────────────────────────
   upgradeName   = "Жадібність"
   description   = "+50% монет за перемогу"
   upgradeType   = CoinMultiplier
   maxLevel      = 3
   costs[]       = { 100, 220, 400 }
   values[]      = { 0.5, 1.0, 1.5 }

── Upgrade_AutoClicker.asset ───────────────────────────────
   (ОПЦІОНАЛЬНО — потребує AutoClickerSystem.cs)
   upgradeName   = "Авто-удар"
   description   = "1 удар в секунду автоматично"
   upgradeType   = ClickDamage   (можна розширити enum)
   maxLevel      = 1
   costs[]       = { 300 }
   values[]      = { 1 }

*/
