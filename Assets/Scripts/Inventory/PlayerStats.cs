using System.Collections.Generic;
using UnityEngine;

namespace ARQuest
{
    public static class PlayerStats
    {
        public const string RedKey = "red_key";
        public const string BlueKey = "blue_key";
        public const string FreezeBoost = "speed_boost";
        public static event System.Action Changed;
        private static readonly Dictionary<string, int> items = new()
        {
            { RedKey, 0 },
            { BlueKey, 0 },
            { FreezeBoost, 0 }
        };

        public static IReadOnlyDictionary<string, int> Items => items;
        public static int TreasureCount { get; private set; }

        public static void AddItem(string itemId)
        {
            if (items.TryGetValue(itemId, out int count))
            {
                items[itemId] = count + 1;
                Changed?.Invoke();
            }
            else
            {
                Debug.LogWarning($"Neznáme ID predmetu: {itemId}");
            }
        }

        public static bool TryUseItem(string itemId)
        {
            if (!items.TryGetValue(itemId, out int count) || count == 0)
                return false;

            items[itemId] = count - 1;
            Changed?.Invoke();

            return true;
        }

        public static void AddTreasure()
        {
            TreasureCount++;
            Changed?.Invoke();

        }
    }
}