using System;
using System.Collections.Generic;
using System.Reflection;
using BongoCat.Emotes;

namespace BongoCatMod.Modules
{
    public static class AutoEmojiModule
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        private static FieldInfo _entriesField;
        private static FieldInfo _spawnerField;
        private static readonly List<EmoteDonutEntry> ValidBuffer = new List<EmoteDonutEntry>(16);
        private static float _timer;

        public static void Initialize()
        {
            try
            {
                Type donutType = typeof(EmoteDonut);
                _entriesField = donutType.GetField("_entries", Flags);
                _spawnerField = donutType.GetField("emoteSpawner", Flags);

                if (_entriesField == null || _spawnerField == null)
                {
                    throw new MissingFieldException("EmoteDonut._entries or EmoteDonut.emoteSpawner not found.");
                }

                ScheduleNext();
                SessionStats.AutoEmoji.SetOk();
            }
            catch (Exception ex)
            {
                SessionStats.AutoEmoji.SetError(ex.Message);
                ModLogger.Error($"[AutoEmoji] Init failed: {ex.Message}");
            }
        }

        public static void ScheduleNext()
        {
            float min = ModConfig.AutoEmojiMinSec.Value;
            float max = ModConfig.AutoEmojiMaxSec.Value;
            _timer = (min >= max) ? min : UnityEngine.Random.Range(min, max);
        }

        public static void Tick(float dt)
        {
            if (SessionStats.AutoEmoji.State != ModuleState.Ok || !ModConfig.AutoEmojiEnabled.Value)
            {
                return;
            }

            _timer -= dt;
            if (_timer > 0f)
            {
                return;
            }

            ScheduleNext();

            EmoteDonut donut = EmoteDonut.Instance;
            if (donut == null)
            {
                return;
            }

            try
            {
                List<EmoteDonutEntry> entries = _entriesField.GetValue(donut) as List<EmoteDonutEntry>;
                EmoteSpawner spawner = _spawnerField.GetValue(donut) as EmoteSpawner;
                if (entries == null || entries.Count == 0 || spawner == null)
                {
                    return;
                }

                ValidBuffer.Clear();
                for (int i = 0; i < entries.Count; i++)
                {
                    EmoteDonutEntry e = entries[i];
                    if (e != null &&
                        e.SteamItem != null &&
                        !e.SteamItem.IsConsumable &&
                        spawner.GetBehaviorOverride(e.SteamItem.Id) != EmoteBehaviorOverride.Snowball)
                    {
                        ValidBuffer.Add(e);
                    }
                }

                if (ValidBuffer.Count > 0)
                {
                    EmoteDonutEntry chosen = ValidBuffer[UnityEngine.Random.Range(0, ValidBuffer.Count)];
                    chosen.SpawnEmoteParticle();
                    SessionStats.Emotes++;
                }
            }
            catch (Exception ex)
            {
                SessionStats.AutoEmoji.SetError(ex.Message);
                ModLogger.Error($"[AutoEmoji] Runtime error: {ex.Message}");
            }
        }
    }
}
