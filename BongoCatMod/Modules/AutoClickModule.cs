using System;
using System.Reflection;
using System.Threading;
using UnityEngine;

namespace BongoCatMod.Modules
{
    public static class AutoClickModule
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        private static MethodInfo _stopPollingMethod;
        private static MethodInfo _processMethod;
        private static FieldInfo _timerField;
        private static FieldInfo _timerLockField;
        private static FieldInfo _pollIntervalField;
        private static FieldInfo _keysDownField;
        private static bool _pollingStopped;
        private static bool _disabledComponent;
        private static float _antiSpyCheckTimer;

        private static readonly System.Random Rng = new System.Random();

        private static double Rand01()
        {
            return Rng.Next(0, 1000000) / 1000000.0;
        }

        // Lively human typing state (with debt/catch-up)
        private static double _nextEventTimer;
        private static double _boostAccumulator;
        private static double _targetCpm;
        private static double _clickDebt;
        private static int _charsLeftInWord;
        private static int _wordsLeftInPhrase;
        private static bool _wasBoostMode;

        // Smooth live CPM readout
        private static double _sampleWindowTime;
        private static long _sampleWindowClicks;

        public static void Initialize()
        {
            try
            {
                Type hookType = typeof(BongoCat.OSSpecific.GlobalKeyHook);
                _stopPollingMethod = hookType.GetMethod("StopPolling", Flags);
                _processMethod = hookType.GetMethod("Process", Flags);
                _timerField = hookType.GetField("_timer", Flags);
                _timerLockField = hookType.GetField("_timerLock", Flags);
                _pollIntervalField = hookType.GetField("_pollIntervalMs", Flags);
                _keysDownField = hookType.GetField("_keysDown", Flags);

                if (_stopPollingMethod == null || _timerField == null || _timerLockField == null)
                {
                    throw new MissingMemberException("GlobalKeyHook polling members not found.");
                }

                ResetWaveState();
                ApplyPollingState();
                SessionStats.AutoClick.SetOk();
            }
            catch (Exception ex)
            {
                SessionStats.AutoClick.SetError(ex.Message);
                ModLogger.Error($"[AutoClick] Init failed: {ex.Message}");
            }
        }

        public static void ApplyPollingState()
        {
            if (ModConfig.BlockRealInput.Value)
            {
                StopGamePolling();
            }
            else
            {
                ResumeGamePolling();
            }

            if (ModConfig.AutoClickEnabled.Value)
            {
                ResetWaveState();
            }
            else
            {
                SessionStats.CurrentCpm = 0f;
                _sampleWindowTime = 0;
                _sampleWindowClicks = 0;
            }
        }

        public static void ForceResumeOnShutdown()
        {
            ResumeGamePolling();
        }

        private static void StopGamePolling()
        {
            BongoCat.OSSpecific.GlobalKeyHook inst = BongoCat.OSSpecific.GlobalKeyHook.Instance;
            if (inst == null)
            {
                return;
            }

            bool wasRunning = false;
            if (_timerField != null && _timerField.GetValue(inst) != null)
            {
                wasRunning = true;
                try
                {
                    _stopPollingMethod?.Invoke(inst, null);
                }
                catch (Exception ex)
                {
                    ModLogger.Error($"[AntiSpy] StopPolling failed: {ex.Message}");
                }
            }

            if (_keysDownField != null)
            {
                _keysDownField.SetValue(inst, 0);
            }

            if (inst.enabled)
            {
                inst.enabled = false;
                _disabledComponent = true;
            }

            if (!_pollingStopped || wasRunning)
            {
                _pollingStopped = true;
                ModLogger.Info("[AntiSpy] Game 16ms key polling STOPPED.");
            }
        }

        private static void ResumeGamePolling()
        {
            BongoCat.OSSpecific.GlobalKeyHook inst = BongoCat.OSSpecific.GlobalKeyHook.Instance;
            if (inst == null)
            {
                return;
            }

            bool resumed = false;
            if (_timerField != null && _timerLockField != null && _processMethod != null)
            {
                object timerLock = _timerLockField.GetValue(inst);
                if (timerLock != null)
                {
                    lock (timerLock)
                    {
                        if (_timerField.GetValue(inst) == null && _pollingStopped)
                        {
                            int interval = 16;
                            if (_pollIntervalField != null)
                            {
                                int current = (int)_pollIntervalField.GetValue(inst);
                                if (current > 0) interval = current;
                            }
                            Timer newTimer = new Timer(state =>
                            {
                                try
                                {
                                    _processMethod.Invoke(inst, null);
                                }
                                catch
                                {
                                    // Ignore if object destroyed mid-tick.
                                }
                            }, null, 0, interval);
                            _timerField.SetValue(inst, newTimer);
                            resumed = true;
                        }
                    }
                }
            }

            if (_disabledComponent)
            {
                inst.enabled = true;
                _disabledComponent = false;
            }

            if (_pollingStopped || resumed)
            {
                _pollingStopped = false;
                if (resumed)
                {
                    ModLogger.Info("[AntiSpy] Game 16ms key polling RESUMED.");
                }
            }
        }

