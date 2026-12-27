namespace BongoCatMod
{
    public static class Localization
    {
        public static void Initialize() { }
        public static void Shutdown() { }
        public static void RefreshGameLocale() { }

        private static string T(string en, string ua, string ru)
        {
            switch (ModConfig.Language.Value)
            {
                case LanguageMode.Ukrainian: return ua;
                case LanguageMode.Russian: return ru;
                default: return en;
            }
        }

        public static string On => T("ON", "УВІМК", "ВКЛ");
        public static string Off => T("OFF", "ВИМК", "ВЫКЛ");
        public static string FixedBadge => T("Fixed", "Фікс.", "Фикс.");
        public static string StatusError => T("ERR", "ПОМ.", "ОШИБ.");
        public static string UpdateBtn => T("UPDATE", "ОНОВИТИ", "ОБНОВИТЬ");

        // Anti-Spy (top card)
        public static string AntiSpyTitle => T("ANTI-SPY", "АНТИСТЕЖЕННЯ", "АНТИСЛЕЖКА");

        // AutoClick
        public static string AutoClickTitle => T("AUTOCLICK", "АВТОКЛІК", "АВТОКЛИК");
        public static string HumanizeMode => T("Human typing simulation", "Симуляція живого вводу", "Симуляция живого ввода");
        public static string BoostMode => T("Boost mode", "Посилений режим", "Усиленный режим");
        public static string SpeedCpmLabel => T("Speed (clicks/min)", "Швидкість (кл/хв)", "Скорость (кл/мин)");
        public static string CurrentRatePrefix => T("Now:", "Зараз:", "Сейчас:");
        public static string CpmUnit => T("cpm", "кл/хв", "кл/мин");

        // AutoChest
        public static string AutoChestTitle => T("AUTOCHEST", "АВТОСКРИНЯ", "АВТОСУНДУК");
        public static string CosmeticChest => T("Cosmetic", "Косметика", "Косметика");
        public static string EmoteChest => T("Emote", "Емодзі", "Эмодзи");

        // AutoEmoji
        public static string AutoEmojiTitle => T("AUTOEMOJI", "АВТОЕМОДЗІ", "АВТОЭМОДЗИ");
        public static string EmojiIntervalLabel => T("Interval (sec)", "Інтервал (сек)", "Интервал (сек)");

        // AutoCraft
        public static string AutoCraftTitle => T("AUTOCRAFT", "АВТОКРАФТ", "АВТОКРАФТ");
        public static string CraftBackground => T("Background craft", "Фоновий крафт", "Фоновый крафт");
        public static string CraftDelayLabel => T("Delay (sec)", "Затримка (сек)", "Задержка (сек)");
        public static string CraftQualitiesLabel => T("Qualities to craft:", "Якості для крафту:", "Крафтить качества:");

        public static string QualityName(int quality)
        {
            switch (quality)
            {
                case 0: return T("Common", "Звич.", "Обыч.");
                case 1: return T("Uncom.", "Незв.", "Необ.");
                case 2: return T("Rare", "Рідк.", "Редк.");
                case 3: return T("Epic", "Епік", "Эпик");
                default: return quality.ToString();
            }
        }

        // Footer
        public static string StatsClicks => T("Clicks", "Кліки", "Клики");
        public static string StatsChests => T("Chests", "Скрині", "Сундуки");
        public static string StatsEmotes => T("Emotes", "Емодзі", "Эмодзи");
        public static string StatsCrafts => T("Crafts", "Крафти", "Крафты");
        public static string ToggleHint(string key) => T($"{key} — menu", $"{key} — меню", $"{key} — меню");
        public static string ResetBtn => T("Reset", "Скинути", "Сброс");
        public static string ResetConfirmBtn => T("Confirm?", "Точно?", "Точно?");
    }
}
