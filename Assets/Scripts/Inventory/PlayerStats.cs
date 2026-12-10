using System.Collections.Generic;
using UnityEngine;

namespace ARQuest
{
    public static class PlayerStats
    {
        public const string RedKey = "red_key";
        public const string BlueKey = "blue_key";
        public const string FreezeBoost = "freeze_boost";
        public const string LuckBoost = "luck_boost";

        public const string Health = "health";

        public static ARItemSelector.ItemType? PendingARItem { get; set; }
        public static event System.Action Changed;
        private static readonly Dictionary<string, int> items = new()
        {
            { RedKey, 0 },
            { BlueKey, 0 },
            { FreezeBoost, 0 },
            { LuckBoost, 0 },
            { Health, 4 },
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
            int luckCount = items[LuckBoost];
            int doubleChancePercent = Mathf.Min(luckCount, 10) * 10;
            int roll = Random.Range(0, 100);

            if (roll < doubleChancePercent)
            {
                TreasureCount += 2;
            }
            else
            {
                TreasureCount += 1;
            }

            Changed?.Invoke();
        }

        public static void RemoveHealth()
        {
            // TryUseItem already raises Changed when a heart is taken.
            TryUseItem(Health);

            var ghost = Object.FindAnyObjectByType<GhostFlyAcrossUI>(FindObjectsInactive.Include);
            if (ghost != null)
                ghost.Play();
        }

        public static int GetHealth()
        {
            return items.TryGetValue(Health, out int health) ? health : 0;
        }
        public static (int,int) GetBoosts()
        {
            return (items.TryGetValue(FreezeBoost, out int freezeboost) ? freezeboost : 0, items.TryGetValue(LuckBoost, out int luckboost) ? luckboost : 0);
        }
    }
}
