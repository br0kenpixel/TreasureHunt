using UnityEngine;

namespace ARQuest
{
    /// <summary>
    /// Describes one kind of item (Key, Gem, ...). Create via
    /// Assets > Create > AR Quest > Item Definition.
    /// </summary>
    [CreateAssetMenu(menuName = "AR Quest/Item Definition", fileName = "NewItem")]
    public class ItemDefinition : ScriptableObject
    {
        [Tooltip("Unique id used for lookups, e.g. \"key\" or \"gem\". If empty, the asset name is used.")]
        public string id;

        [Tooltip("Name shown in the UI (\"Pick up <name>\").")]
        public string displayName;

        [Tooltip("Optional icon for inventory UI.")]
        public Sprite icon;

        [Tooltip("Prefab shown in the AR world when this item lies on the ground. " +
                 "If empty, a small placeholder cube is spawned.")]
        public GameObject worldPrefab;

        [Tooltip("Stackable items share one inventory slot with a count (Gem x5). " +
                 "Non-stackable items take one slot each.")]
        public bool stackable = true;

        /// <summary>The id used by the inventory (falls back to the asset name).</summary>
        public string Id => string.IsNullOrWhiteSpace(id) ? name : id;

        /// <summary>The name shown to the player (falls back to the asset name).</summary>
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
    }
}
