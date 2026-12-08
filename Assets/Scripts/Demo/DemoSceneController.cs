using System.Collections;
using UnityEngine;

namespace ARQuest
{
    /// <summary>
    /// Demo flow: waits until AR finds the floor, then spawns the key and the chest
    /// separately at their configured distances. The Spawn methods are public, so you can
    /// also call them from UI buttons or from the component's context menu (⋮) in Play mode.
    /// </summary>
    public class DemoSceneController : MonoBehaviour
    {
        [Header("References (auto-found if empty)")]
        [SerializeField] ItemSpawner m_Spawner;
        [SerializeField] InteractionUI m_UI;

        [Header("Key")]
        [SerializeField] ItemDefinition m_KeyItem;
        [Tooltip("Meters from the player, measured along the ground.")]
        [SerializeField, Min(0.3f)] float m_KeyDistance = 2f;
        [Tooltip("0 = straight ahead, + = right, - = left (degrees).")]
        [SerializeField, Range(-180f, 180f)] float m_KeyAngle = -25f;
        [Tooltip("How close the player must get to pick it up. 0 = keep the prefab's value.")]
        [SerializeField, Min(0f)] float m_KeyInteractionDistance = 1.2f;

        [Header("Chest")]
        [SerializeField] GameObject m_ChestPrefab;
        [SerializeField, Min(0.3f)] float m_ChestDistance = 4f;
        [SerializeField, Range(-180f, 180f)] float m_ChestAngle = 25f;
        [SerializeField, Min(0f)] float m_ChestInteractionDistance = 1.5f;

        [Header("Startup")]
        [SerializeField] bool m_SpawnOnStart = true;
        [Tooltip("Seconds to wait for a floor plane before spawning anyway (using an estimated floor).")]
        [SerializeField] float m_MaxWaitForFloor = 20f;
        [SerializeField] float m_DelayBetweenSpawns = 0.5f;
        [SerializeField] string m_ScanMessage = "Slowly move your phone to scan the floor";
        [Tooltip("Empty the inventory when this scene starts. Leave off if you come back here from another scene.")]
        [SerializeField] bool m_ClearInventoryOnStart;

        void Awake()
        {
            if (!m_Spawner) m_Spawner = FindAnyObjectByType<ItemSpawner>();
            if (!m_UI) m_UI = FindAnyObjectByType<InteractionUI>();
        }

        IEnumerator Start()
        {
            if (m_ClearInventoryOnStart)
                Inventory.Clear();

            if (!m_SpawnOnStart || !m_Spawner)
                yield break;

            yield return WaitForFloor();

            SpawnKey();
            yield return new WaitForSeconds(m_DelayBetweenSpawns);
            SpawnChest();
        }

        [ContextMenu("Spawn Key")]
        public void SpawnKey()
        {
            if (!m_Spawner) return;
            var key = m_Spawner.SpawnPickup(m_KeyItem, m_KeyDistance, m_KeyAngle);
            if (key && m_KeyInteractionDistance > 0f)
                key.InteractionDistance = m_KeyInteractionDistance;
        }

        [ContextMenu("Spawn Chest")]
        public void SpawnChest()
        {
            if (!m_Spawner) return;
            var chest = m_Spawner.SpawnChest(m_ChestPrefab, m_ChestDistance, m_ChestAngle);
            if (chest && m_ChestInteractionDistance > 0f)
                chest.InteractionDistance = m_ChestInteractionDistance;
        }

        [ContextMenu("Log Inventory")]
        public void LogInventory() => Debug.Log($"Inventory:\n{Inventory.Describe()}");

        IEnumerator WaitForFloor()
        {
            if (m_Spawner.HasGroundPlane)
                yield break;

            if (m_UI) m_UI.ShowMessage(m_ScanMessage, 0f);

            float waited = 0f;
            while (!m_Spawner.HasGroundPlane && waited < m_MaxWaitForFloor)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            // Give the plane a moment to settle its height.
            yield return new WaitForSeconds(0.5f);

            if (m_UI) m_UI.HideMessage();
        }
    }
}
