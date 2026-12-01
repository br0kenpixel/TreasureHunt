using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace ARQuest
{
    [Serializable]
    public class InventorySlot
    {
        public ItemDefinition item;
        public int count;

        public InventorySlot(ItemDefinition item, int count)
        {
            this.item = item;
            this.count = count;
        }
    }

    /// <summary>
    /// Global inventory. It is a static class, so its contents survive scene loads
    /// for the whole app session: any scene can read it with Inventory.GetCount("gem"),
    /// Inventory.Slots, etc.
    /// </summary>
    public static class Inventory
    {
        static readonly List<InventorySlot> s_Slots = new();

        /// <summary>Raised whenever items are added, removed or cleared.</summary>
        public static event Action Changed;

        /// <summary>All slots, in the order they were added.</summary>
        public static IReadOnlyList<InventorySlot> Slots => s_Slots;

        // Makes the inventory start empty on every Play, even with
        // "Enter Play Mode Options > Reload Domain" turned off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            s_Slots.Clear();
            Changed = null;
        }

        public static void Add(ItemDefinition item, int amount = 1)
        {
            if (item == null || amount <= 0)
                return;

            if (item.stackable)
            {
                var slot = FindSlot(item.Id);
                if (slot != null)
                    slot.count += amount;
                else
                    s_Slots.Add(new InventorySlot(item, amount));
            }
            else
            {
                for (int i = 0; i < amount; i++)
                    s_Slots.Add(new InventorySlot(item, 1));
            }

            Changed?.Invoke();
        }

        /// <summary>Removes the given amount. Returns false (and removes nothing) if there aren't enough.</summary>
        public static bool Remove(string id, int amount = 1)
        {
            if (amount <= 0 || GetCount(id) < amount)
                return false;

            for (int i = s_Slots.Count - 1; i >= 0 && amount > 0; i--)
            {
                var slot = s_Slots[i];
                if (slot.item.Id != id)
                    continue;

                int take = Mathf.Min(slot.count, amount);
                slot.count -= take;
                amount -= take;
                if (slot.count <= 0)
                    s_Slots.RemoveAt(i);
            }

            Changed?.Invoke();
            return true;
        }

        public static bool Remove(ItemDefinition item, int amount = 1) =>
            item != null && Remove(item.Id, amount);

        public static int GetCount(string id)
        {
            int total = 0;
            foreach (var slot in s_Slots)
                if (slot.item != null && slot.item.Id == id)
                    total += slot.count;
            return total;
        }

        public static int GetCount(ItemDefinition item) => item == null ? 0 : GetCount(item.Id);

        public static bool Has(string id, int amount = 1) => GetCount(id) >= amount;

        public static bool Has(ItemDefinition item, int amount = 1) => GetCount(item) >= amount;

        public static void Clear()
        {
            s_Slots.Clear();
            Changed?.Invoke();
        }

        /// <summary>Readable summary, handy for Debug.Log.</summary>
        public static string Describe()
        {
            if (s_Slots.Count == 0)
                return "(empty)";

            var sb = new StringBuilder();
            foreach (var slot in s_Slots)
                sb.Append(slot.item.DisplayName).Append(" x").Append(slot.count).Append('\n');
            return sb.ToString().TrimEnd();
        }

        static InventorySlot FindSlot(string id) => s_Slots.Find(s => s.item != null && s.item.Id == id);
    }
}
