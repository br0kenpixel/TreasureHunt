using System.Collections;
using UnityEngine;

namespace ARQuest
{
    [RequireComponent(typeof(ItemSpawner))]
    public class ARSceneController : MonoBehaviour
    {
        [SerializeField] private InteractionUI interactionUI;
        [SerializeField, Min(0f)] private float maxWaitForFloor = 20f;
        [SerializeField] private GameObject testChestPrefab;
        [SerializeField, Min(0.3f)] private float testChestDistance = 2f;
        [SerializeField] private ItemDefinition testKey;
        public bool Test = true;

    private IEnumerator Start()
    {
        ARSpawnRequest request = ARSpawnRequest.Take();

        if (request == null && (!Test || testChestPrefab == null))
            yield break;

        ItemSpawner spawner = GetComponent<ItemSpawner>();
        float distance = request?.Distance ?? testChestDistance;
        float angle = request?.Angle ?? 0f;
        float deadline = Time.realtimeSinceStartup + maxWaitForFloor;

        if (interactionUI)
            interactionUI.ShowMessage("Pomaly oskenuj podlahu pred sebou", 0f);

        while (!spawner.HasDetectedGroundAt(distance, angle))
        {
            if (Time.realtimeSinceStartup >= deadline)
            {
                if (interactionUI)
                    interactionUI.ShowMessage("Miesto na položenie sa nenašlo.", 3f);

                yield break;
            }

            yield return null;
        }

        if (interactionUI)
            interactionUI.HideMessage();

        if (request == null)
        {
            spawner.SpawnChest(testChestPrefab, distance, angle);

            if (testKey != null)
                spawner.SpawnPickup(testKey, 1f, -20f);

            yield break;
        }

        if (request.Key != null)
            spawner.SpawnPickup(request.Key, distance, angle);
        else
            spawner.SpawnChest(request.ChestPrefab, distance, angle);
    }
    }
}