        private static void ResetWaveState()
        {
            _nextEventTimer = 0.05;
            _boostAccumulator = 0.0;
            _clickDebt = 0.0;
            _charsLeftInWord = Rng.Next(3, 9);
            _wordsLeftInPhrase = Rng.Next(3, 7);
            _wasBoostMode = ModConfig.AutoClickBoost.Value;
            PickNextTargetCpm();
        }

        private static void PickNextTargetCpm()
        {
            if (ModConfig.AutoClickBoost.Value)
            {
                int min = ModConfig.AutoClickBoostMin.Value;
                int max = ModConfig.AutoClickBoostMax.Value;
                _targetCpm = (min >= max) ? min : min + Rand01() * (max - min);
            }
            else
            {
                int min = ModConfig.AutoClickNormalMin.Value;
                int max = ModConfig.AutoClickNormalMax.Value;
                _targetCpm = (min >= max) ? min : min + Rand01() * (max - min);
            }
        }

        public static void Tick(float dt)
        {
            if (SessionStats.AutoClick.State != ModuleState.Ok)
            {
                return;
            }

            BongoCat.OSSpecific.GlobalKeyHook inst = BongoCat.OSSpecific.GlobalKeyHook.Instance;
            if (inst != null)
            {
                if (ModConfig.BlockRealInput.Value)
                {
                    if (inst.enabled || !_pollingStopped)
                    {
                        StopGamePolling();
                        _antiSpyCheckTimer = 2.0f;
                    }
                    else
                    {
                        _antiSpyCheckTimer -= dt;
                        if (_antiSpyCheckTimer <= 0f)
                        {
                            _antiSpyCheckTimer = 2.0f;
                            if (_timerField != null && _timerField.GetValue(inst) != null)
                            {
                                StopGamePolling();
                            }
                        }
                    }
                }
                else if (_pollingStopped || _disabledComponent)
                {
                    ResumeGamePolling();
                }
            }

            if (!ModConfig.AutoClickEnabled.Value)
            {
                return;
            }

            if (inst == null || inst.OnKeyPressed == null || dt <= 0f)
            {
                return;
            }

            double clampedDt = dt > 0.25f ? 0.25 : dt;

            bool boost = ModConfig.AutoClickBoost.Value;
            if (boost != _wasBoostMode)
            {
                ResetWaveState();
            }

            int emitted = !boost ? TickNormalMode(clampedDt) : TickBoostMode(clampedDt);

            if (emitted > 0)
            {
                inst.OnKeyPressed(emitted);
                SessionStats.Clicks += emitted;
                _sampleWindowClicks += emitted;
            }

            _sampleWindowTime += clampedDt;
            if (_sampleWindowTime >= 0.5)
            {
                float instantCpm = (float)(_sampleWindowClicks / _sampleWindowTime * 60.0);
                SessionStats.CurrentCpm = SessionStats.CurrentCpm <= 0.1f
                    ? instantCpm
                    : Mathf.Lerp(SessionStats.CurrentCpm, instantCpm, 0.35f);
                _sampleWindowTime = 0;
                _sampleWindowClicks = 0;
            }
        }

