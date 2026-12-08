using UnityEngine;

namespace ARQuest
{
    public class InventoryTestSetup : MonoBehaviour
    {
        [SerializeField] private bool fillTestInventory;

        private static bool applied;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetTestSetup()
        {
            applied = false;
        }

        private void Start()
        {
            if (!fillTestInventory || applied)
                return;

            applied = true;

            PlayerStats.AddItem(PlayerStats.RedKey);
            PlayerStats.AddItem(PlayerStats.BlueKey);
            PlayerStats.AddItem(PlayerStats.FreezeBoost);

            PlayerStats.AddTreasure();
            PlayerStats.AddTreasure();
            PlayerStats.AddTreasure();
        }
    }
}