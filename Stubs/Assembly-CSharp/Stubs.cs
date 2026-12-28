using System;
using System.Collections;
using System.Collections.Generic;
using BongoCat;
using BongoCat.Emotes;
using BongoCat.Steam.Exchanges;
using BongoCat.SteamJsonParser;
using Heathen.SteamworksIntegration;
using UnityEngine;

public class EmoteDonut : MonoBehaviour
{
    public static EmoteDonut Instance;
}

public class EmoteDonutEntry : MonoBehaviour
{
    public SteamItemRuntime SteamItem;
    public void SpawnEmoteParticle() { }
}

public class EmoteSpawner : MonoBehaviour
{
    public EmoteBehaviorOverride GetBehaviorOverride(int id) => EmoteBehaviorOverride.None;
}

namespace Steam.Exchanges
{
    public class ExchangeSlot : MonoBehaviour { }
}

namespace BongoCat.Emotes
{
    public enum EmoteBehaviorOverride
    {
        None = 0,
        Rocket = 1,
        AfkTimer = 2,
        PetHearts = 3,
        FlyingGift = 4,
        Snowball = 5
    }
}

namespace BongoCat.Steam.Exchanges
{
    public enum ExchangeGroup
    {
        None = 0,
        Cosmetics = 1,
        Emotes = 2
    }

    public class ExchangeTransaction : MonoBehaviour
    {
        public IEnumerator Run(List<SteamItemRuntime> items, int iterations) => null;
    }
}

namespace BongoCat.SteamJsonParser
{
    public enum QualityCategory
    {
        Common = 0,
        Uncommon = 1,
        Rare = 2,
        Epic = 3,
        Legendary = 4,
        Special = 5,
        Unique = 6
    }
}

namespace BongoCat.OSSpecific
{
    public class GlobalKeyHook : MonoBehaviour
    {
        public static GlobalKeyHook Instance;
        public Action<int> OnKeyPressed;
    }

    public class TransparentWindow : MonoBehaviour
    {
        public static bool ForceInteractive;
        public static Vector2 MousePosition => default;
    }
}

namespace BongoCat
{
    public class OnDemandRenderHelper : MonoBehaviour
    {
        public static OnDemandRenderHelper Instance;
        public void ToggleRenderDemand(bool resume) { }
    }

    public class Shop : MonoBehaviour
    {
        public static Shop NormalShop;
        public static Shop EmoteShop;
        public bool ChestIsReady;
        public bool CanAffordChest => false;
    }

    public class ShopItem : MonoBehaviour
    {
        public void Buy() { }
    }

    public class SteamItemRuntime
    {
        public int Id => 0;
        public bool IsConsumable => false;
        public ExchangeGroup ExchangeGroup;
        public QualityCategory QualityCategory;
        public ItemData RuntimeData;
        public long CurrentlyInExchangeSlot;
    }

    public class CatInventory : MonoBehaviour
    {
        public static CatInventory Instance;
        public bool IsInitialized;
        public bool FetchingItems;
        public List<SteamItemRuntime> Items;
        public void UpdateVisuals() { }
    }

    public class ItemExchange : MonoBehaviour
    {
        public static ItemExchange Instance;
        public bool IsVisible { get; set; }
        public bool HasItemsSlotted => false;
        public ExchangeGroup CurrentTabGroup => ExchangeGroup.None;
        public void SlotDuplicatesOfQuality(int quality) { }
        public void UpdateInteractable() { }
        public void TryExchange() { }
    }
}

