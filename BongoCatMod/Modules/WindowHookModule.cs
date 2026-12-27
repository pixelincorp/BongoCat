using System;
using BongoCat;
using BongoCat.OSSpecific;
using BongoCatMod.UI;

namespace BongoCatMod.Modules
{
    public static class WindowHookModule
    {
        private static bool _renderDemandActive;
        private static bool _weForcedInteractive;

        public static void Initialize()
        {
            try
            {
                // Verify TransparentWindow.ForceInteractive is accessible
                _ = TransparentWindow.ForceInteractive;
                SessionStats.WindowHook.SetOk();
            }
            catch (Exception ex)
            {
                SessionStats.WindowHook.SetError(ex.Message);
                ModLogger.Error($"[WindowHook] Init failed: {ex.Message}");
            }
        }

        public static void Tick()
        {
            if (SessionStats.WindowHook.State != ModuleState.Ok)
            {
                return;
            }

            try
            {
                bool needInteractive = ModMenuUI.IsOpen &&
                                       (ModMenuUI.IsInteracting || ModMenuUI.ContainsScreenPoint(TransparentWindow.MousePosition));

                if (needInteractive)
                {
                    TransparentWindow.ForceInteractive = true;
                    _weForcedInteractive = true;
                }
                else if (_weForcedInteractive)
                {
                    TransparentWindow.ForceInteractive = false;
                    _weForcedInteractive = false;
                }
            }
            catch
            {
                // Ignore if window not yet initialized.
            }
        }

        public static void SetMenuRenderDemand(bool active)
        {
            if (_renderDemandActive == active)
            {
                return;
            }

            _renderDemandActive = active;
            try
            {
                if (OnDemandRenderHelper.Instance != null)
                {
                    OnDemandRenderHelper.Instance.ToggleRenderDemand(active);
                }
            }
            catch
            {
                // Non-critical helper.
            }
        }

        public static void ResetOnShutdown()
        {
            if (_weForcedInteractive)
            {
                try { TransparentWindow.ForceInteractive = false; } catch { }
                _weForcedInteractive = false;
            }
            SetMenuRenderDemand(false);
        }
    }
}
