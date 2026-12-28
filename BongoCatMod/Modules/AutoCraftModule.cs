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

        private static readonly List<SteamItemRuntime> BgItems = new List<SteamItemRuntime>(10);
        private static readonly List<long> BgCounts = new List<long>(10);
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
            if (ex.HasItemsSlotted) return false;

            CatInventory inv = CatInventory.Instance;
            if (inv == null || !inv.IsInitialized || inv.FetchingItems || inv.Items == null) return false;
            if ((bool)_isExchangingField.GetValue(ex)) return false;

            return FindBackgroundCraftBatch(ex, BgItems, BgCounts);
        }

        /// <summary>
        /// Builds a list of UNIQUE items and their corresponding input counts summing to requiredCount
        /// (usually 10), because ExchangeTransaction.Run reads item.CurrentlyInExchangeSlot per unique item.
        /// Always keeps at least 1 copy of each item.
        /// </summary>
        private static bool FindBackgroundCraftBatch(ItemExchange ex, List<SteamItemRuntime> outItems, List<long> outCounts)
        {
            outItems.Clear();
            outCounts.Clear();

            List<ExchangeSlot> slots = _exchangeSlotsField.GetValue(ex) as List<ExchangeSlot>;
            int requiredCount = (slots != null && slots.Count > 0) ? slots.Count : 10;

            CatInventory inv = CatInventory.Instance;
            if (inv == null || inv.Items == null) return false;

            for (int g = 0; g < CraftGroups.Length; g++)
            {
                ExchangeGroup group = CraftGroups[g];
                for (int q = 0; q < ModConfig.CraftQualityCount; q++)
                {
                    if (!ModConfig.IsQualitySelected(q)) continue;

                    outItems.Clear();
                    outCounts.Clear();
                    long total = 0L;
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
                        long take = Math.Min(available, requiredCount - total);
                        if (take > 0L)
                        {
                            outItems.Add(item);
                            outCounts.Add(take);
                            total += take;
                        }

                        if (total >= requiredCount)
                        {
                            SingleItemArg[0] = null;
                            return true;
                        }
                    }
                }
            }

            SingleItemArg[0] = null;
            outItems.Clear();
            outCounts.Clear();
            return false;
        }

        private static long SumItemQuantities(List<SteamItemRuntime> items)
        {
            long sum = 0L;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] != null)
                {
                    sum += items[i].RuntimeData.GetTotalQuantity();
                }
            }
            return sum;
        }

        private static long SumGroupQualityQuantity(CatInventory inv, ExchangeGroup group, QualityCategory quality)
        {
            if (inv == null || inv.Items == null) return 0L;
            long sum = 0L;
            for (int i = 0; i < inv.Items.Count; i++)
            {
                SteamItemRuntime item = inv.Items[i];
                if (item != null && item.ExchangeGroup == group && item.QualityCategory == quality)
                {
                    sum += item.RuntimeData.GetTotalQuantity();
                }
            }
            return sum;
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
                    ExchangeGroup group = self.CurrentTabGroup;
                    QualityCategory chosen;
                    if (!TryFindSelectedFillableQuality(self, group, out chosen))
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

                    CatInventory invBefore = CatInventory.Instance;
                    long totalBefore = SumGroupQualityQuantity(invBefore, group, chosen);

                    self.SlotDuplicatesOfQuality((int)chosen);
                    self.UpdateInteractable();

                    Button btn = _exchangeButtonField.GetValue(self) as Button;
                    if (btn == null || !btn.interactable)
                    {
                        break;
                    }

                    self.TryExchange();

                    while (self != null && (bool)_isExchangingField.GetValue(self))
                    {
                        yield return null;
                    }

                    long totalAfter = SumGroupQualityQuantity(CatInventory.Instance, group, chosen);
                    if (totalAfter < totalBefore)
                    {
                        SessionStats.Crafts++;
                    }
                    else
                    {
                        ModLogger.Info("[AutoCraft] Open-tab exchange did not consume items (Steam error or timeout). Stopping loop.");
                        break;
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
            List<SteamItemRuntime> batchItems = new List<SteamItemRuntime>(10);
            List<long> batchCounts = new List<long>(10);

            try
            {
                ExchangeTransaction tx = _transactionField.GetValue(self) as ExchangeTransaction;
                if (tx == null)
                {
                    yield break;
                }

                while (self != null && !self.IsVisible && !self.HasItemsSlotted &&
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

                    if (!FindBackgroundCraftBatch(self, batchItems, batchCounts))
                    {
                        break;
                    }

                    // Set CurrentlyInExchangeSlot for each unique item so ExchangeTransaction.Run can read it.
                    long totalBefore = SumItemQuantities(batchItems);
                    for (int i = 0; i < batchItems.Count; i++)
                    {
                        batchItems[i].CurrentlyInExchangeSlot = batchCounts[i];
                    }

                    _isExchangingField.SetValue(self, true);
                    try
                    {
                        yield return tx.Run(batchItems, 1);
                    }
                    finally
                    {
                        for (int i = 0; i < batchItems.Count; i++)
                        {
                            if (batchItems[i] != null)
                            {
                                batchItems[i].CurrentlyInExchangeSlot = 0L;
                            }
                        }
                        if (self != null)
                        {
                            _isExchangingField.SetValue(self, false);
                        }
                    }

                    long totalAfter = SumItemQuantities(batchItems);
                    if (totalAfter < totalBefore)
                    {
                        SessionStats.Crafts++;
                        if (inv != null)
                        {
                            inv.UpdateVisuals();
                        }
                        yield return new WaitForSeconds(0.6f);
                    }
                    else
                    {
                        ModLogger.Info("[AutoCraft] Background exchange did not consume items (Steam error or timeout). Backing off 30s.");
                        _bgCheckTimer = 30.0f;
                        break;
                    }
                }
            }
            finally
            {
                for (int i = 0; i < batchItems.Count; i++)
                {
                    if (batchItems[i] != null)
                    {
                        batchItems[i].CurrentlyInExchangeSlot = 0L;
                    }
                }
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