        /// <summary>
        /// Normal 1-key mode: lively human typing with real thinking pauses and fast catch-up bursts
        /// so the actual average hits the chosen [Min, Max] CPM naturally.
        /// When Min == Max, randomness & pauses are disabled for a fixed steady interval.
        /// </summary>
        private static int TickNormalMode(double dt)
        {
            int min = ModConfig.AutoClickNormalMin.Value;
            int max = ModConfig.AutoClickNormalMax.Value;
            bool isFixed = min >= max;

            if (_targetCpm < min || _targetCpm > max || isFixed)
            {
                _targetCpm = isFixed ? min : Math.Max(min, Math.Min(max, _targetCpm));
            }

            if (isFixed)
            {
                _nextEventTimer -= dt;
                if (_nextEventTimer > 0.0) return 0;
                _nextEventTimer = 60.0 / Math.Max(1.0, min);
                return 1;
            }

            if (!ModConfig.AutoClickHumanize.Value)
            {
                _nextEventTimer -= dt;
                if (_nextEventTimer > 0.0) return 0;
                double cpm = min + Rand01() * (max - min);
                _targetCpm = cpm;
                _nextEventTimer = Math.Max(0.012, 60.0 / Math.Max(1.0, cpm));
                return 1;
            }

            // Accumulate expected clicks continuously, even during pauses!
            _clickDebt += (_targetCpm / 60.0) * dt;
            double maxDebt = Math.Max(8.0, (_targetCpm / 60.0) * 6.0);
            if (_clickDebt > maxDebt) _clickDebt = maxDebt;
            if (_clickDebt < -3.0) _clickDebt = -3.0;

            _nextEventTimer -= dt;
            if (_nextEventTimer > 0.0)
            {
                return 0;
            }

            // Emit 1 real keystroke and reduce debt
            _clickDebt -= 1.0;

            double baseInterval = 60.0 / Math.Max(1.0, _targetCpm);
            // Scale pauses down gracefully at high normal CPMs (>600) so target speed stays reachable.
            double pauseScale = Math.Min(1.0, 280.0 / Math.Max(1.0, _targetCpm));

            double delay;
            _charsLeftInWord--;

            if (_charsLeftInWord <= 0)
            {
                _charsLeftInWord = Rng.Next(3, 10);
                _wordsLeftInPhrase--;

                if (_wordsLeftInPhrase <= 0)
                {
                    // Real human thinking / reading pause (1.0 - 3.6s at typical typing speed)
                    double thinkPause = (1.0 + Rand01() * 2.6) * pauseScale;
                    delay = Math.Max(baseInterval * 2.2, thinkPause);

                    _wordsLeftInPhrase = Rng.Next(3, 7);
                    // Smoothly drift target CPM inside [min, max] for the next phrase
                    double drift = min + Rand01() * (max - min);
                    _targetCpm = _targetCpm * 0.30 + drift * 0.70;
                }
                else
                {
                    // Brief space/word pause (0.14 - 0.36s at typical typing speed)
                    double wordPause = (0.14 + Rand01() * 0.22) * pauseScale;
                    delay = Math.Max(baseInterval * 1.15, wordPause);
                }
            }
            else
            {
                // Inside a word: if behind schedule (debt > 0 after a pause), burst faster to catch up!
                double catchupFactor;
                if (_clickDebt > 0.5)
                {
                    catchupFactor = 1.65 + Math.Min(1.25, _clickDebt * 0.14);
                }
                else if (_clickDebt < -0.5)
                {
                    catchupFactor = 0.78;
                }
                else
                {
                    catchupFactor = 1.15;
                }

                double jitter = 0.80 + Rand01() * 0.40;
                delay = (baseInterval / catchupFactor) * jitter;
            }

            _nextEventTimer = Math.Max(0.012, delay);
            return 1;
        }

        /// <summary>
        /// Boost multi-key mode: NO human typing simulation or pauses — steady, direct throughput
        /// cleanly inside [Min, Max] CPM.
        /// </summary>
        private static int TickBoostMode(double dt)
        {
            int min = ModConfig.AutoClickBoostMin.Value;
            int max = ModConfig.AutoClickBoostMax.Value;
            bool isFixed = min >= max;

            if (isFixed)
            {
                _targetCpm = min;
            }
            else
            {
                if (_targetCpm < min || _targetCpm > max)
                {
                    _targetCpm = min + Rand01() * (max - min);
                }
                // Gentle direct drift inside [min, max] without pauses
                _charsLeftInWord--;
                if (_charsLeftInWord <= 0)
                {
                    _charsLeftInWord = 20;
                    double drift = min + Rand01() * (max - min);
                    _targetCpm = _targetCpm * 0.5 + drift * 0.5;
                }
            }

            _nextEventTimer -= dt;
            if (_nextEventTimer > 0.0)
            {
                return 0;
            }

            const double burstDt = 0.05; // clean steady 20 Hz
            _nextEventTimer = burstDt;

            double exactClicks = (_targetCpm / 60.0) * burstDt + _boostAccumulator;
            int count = (int)Math.Floor(exactClicks);
            _boostAccumulator = exactClicks - count;

            return count > 0 ? count : 0;
        }
    }
}
