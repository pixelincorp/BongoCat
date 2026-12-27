using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace BongoCatMod
{
    public enum LanguageMode
    {
        English,
        Ukrainian,
        Russian
    }

    public sealed class ConfigValue<T>
    {
        public string Section { get; }
        public string Key { get; }
        public string Description { get; }
        public T Value { get; set; }

        public ConfigValue(string section, string key, T defaultValue, string description)
        {
            Section = section;
            Key = key;
            Value = defaultValue;
            Description = description;
        }
    }

    public static class ModConfig
    {
        public const int NormalCpmAbsMin = 30;
        public const int NormalCpmAbsMax = 3600;
        public const int BoostCpmAbsMin = 1000;
        public const int BoostCpmAbsMax = 800000;

        public const float EmojiSecAbsMin = 0.2f;
        public const float EmojiSecAbsMax = 30.0f;

        public const float CraftDelayAbsMin = 0.2f;
        public const float CraftDelayAbsMax = 5.0f;

        public const int CraftQualityCount = 4; // 0..3: Common, Uncommon, Rare, Epic
        public const int CraftQualityMaskDefault = 1 | 2 | 4; // Common + Uncommon + Rare
        public const int CraftQualityMaskAll = 1 | 2 | 4 | 8;

        public const float MenuScaleAbsMin = 0.75f;
        public const float MenuScaleAbsMax = 1.75f;

        public static string ConfigPath { get; private set; }

        // General
        public static ConfigValue<KeyCode> MenuKey;
        public static ConfigValue<LanguageMode> Language;
        public static ConfigValue<float> MenuScale;
        public static ConfigValue<float> MenuX;
        public static ConfigValue<float> MenuY;

        // AutoClick
        public static ConfigValue<bool> AutoClickEnabled;
        public static ConfigValue<bool> BlockRealInput;
        public static ConfigValue<bool> AutoClickHumanize;
        public static ConfigValue<bool> AutoClickBoost;
        public static ConfigValue<int> AutoClickNormalMin;
        public static ConfigValue<int> AutoClickNormalMax;
        public static ConfigValue<int> AutoClickBoostMin;
        public static ConfigValue<int> AutoClickBoostMax;

        // AutoChest
        public static ConfigValue<bool> AutoChestCosmetic;
        public static ConfigValue<bool> AutoChestEmote;

        // AutoEmoji
        public static ConfigValue<bool> AutoEmojiEnabled;
        public static ConfigValue<float> AutoEmojiMinSec;
        public static ConfigValue<float> AutoEmojiMaxSec;

        // AutoCraft
        public static ConfigValue<bool> AutoCraftEnabled;
        public static ConfigValue<bool> AutoCraftBackground;
        public static ConfigValue<float> AutoCraftMinDelay;
        public static ConfigValue<float> AutoCraftMaxDelay;
        public static ConfigValue<int> AutoCraftQualityMask;

        public static bool IsQualitySelected(int quality)
        {
            if (quality < 0 || quality >= CraftQualityCount) return false;
            return (AutoCraftQualityMask.Value & (1 << quality)) != 0;
        }

        public static void ToggleQuality(int quality)
        {
            if (quality < 0 || quality >= CraftQualityCount) return;
            AutoCraftQualityMask.Value ^= (1 << quality);
        }

        public static void ResetToDefaults()
        {
            // Keep current UI language so the menu doesn't unexpectedly switch language on the user.
            MenuKey.Value = KeyCode.Insert;
            MenuScale.Value = 1.0f;
            MenuX.Value = 40f;
            MenuY.Value = 40f;

            AutoClickEnabled.Value = false;
            BlockRealInput.Value = true;
            AutoClickHumanize.Value = true;
            AutoClickBoost.Value = false;
            AutoClickNormalMin.Value = 180;
            AutoClickNormalMax.Value = 420;
            AutoClickBoostMin.Value = 5000;
            AutoClickBoostMax.Value = 25000;

            AutoChestCosmetic.Value = true;
            AutoChestEmote.Value = true;

            AutoEmojiEnabled.Value = false;
            AutoEmojiMinSec.Value = 1.0f;
            AutoEmojiMaxSec.Value = 5.0f;

            AutoCraftEnabled.Value = false;
            AutoCraftBackground.Value = false;
            AutoCraftMinDelay.Value = 0.4f;
            AutoCraftMaxDelay.Value = 1.2f;
            AutoCraftQualityMask.Value = CraftQualityMaskDefault;

            Save();
        }

        public static void Load()
        {
            string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AUTOCAT");
            Directory.CreateDirectory(baseDir);
            ConfigPath = Path.Combine(baseDir, "AUTOCAT.cfg");

            MenuKey = new ConfigValue<KeyCode>("General", "MenuKey", KeyCode.Insert, "Hotkey to toggle AUTOCAT menu (only when BongoCat is focused).");
            Language = new ConfigValue<LanguageMode>("General", "Language", LanguageMode.English, "English, Ukrainian, or Russian.");
            MenuScale = new ConfigValue<float>("General", "MenuScale", 1.0f, "UI scale (0.75 - 1.75).");
            MenuX = new ConfigValue<float>("General", "MenuX", 40f, "Saved menu X position.");
            MenuY = new ConfigValue<float>("General", "MenuY", 40f, "Saved menu Y position.");

            AutoClickEnabled = new ConfigValue<bool>("AutoClick", "Enabled", false, "Enable auto-clicker.");
            BlockRealInput = new ConfigValue<bool>("AutoClick", "BlockRealInput", true, "Anti-Spy: completely stop the game's 16ms keyboard/mouse/controller polling timer.");
            AutoClickHumanize = new ConfigValue<bool>("AutoClick", "HumanizeTyping", true, "Enable human typing pauses & catch-up bursts (normal mode only; always off in boost mode).");
            AutoClickBoost = new ConfigValue<bool>("AutoClick", "BoostMode", false, "Enable multi-key burst mode (disables human typing simulation).");
            AutoClickNormalMin = new ConfigValue<int>("AutoClick", "NormalMinCpm", 180, $"Normal mode min CPM ({NormalCpmAbsMin}-{NormalCpmAbsMax}).");
            AutoClickNormalMax = new ConfigValue<int>("AutoClick", "NormalMaxCpm", 420, $"Normal mode max CPM ({NormalCpmAbsMin}-{NormalCpmAbsMax}).");
            AutoClickBoostMin = new ConfigValue<int>("AutoClick", "BoostMinCpm", 5000, $"Boost mode min CPM ({BoostCpmAbsMin}-{BoostCpmAbsMax}).");
            AutoClickBoostMax = new ConfigValue<int>("AutoClick", "BoostMaxCpm", 25000, $"Boost mode max CPM ({BoostCpmAbsMin}-{BoostCpmAbsMax}).");

            AutoChestCosmetic = new ConfigValue<bool>("AutoChest", "CosmeticChest", true, "Auto-open cosmetic chest when ready.");
            AutoChestEmote = new ConfigValue<bool>("AutoChest", "EmoteChest", true, "Auto-open emote chest when ready.");

            AutoEmojiEnabled = new ConfigValue<bool>("AutoEmoji", "Enabled", false, "Auto-spawn non-consumable, non-snowball emotes.");
            AutoEmojiMinSec = new ConfigValue<float>("AutoEmoji", "MinIntervalSec", 1.0f, $"Min emote delay in seconds ({EmojiSecAbsMin}-{EmojiSecAbsMax}).");
            AutoEmojiMaxSec = new ConfigValue<float>("AutoEmoji", "MaxIntervalSec", 5.0f, $"Max emote delay in seconds ({EmojiSecAbsMin}-{EmojiSecAbsMax}).");

            AutoCraftEnabled = new ConfigValue<bool>("AutoCraft", "Enabled", false, "Auto-exchange duplicates when opening Exchange tab.");
            AutoCraftBackground = new ConfigValue<bool>("AutoCraft", "Background", false, "Craft duplicates in the background without opening the Exchange menu.");
            AutoCraftMinDelay = new ConfigValue<float>("AutoCraft", "MinDelaySec", 0.4f, $"Min craft delay in seconds ({CraftDelayAbsMin}-{CraftDelayAbsMax}).");
            AutoCraftMaxDelay = new ConfigValue<float>("AutoCraft", "MaxDelaySec", 1.2f, $"Max craft delay in seconds ({CraftDelayAbsMin}-{CraftDelayAbsMax}).");
            AutoCraftQualityMask = new ConfigValue<int>("AutoCraft", "QualityMask", CraftQualityMaskDefault, "Bitmask of qualities to craft: 1=Common, 2=Uncommon, 4=Rare, 8=Epic.");

            if (File.Exists(ConfigPath))
            {
                try
                {
                    Dictionary<string, string> raw = ReadIni(ConfigPath);
                    ReadEnum(raw, MenuKey);
                    ReadEnum(raw, Language);
                    ReadFloat(raw, MenuScale);
                    ReadFloat(raw, MenuX);
                    ReadFloat(raw, MenuY);

                    ReadBool(raw, AutoClickEnabled);
                    ReadBool(raw, BlockRealInput);
                    ReadBool(raw, AutoClickHumanize);
                    ReadBool(raw, AutoClickBoost);
                    ReadInt(raw, AutoClickNormalMin);
                    ReadInt(raw, AutoClickNormalMax);
                    ReadInt(raw, AutoClickBoostMin);
                    ReadInt(raw, AutoClickBoostMax);

                    ReadBool(raw, AutoChestCosmetic);
                    ReadBool(raw, AutoChestEmote);

                    ReadBool(raw, AutoEmojiEnabled);
                    ReadFloat(raw, AutoEmojiMinSec);
                    ReadFloat(raw, AutoEmojiMaxSec);

                    ReadBool(raw, AutoCraftEnabled);
                    ReadBool(raw, AutoCraftBackground);
                    ReadFloat(raw, AutoCraftMinDelay);
                    ReadFloat(raw, AutoCraftMaxDelay);
                    ReadInt(raw, AutoCraftQualityMask);
                }
                catch (Exception ex)
                {
                    ModLogger.Error($"Failed to read config: {ex.Message}");
                }
            }

            EnsureValidRanges();
            Save();
        }

        public static void Save()
        {
            if (string.IsNullOrEmpty(ConfigPath))
            {
                return;
            }

            try
            {
                EnsureValidRanges();
                StringBuilder sb = new StringBuilder(1024);

                WriteSection(sb, "General");
                WriteEntry(sb, MenuKey, MenuKey.Value.ToString());
                WriteEntry(sb, Language, Language.Value.ToString());
                WriteEntry(sb, MenuScale, MenuScale.Value.ToString("0.00", CultureInfo.InvariantCulture));
                WriteEntry(sb, MenuX, MenuX.Value.ToString("0.##", CultureInfo.InvariantCulture));
                WriteEntry(sb, MenuY, MenuY.Value.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine();

                WriteSection(sb, "AutoClick");
                WriteEntry(sb, AutoClickEnabled, AutoClickEnabled.Value ? "true" : "false");
                WriteEntry(sb, BlockRealInput, BlockRealInput.Value ? "true" : "false");
                WriteEntry(sb, AutoClickHumanize, AutoClickHumanize.Value ? "true" : "false");
                WriteEntry(sb, AutoClickBoost, AutoClickBoost.Value ? "true" : "false");
                WriteEntry(sb, AutoClickNormalMin, AutoClickNormalMin.Value.ToString(CultureInfo.InvariantCulture));
                WriteEntry(sb, AutoClickNormalMax, AutoClickNormalMax.Value.ToString(CultureInfo.InvariantCulture));
                WriteEntry(sb, AutoClickBoostMin, AutoClickBoostMin.Value.ToString(CultureInfo.InvariantCulture));
                WriteEntry(sb, AutoClickBoostMax, AutoClickBoostMax.Value.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine();

                WriteSection(sb, "AutoChest");
                WriteEntry(sb, AutoChestCosmetic, AutoChestCosmetic.Value ? "true" : "false");
                WriteEntry(sb, AutoChestEmote, AutoChestEmote.Value ? "true" : "false");
                sb.AppendLine();

                WriteSection(sb, "AutoEmoji");
                WriteEntry(sb, AutoEmojiEnabled, AutoEmojiEnabled.Value ? "true" : "false");
                WriteEntry(sb, AutoEmojiMinSec, AutoEmojiMinSec.Value.ToString("0.0", CultureInfo.InvariantCulture));
                WriteEntry(sb, AutoEmojiMaxSec, AutoEmojiMaxSec.Value.ToString("0.0", CultureInfo.InvariantCulture));
                sb.AppendLine();

                WriteSection(sb, "AutoCraft");
                WriteEntry(sb, AutoCraftEnabled, AutoCraftEnabled.Value ? "true" : "false");
                WriteEntry(sb, AutoCraftBackground, AutoCraftBackground.Value ? "true" : "false");
                WriteEntry(sb, AutoCraftMinDelay, AutoCraftMinDelay.Value.ToString("0.0", CultureInfo.InvariantCulture));
                WriteEntry(sb, AutoCraftMaxDelay, AutoCraftMaxDelay.Value.ToString("0.0", CultureInfo.InvariantCulture));
                WriteEntry(sb, AutoCraftQualityMask, AutoCraftQualityMask.Value.ToString(CultureInfo.InvariantCulture));

                File.WriteAllBytes(ConfigPath, new UTF8Encoding(false).GetBytes(sb.ToString()));
            }
            catch (Exception ex)
            {
                ModLogger.Error($"Failed to save config: {ex.Message}");
            }
        }

        public static void EnsureValidRanges()
        {
            MenuScale.Value = Mathf.Clamp(Mathf.Round(MenuScale.Value * 20f) / 20f, MenuScaleAbsMin, MenuScaleAbsMax);

            ClampPair(AutoClickNormalMin, AutoClickNormalMax, NormalCpmAbsMin, NormalCpmAbsMax);
            ClampPair(AutoClickBoostMin, AutoClickBoostMax, BoostCpmAbsMin, BoostCpmAbsMax);
            ClampPair(AutoEmojiMinSec, AutoEmojiMaxSec, EmojiSecAbsMin, EmojiSecAbsMax);
            ClampPair(AutoCraftMinDelay, AutoCraftMaxDelay, CraftDelayAbsMin, CraftDelayAbsMax);

            AutoCraftQualityMask.Value &= CraftQualityMaskAll;
        }

        private static void ClampPair(ConfigValue<int> minEntry, ConfigValue<int> maxEntry, int absMin, int absMax)
        {
            int min = Mathf.Clamp(minEntry.Value, absMin, absMax);
            int max = Mathf.Clamp(maxEntry.Value, absMin, absMax);
            if (min > max)
            {
                int tmp = min;
                min = max;
                max = tmp;
            }
            minEntry.Value = min;
            maxEntry.Value = max;
        }

        private static void ClampPair(ConfigValue<float> minEntry, ConfigValue<float> maxEntry, float absMin, float absMax)
        {
            float min = Mathf.Clamp(minEntry.Value, absMin, absMax);
            float max = Mathf.Clamp(maxEntry.Value, absMin, absMax);
            if (min > max)
            {
                float tmp = min;
                min = max;
                max = tmp;
            }
            minEntry.Value = min;
            maxEntry.Value = max;
        }

        private static Dictionary<string, string> ReadIni(string path)
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string section = string.Empty;
            string[] lines = File.ReadAllText(path).Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line[0] == '#' || line[0] == ';') continue;
                if (line[0] == '[' && line[line.Length - 1] == ']')
                {
                    section = line.Substring(1, line.Length - 2).Trim();
                    continue;
                }
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim();
                string val = line.Substring(eq + 1).Trim();
                map[section + "." + key] = val;
            }
            return map;
        }

        private static void ReadBool(Dictionary<string, string> raw, ConfigValue<bool> entry)
        {
            if (raw.TryGetValue(entry.Section + "." + entry.Key, out string s))
            {
                if (bool.TryParse(s, out bool v)) entry.Value = v;
            }
        }

        private static void ReadInt(Dictionary<string, string> raw, ConfigValue<int> entry)
        {
            if (raw.TryGetValue(entry.Section + "." + entry.Key, out string s))
            {
                if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v)) entry.Value = v;
            }
        }

        private static void ReadFloat(Dictionary<string, string> raw, ConfigValue<float> entry)
        {
            if (raw.TryGetValue(entry.Section + "." + entry.Key, out string s))
            {
                s = s.Replace(',', '.');
                if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) entry.Value = v;
            }
        }

        private static void ReadEnum<T>(Dictionary<string, string> raw, ConfigValue<T> entry) where T : struct
        {
            if (raw.TryGetValue(entry.Section + "." + entry.Key, out string s))
            {
                if (Enum.TryParse(s, true, out T v)) entry.Value = v;
            }
        }

        private static void WriteSection(StringBuilder sb, string section)
        {
            sb.Append('[').Append(section).AppendLine("]");
        }

        private static void WriteEntry<T>(StringBuilder sb, ConfigValue<T> entry, string valueText)
        {
            if (!string.IsNullOrEmpty(entry.Description))
            {
                sb.Append("# ").AppendLine(entry.Description);
            }
            sb.Append(entry.Key).Append(" = ").AppendLine(valueText);
        }
    }
}
