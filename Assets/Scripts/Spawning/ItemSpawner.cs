using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARQuest
{
    /// <summary>
    /// The object controller: spawns items in AR at a given distance and angle from the player,
    /// snapped onto the detected floor, facing the player and pinned with an AR anchor so they
    /// stay in place while the player walks around.
    ///
    /// Typical calls:
    ///   spawner.SpawnPickup(keyDefinition, 3f);          // key 3 m straight ahead
    ///   spawner.SpawnObject(chestPrefab, 5f, 30f);       // chest 5 m away, 30° to the right
    /// </summary>
    public class ItemSpawner : MonoBehaviour
    {
        [Header("References (auto-found if empty)")]
        [SerializeField] Camera m_Camera;
        [SerializeField] XROrigin m_Origin;
        [SerializeField] ARRaycastManager m_RaycastManager;
        [SerializeField] ARPlaneManager m_PlaneManager;
        [Tooltip("Needed for anchors. Add an ARAnchorManager to the XR Origin.")]
        [SerializeField] ARAnchorManager m_AnchorManager;

        [Header("Placement")]
        [Tooltip("Pin every spawned item to an ARAnchor so it doesn't drift.")]
        [SerializeField] bool m_UseAnchors = true;
        [Tooltip("Turn each item's front (+Z) towards the player.")]
        [SerializeField] bool m_FacePlayer = true;
        [Tooltip("A horizontal plane counts as 'floor' only if it is at least this far below the phone.")]
        [SerializeField, Min(0f)] float m_MinDistanceBelowCamera = 0.3f;
        [Tooltip("If no floor plane is found, assume the floor is this far below the phone.")]
        [SerializeField, Min(0.3f)] float m_FallbackCameraHeight = 1.4f;

        [Header("Placeholder (items without a world prefab)")]
        [SerializeField, Min(0.01f)] float m_PlaceholderSize = 0.15f;

        static readonly List<ARRaycastHit> s_Hits = new();

        public Camera PlayerCamera => m_Camera;

        /// <summary>True once AR has detected at least one floor-like horizontal plane.</summary>
        public bool HasGroundPlane
        {
            get
            {
                if (!m_PlaneManager || !m_Camera)
                    return false;

                float cameraY = m_Camera.transform.position.y;
                foreach (var plane in m_PlaneManager.trackables)
                    if (IsGround(plane, cameraY))
                        return true;

                return false;
            }
        }

        void Awake()
        {
            if (!m_Origin) m_Origin = FindAnyObjectByType<XROrigin>();
            if (!m_Camera) m_Camera = m_Origin && m_Origin.Camera ? m_Origin.Camera : Camera.main;
            if (!m_RaycastManager) m_RaycastManager = FindAnyObjectByType<ARRaycastManager>();
            if (!m_PlaneManager) m_PlaneManager = FindAnyObjectByType<ARPlaneManager>();
            if (!m_AnchorManager) m_AnchorManager = FindAnyObjectByType<ARAnchorManager>();

            if (m_UseAnchors && !m_AnchorManager)
                Debug.LogWarning($"{nameof(ItemSpawner)}: no ARAnchorManager in the scene, items will not be anchored. " +
                                 "Add an ARAnchorManager component to the XR Origin.", this);
        }

        // ---------------------------------------------------------------- public API

        /// <summary>
        /// Spawns any prefab on the floor at 'distance' meters from the player.
        /// angleDegrees: 0 = straight ahead, positive = to the right, negative = to the left.
        /// </summary>
        public GameObject SpawnObject(GameObject prefab, float distance, float angleDegrees = 0f)
        {
            if (!prefab)
            {
                Debug.LogWarning($"{nameof(ItemSpawner)}: prefab is null.", this);
                return null;
            }

            return SpawnObjectAt(prefab, GetSpawnPose(distance, angleDegrees));
        }

        /// <summary>Spawns a prefab with its bottom resting at the given ground pose.</summary>
        public GameObject SpawnObjectAt(GameObject prefab, Pose groundPose)
        {
            var anchor = CreateAnchor(groundPose);
            var go = prefab
                ? Instantiate(prefab, groundPose.position, groundPose.rotation, anchor)
                : SpawnUtility.CreatePlaceholder("Item", groundPose.position, groundPose.rotation, anchor, m_PlaceholderSize);

            SpawnUtility.PlaceOnGround(go, groundPose.position.y);
            SpawnUtility.EnsureCollider(go);
            return go;
        }

        /// <summary>Spawns a pickable inventory item (e.g. the Key) at a distance from the player.</summary>
        public PickupItem SpawnPickup(ItemDefinition item, float distance, float angleDegrees = 0f, int amount = 1)
        {
            if (!item)
            {
                Debug.LogWarning($"{nameof(ItemSpawner)}: item definition is null.", this);
                return null;
            }

            var pose = GetSpawnPose(distance, angleDegrees);
            var anchor = CreateAnchor(pose);
            return SpawnUtility.SpawnPickupAt(item, amount, pose.position, pose.rotation, anchor, m_PlaceholderSize);
        }

        /// <summary>Spawns a chest prefab (must have a ChestItem component on its root).</summary>
        public ChestItem SpawnChest(GameObject chestPrefab, float distance, float angleDegrees = 0f)
        {
            var go = SpawnObject(chestPrefab, distance, angleDegrees);
            if (!go)
                return null;

            if (!go.TryGetComponent(out ChestItem chest))
                Debug.LogError($"{nameof(ItemSpawner)}: '{chestPrefab.name}' has no ChestItem component on its root.", go);

            return chest;
        }

        /// <summary>
        /// Computes a point on the floor 'distance' meters from the player (measured along the ground),
        /// rotated so the object faces the player.
        /// </summary>
        public Pose GetSpawnPose(float distance, float angleDegrees = 0f)
        {
            var cam = m_Camera.transform;

            // Direction the player is looking, flattened onto the ground.
            var forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.001f) // phone pointing straight down/up
                forward = Vector3.ProjectOnPlane(cam.up, Vector3.up);
            forward.Normalize();

            var direction = Quaternion.AngleAxis(angleDegrees, Vector3.up) * forward;
            var point = cam.position + direction * distance;
            point.y = FindGroundHeight(point, cam.position.y);

            var facing = m_FacePlayer ? -direction : direction;
            return new Pose(point, Quaternion.LookRotation(facing, Vector3.up));
        }

        // ---------------------------------------------------------------- internals
        public bool HasDetectedGroundAt(float distance, float angleDegrees = 0f)
        {
            if (!m_Camera || !m_RaycastManager)
                return false;

            float cameraY = m_Camera.transform.position.y;
            Vector3 point = GetSpawnPose(distance, angleDegrees).position;
            Vector3 origin = new Vector3(point.x, cameraY + 0.5f, point.z);

            if (!m_RaycastManager.Raycast(
                    new Ray(origin, Vector3.down),
                    s_Hits,
                    TrackableType.PlaneWithinPolygon))
            {
                return false;
            }

            foreach (var hit in s_Hits)
            {
                if (IsGround(hit.trackable as ARPlane, cameraY))
                    return true;
            }

            return false;
        }
        
        float FindGroundHeight(Vector3 point, float cameraY)
        {
            if (m_RaycastManager)
            {
                var ray = new Ray(new Vector3(point.x, cameraY + 0.5f, point.z), Vector3.down);

                // 1) A real detected surface exactly at that spot (hits are sorted nearest first).
                if (m_RaycastManager.Raycast(ray, s_Hits, TrackableType.PlaneWithinPolygon))
                {
                    foreach (var hit in s_Hits)
                        if (IsGround(hit.trackable as ARPlane, cameraY))
                            return hit.pose.position.y;
                }

                // 2) That spot hasn't been scanned yet: extend the floor plane infinitely.
                //    Use the LOWEST plane so an extended table top doesn't win.
                if (m_RaycastManager.Raycast(ray, s_Hits, TrackableType.PlaneWithinInfinity))
                {
                    float lowest = float.MaxValue;
                    foreach (var hit in s_Hits)
                        if (IsGround(hit.trackable as ARPlane, cameraY))
                            lowest = Mathf.Min(lowest, hit.pose.position.y);

                    if (lowest < float.MaxValue)
                        return lowest;
                }
            }

            // 3) No plane at all: estimate the floor from the phone's height.
            return cameraY - m_FallbackCameraHeight;
        }

        bool IsGround(ARPlane plane, float cameraY) =>
            plane != null &&
            plane.alignment == PlaneAlignment.HorizontalUp &&
            plane.transform.position.y < cameraY - m_MinDistanceBelowCamera;

        Transform CreateAnchor(Pose pose)
        {
            var go = new GameObject(SpawnUtility.AnchorObjectName);

            if (m_Origin && m_Origin.TrackablesParent)
                go.transform.SetParent(m_Origin.TrackablesParent, false);

            go.transform.SetPositionAndRotation(pose.position, pose.rotation);

            if (m_UseAnchors && m_AnchorManager && m_AnchorManager.enabled)
                go.AddComponent<ARAnchor>();

            return go.transform;
        }
    }
}
