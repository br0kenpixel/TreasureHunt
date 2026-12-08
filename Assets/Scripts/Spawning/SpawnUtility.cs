using UnityEngine;

namespace ARQuest
{
    /// <summary>Static helpers shared by the spawner, chest and pickups.</summary>
    public static class SpawnUtility
    {
        /// <summary>Name of the parent object the spawner creates for each spawned item.</summary>
        public const string AnchorObjectName = "Spawn Anchor";

        /// <summary>Combined world-space bounds of all renderers (ignores particles).</summary>
        public static bool TryGetBounds(GameObject go, out Bounds bounds)
        {
            bounds = default;
            bool hasBounds = false;

            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || r is ParticleSystemRenderer)
                    continue;

                if (!hasBounds)
                {
                    bounds = r.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(r.bounds);
                }
            }

            return hasBounds;
        }

        /// <summary>Moves the object up/down so the bottom of its visuals touches groundY.
        /// Works no matter where the model's pivot is.</summary>
        public static void PlaceOnGround(GameObject go, float groundY)
        {
            if (TryGetBounds(go, out var bounds))
                go.transform.position += Vector3.up * (groundY - bounds.min.y);
        }

        /// <summary>Adds colliders if the prefab has none, so the item can be tapped.</summary>
        public static void EnsureCollider(GameObject go)
        {
            if (go.GetComponentInChildren<Collider>())
                return;

            bool added = false;
            foreach (var meshFilter in go.GetComponentsInChildren<MeshFilter>())
            {
                if (!meshFilter.sharedMesh)
                    continue;

                // A BoxCollider added to an object with a mesh auto-fits the mesh bounds.
                meshFilter.gameObject.AddComponent<BoxCollider>();
                added = true;
            }

            if (!added && TryGetBounds(go, out var bounds))
            {
                var sphere = go.AddComponent<SphereCollider>();
                sphere.center = go.transform.InverseTransformPoint(bounds.center);
                sphere.radius = bounds.extents.magnitude / Mathf.Max(0.0001f, go.transform.lossyScale.x);
            }
        }

        /// <summary>Small cube used when an ItemDefinition has no world prefab.</summary>
        public static GameObject CreatePlaceholder(string label, Vector3 position, Quaternion rotation,
            Transform parent, float size = 0.15f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"{label} (placeholder)";
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, rotation);
            go.transform.localScale = Vector3.one * size;
            return go;
        }

        /// <summary>Makes sure the object has a configured PickupItem component.</summary>
        public static PickupItem SetupPickup(GameObject go, ItemDefinition item, int amount)
        {
            if (!go.TryGetComponent(out PickupItem pickup))
                pickup = go.AddComponent<PickupItem>();

            pickup.Setup(item, amount);
            return pickup;
        }

        /// <summary>Spawns a pickup with its bottom resting at groundPosition.</summary>
        public static PickupItem SpawnPickupAt(ItemDefinition item, int amount, Vector3 groundPosition,
            Quaternion rotation, Transform parent = null, float placeholderSize = 0.15f)
        {
            if (!item)
                return null;

            var go = item.worldPrefab
                ? Object.Instantiate(item.worldPrefab, groundPosition, rotation, parent)
                : CreatePlaceholder(item.DisplayName, groundPosition, rotation, parent, placeholderSize);

            PlaceOnGround(go, groundPosition.y);
            EnsureCollider(go);
            return SetupPickup(go, item, amount);
        }

        /// <summary>Destroys a spawned object, and its AR anchor if nothing else uses it.</summary>
        public static void Despawn(GameObject go)
        {
            if (!go)
                return;

            var parent = go.transform.parent;
            Object.Destroy(go);

            // childCount still includes 'go' this frame (Destroy is deferred).
            if (parent && parent.name == AnchorObjectName && parent.childCount <= 1)
                Object.Destroy(parent.gameObject);
        }
    }
}
