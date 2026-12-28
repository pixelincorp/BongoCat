using System;
using System.Threading;
using BongoCatMod;
using BongoCatMod.Modules;
using BongoCatMod.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Doorstop
{
    public static class Entrypoint
    {
        private static bool _bootstrapped;

        public static void Start()
        {
            try
            {
                ModLogger.Initialize();
                ModLogger.Info("Doorstop entrypoint invoked.");

                Thread waiter = new Thread(WaitForUnityAndHook);
                waiter.Start();
            }
            catch (Exception ex)
            {
                ModLogger.Error($"Entrypoint failed: {ex}");
            }
        }

        private static void WaitForUnityAndHook()
        {
            try
            {
                for (int i = 0; i < 3000; i++)
                {
                    Type smType = Type.GetType("UnityEngine.SceneManagement.SceneManager, UnityEngine.CoreModule");
                    Type shopType = Type.GetType("BongoCat.Shop, Assembly-CSharp");
                    if (smType != null && shopType != null)
                    {
                        HookSceneLoaded();
                        return;
                    }
                    Thread.Sleep(10);
                }
                ModLogger.Error("Timed out waiting for UnityEngine.CoreModule and Assembly-CSharp.");
            }
            catch (Exception ex)
            {
                ModLogger.Error($"WaitForUnityAndHook failed: {ex}");
            }
        }

        private static void HookSceneLoaded()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            ModLogger.Info("Subscribed to SceneManager.sceneLoaded.");
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (_bootstrapped) return;
            _bootstrapped = true;
            SceneManager.sceneLoaded -= OnSceneLoaded;

            try
            {
                GameObject go = new GameObject("AUTOCAT_Runner");
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.AddComponent<AutocatRunner>();
                ModLogger.Info("AUTOCAT_Runner created.");
            }
            catch (Exception ex)
            {
                ModLogger.Error($"Failed to create AUTOCAT_Runner: {ex}");
            }
        }
    }
}

namespace BongoCatMod
{
    public sealed class AutocatRunner : MonoBehaviour
    {
        public const string PluginName = "AUTOCAT";
        public const string PluginVersion = "1.0.1";

        private ModMenuUI _menu;

        private void Awake()
        {
            ModConfig.Load();
            Localization.Initialize();

            // Each module initializes in its own try/catch so a game update breaking one module
            // never crashes the game or disables the other modules.
            WindowHookModule.Initialize();
            AutoClickModule.Initialize();
            AutoChestModule.Initialize();
            AutoEmojiModule.Initialize();
            AutoCraftModule.Initialize();
            UpdateCheckerModule.Initialize();

            _menu = gameObject.AddComponent<ModMenuUI>();
            ModLogger.Info($"{PluginName} {PluginVersion} ready. Press {ModConfig.MenuKey.Value} while game is focused to toggle menu.");
        }

        private void Update()
        {
            // Toggle menu ONLY when the BongoCat window is actively focused
            if (Application.isFocused && Input.GetKeyDown(ModConfig.MenuKey.Value))
            {
                if (_menu != null)
                {
                    _menu.SetOpen(!ModMenuUI.IsOpen);
                }
            }

            float dt = Time.unscaledDeltaTime;
            WindowHookModule.Tick();
            AutoClickModule.Tick(dt);
            AutoChestModule.Tick(dt);
            AutoEmojiModule.Tick(dt);
            AutoCraftModule.Tick(dt);
            UpdateCheckerModule.Tick(dt);
        }

        private void OnDestroy()
        {
            UpdateCheckerModule.Shutdown();
            AutoClickModule.ForceResumeOnShutdown();
            WindowHookModule.ResetOnShutdown();
            Localization.Shutdown();
        }
    }
}
