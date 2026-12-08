using UnityEngine;
using UnityEngine.SceneManagement;

namespace ARQuest
{
    public sealed class ARSpawnRequest
    {
        private static ARSpawnRequest pending;

        public ItemDefinition Key { get; private set; }
        public GameObject ChestPrefab { get; private set; }
        public float Distance { get; private set; }
        public float Angle { get; private set; }

        public static void OpenForKey(
            ItemDefinition key, float distance = 2f, float angle = 0f)
        {
            if (key == null)
            {
                Debug.LogError("Priraď ItemDefinition pre kľúč.");
                return;
            }

            pending = new ARSpawnRequest
            {
                Key = key,
                Distance = distance,
                Angle = angle
            };

            SceneManager.LoadScene("ARDemo");
        }

        public static void OpenForChest(
            GameObject chestPrefab, float distance = 4f, float angle = 0f)
        {
            if (chestPrefab == null || !chestPrefab.TryGetComponent<ChestItem>(out _))
            {
                Debug.LogError("Priraď prefab s komponentom ChestItem na koreni.");
                return;
            }

            pending = new ARSpawnRequest
            {
                ChestPrefab = chestPrefab,
                Distance = distance,
                Angle = angle
            };

            SceneManager.LoadScene("ARDemo");
        }

        public static ARSpawnRequest Take()
        {
            ARSpawnRequest request = pending;
            pending = null;
            return request;
        }
    }
}