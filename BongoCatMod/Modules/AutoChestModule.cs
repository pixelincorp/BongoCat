using System;
using System.Reflection;
using BongoCat;

namespace BongoCatMod.Modules
{
    public static class AutoChestModule
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        private static FieldInfo _shopItemField;
        private static FieldInfo _waitingField;
        private static float _checkTimer;

        public static void Initialize()
        {
            try
            {
                _shopItemField = typeof(Shop).GetField("_shopItem", Flags);
                _waitingField = typeof(ShopItem).GetField("_waitingForServer", Flags);

                if (_shopItemField == null)
                {
                    throw new MissingFieldException("Shop._shopItem not found.");
                }

                SessionStats.AutoChest.SetOk();
            }
            catch (Exception ex)
            {
                SessionStats.AutoChest.SetError(ex.Message);
                ModLogger.Error($"[AutoChest] Init failed: {ex.Message}");
            }
        }

        public static void Tick(float dt)
        {
            if (SessionStats.AutoChest.State != ModuleState.Ok)
            {
                return;
            }

            _checkTimer -= dt;
            if (_checkTimer > 0f)
            {
                return;
            }
            _checkTimer = 0.5f;

            try
            {
                if (ModConfig.AutoChestCosmetic.Value)
                {
                    TryOpen(Shop.NormalShop);
                }
                if (ModConfig.AutoChestEmote.Value)
                {
                    TryOpen(Shop.EmoteShop);
                }
            }
            catch (Exception ex)
            {
                SessionStats.AutoChest.SetError(ex.Message);
                ModLogger.Error($"[AutoChest] Runtime error: {ex.Message}");
            }
        }

        private static void TryOpen(Shop shop)
        {
            if (shop == null || !shop.ChestIsReady || !shop.CanAffordChest)
            {
                return;
            }

            ShopItem item = _shopItemField.GetValue(shop) as ShopItem;
            if (item == null)
            {
                return;
            }

            if (_waitingField != null && (bool)_waitingField.GetValue(item))
            {
                return;
            }

            item.Buy();
            SessionStats.Chests++;
            AutoCraftModule.NotifyInventoryChanged();
        }
    }
}
