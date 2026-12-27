using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BongoCat;
using BongoCat.Steam.Exchanges;
using BongoCat.SteamJsonParser;
using Steam.Exchanges;
using UnityEngine;
using UnityEngine.UI;

namespace BongoCatMod.Modules
{
    public static class AutoCraftModule
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        private static FieldInfo _isExchangingField;
        private static FieldInfo _exchangeButtonField;
        private static FieldInfo _exchangeSlotsField;
        private static FieldInfo _transactionField;
        private static MethodInfo _passesFiltersMethod;
        private static MethodInfo _isExchangeableMethod;

        private static bool _running;
        private static bool _wasVisible;
        private static float _bgCheckTimer = 6.0f;

        private static readonly List<SteamItemRuntime> BgBuffer = new List<SteamItemRuntime>(16);
        private static readonly ExchangeGroup[] CraftGroups = { ExchangeGroup.Cosmetics, ExchangeGroup.Emotes };
        private static readonly object[] SingleItemArg = new object[1];

        public static void Initialize()
        {
            try
            {
                Type exType = typeof(ItemExchange);
                _isExchangingField = exType.GetField("_isExchanging", Flags);
                _exchangeButtonField = exType.GetField("_exchangeButton", Flags);
                _exchangeSlotsField = exType.GetField("_exchangeSlots", Flags);
                _transactionField = exType.GetField("_transaction", Flags);
                _passesFiltersMethod = exType.GetMethod("PassesFilters", Flags);
                _isExchangeableMethod = exType.GetMethod("IsItemExchangeable", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);

                if (_isExchangingField == null || _exchangeButtonField == null)
                {
                    throw new MissingFieldException("ItemExchange._isExchanging or _exchangeButton not found.");
                }

                SessionStats.AutoCraft.SetOk();
            }
            catch (Exception ex)
            {
                SessionStats.AutoCraft.SetError(ex.Message);
                ModLogger.Error($"[AutoCraft] Init failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Called by AutoChestModule right after a chest purchase so background craft
        /// triggers quickly (~2.5s) instead of waiting for the full fallback poll.
        /// </summary>
        public static void NotifyInventoryChanged()
        {
            if (_bgCheckTimer > 2.5f)
            {
                _bgCheckTimer = 2.5f;
            }
        }

        public static void Tick(float dt)
        {
            if (SessionStats.AutoCraft.State != ModuleState.Ok)
            {
                return;
            }

            ItemExchange ex = ItemExchange.Instance;
            if (ex == null)
            {
                _wasVisible = false;
                return;
            }

            bool isVis = ex.IsVisible;

            // 1. Open-tab craft mode
            if (isVis && !_wasVisible && ModConfig.AutoCraftEnabled.Value && !_running)
            {
                ex.StartCoroutine(OpenTabCraftRoutine(ex));
            }
            _wasVisible = isVis;

            // 2. Background craft mode (no menu open required; low-frequency fallback + chest event)
            if (!isVis && ModConfig.AutoCraftEnabled.Value && ModConfig.AutoCraftBackground.Value && !_running)
            {
                _bgCheckTimer -= dt;
                if (_bgCheckTimer <= 0f)
                {
                    _bgCheckTimer = 12.0f;
                    if (CanRunBackgroundCraft(ex))
                    {
                        ex.StartCoroutine(BackgroundCraftRoutine(ex));
                    }
                }
            }
        }

        private static bool CanRunBackgroundCraft(ItemExchange ex)
        {
            if (_transactionField == null || _exchangeSlotsField == null) return false;
            if (ModConfig.AutoCraftQualityMask.Value == 0) return false;

            CatInventory inv = CatInventory.Instance;
            if (inv == null || !inv.IsInitialized || inv.FetchingItems || inv.Items == null) return false;
            if ((bool)_isExchangingField.GetValue(ex)) return false;

            return FindCraftBatch(ex, BgBuffer);
        }

        private static bool FindCraftBatch(ItemExchange ex, List<SteamItemRuntime> outBatch)
        {
            outBatch.Clear();

            List<ExchangeSlot> slots = _exchangeSlotsField.GetValue(ex) as List<ExchangeSlot>;
            int requiredCount = (slots != null && slots.Count > 0) ? slots.Count : 10;

            CatInventory inv = CatInventory.Instance;
            if (inv == null || inv.Items == null) return false;

            // Check Cosmetics and Emotes across all selected qualities (lowest first)
            for (int g = 0; g < CraftGroups.Length; g++)
            {
                ExchangeGroup group = CraftGroups[g];
                for (int q = 0; q < ModConfig.CraftQualityCount; q++)
                {
                    if (!ModConfig.IsQualitySelected(q)) continue;

                    outBatch.Clear();
                    QualityCategory targetQ = (QualityCategory)q;

                    for (int i = 0; i < inv.Items.Count; i++)
                    {
                        SteamItemRuntime item = inv.Items[i];
                        if (item == null) continue;
                        if (item.ExchangeGroup != group || item.QualityCategory != targetQ) continue;

                        long qty = item.RuntimeData.GetTotalQuantity();
                        if (qty <= 1L) continue;

                        SingleItemArg[0] = item;
                        if (_isExchangeableMethod != null && !(bool)_isExchangeableMethod.Invoke(null, SingleItemArg))
                        {
                            continue;
                        }
                        if (_passesFiltersMethod != null && !(bool)_passesFiltersMethod.Invoke(ex, SingleItemArg))
                        {
                            continue;
                        }

                        long available = qty - 1L; // Always keep at least 1 copy of each item
                        for (long c = 0L; c < available && outBatch.Count < requiredCount; c++)
                        {
                            outBatch.Add(item);
                        }

                        if (outBatch.Count >= requiredCount)
                        {
                            SingleItemArg[0] = null;
                            return true;
                        }
                    }
                }
            }

            SingleItemArg[0] = null;
            outBatch.Clear();
            return false;
        }

        private static float NextDelay()
        {
            float min = ModConfig.AutoCraftMinDelay.Value;
            float max = ModConfig.AutoCraftMaxDelay.Value;
            return (min >= max) ? min : UnityEngine.Random.Range(min, max);
        }

        private static IEnumerator OpenTabCraftRoutine(ItemExchange self)
        {
            _running = true;
            try
            {
                yield return new WaitForSeconds(NextDelay());

                while (self != null && self.IsVisible && ModConfig.AutoCraftEnabled.Value)
                {
                    QualityCategory chosen;
                    if (!TryFindSelectedFillableQuality(self, self.CurrentTabGroup, out chosen))
                    {
                        break;
                    }

                    while (self != null && (bool)_isExchangingField.GetValue(self))
                    {
                        yield return null;
                    }

                    if (self == null || !self.IsVisible || !ModConfig.AutoCraftEnabled.Value)
                    {
                        break;
                    }

                    self.SlotDuplicatesOfQuality((int)chosen);
                    self.UpdateInteractable();

                    Button btn = _exchangeButtonField.GetValue(self) as Button;
                    if (btn == null || !btn.interactable)
                    {
                        break;
                    }

                    self.TryExchange();
                    SessionStats.Crafts++;

                    while (self != null && (bool)_isExchangingField.GetValue(self))
                    {
                        yield return null;
                    }

                    yield return new WaitForSeconds(NextDelay());
                }
            }
            finally
            {
                _running = false;
            }
        }

        private static IEnumerator BackgroundCraftRoutine(ItemExchange self)
        {
            _running = true;
            try
            {
                ExchangeTransaction tx = _transactionField.GetValue(self) as ExchangeTransaction;
                if (tx == null)
                {
                    yield break;
                }

                while (self != null && !self.IsVisible &&
                       ModConfig.AutoCraftEnabled.Value &&
                       ModConfig.AutoCraftBackground.Value)
                {
                    CatInventory inv = CatInventory.Instance;
                    if (inv == null || !inv.IsInitialized || inv.FetchingItems)
                    {
                        break;
                    }

                    if ((bool)_isExchangingField.GetValue(self))
                    {
                        yield return null;
                        continue;
                    }

                    List<SteamItemRuntime> batch = new List<SteamItemRuntime>(10);
                    if (!FindCraftBatch(self, batch))
                    {
                        break;
                    }

                    _isExchangingField.SetValue(self, true);
                    yield return tx.Run(batch, 1);
                    if (self != null)
                    {
                        _isExchangingField.SetValue(self, false);
                    }

                    SessionStats.Crafts++;
                    if (inv != null)
                    {
                        inv.UpdateVisuals();
                    }

                    // Background craft uses a fixed lightweight delay (ignores the delay slider).
                    yield return new WaitForSeconds(0.3f);
                }
            }
            finally
            {
                if (self != null)
                {
                    _isExchangingField.SetValue(self, false);
                }
                _running = false;
            }
        }

        private static bool TryFindSelectedFillableQuality(ItemExchange ex, ExchangeGroup group, out QualityCategory quality)
        {
            quality = QualityCategory.Common;
            if (ModConfig.AutoCraftQualityMask.Value == 0) return false;

            List<ExchangeSlot> slots = _exchangeSlotsField?.GetValue(ex) as List<ExchangeSlot>;
            int requiredCount = (slots != null && slots.Count > 0) ? slots.Count : 10;

            CatInventory inv = CatInventory.Instance;
            if (inv == null || inv.Items == null) return false;

            for (int q = 0; q < ModConfig.CraftQualityCount; q++)
            {
                if (!ModConfig.IsQualitySelected(q)) continue;

                long totalDupes = 0L;
                QualityCategory targetQ = (QualityCategory)q;

                for (int i = 0; i < inv.Items.Count; i++)
                {
                    SteamItemRuntime item = inv.Items[i];
                    if (item == null || item.ExchangeGroup != group || item.QualityCategory != targetQ) continue;
                    long qty = item.RuntimeData.GetTotalQuantity();
                    if (qty <= 1L) continue;
                    SingleItemArg[0] = item;
                    if (_isExchangeableMethod != null && !(bool)_isExchangeableMethod.Invoke(null, SingleItemArg)) continue;
                    if (_passesFiltersMethod != null && !(bool)_passesFiltersMethod.Invoke(ex, SingleItemArg)) continue;

                    totalDupes += qty - 1L;
                    if (totalDupes >= requiredCount)
                    {
                        SingleItemArg[0] = null;
                        quality = targetQ;
                        return true;
                    }
                }
            }

            SingleItemArg[0] = null;
            return false;
        }
    }
}
