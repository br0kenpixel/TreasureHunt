using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ARQuest
{
    /// <summary>
    /// Finds the nearest interactable item within its interaction distance, drives the
    /// bottom-of-screen button, and also lets the player tap items directly.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("References (auto-found if empty)")]
        [SerializeField] Camera m_Camera;
        [SerializeField] InteractionUI m_UI;

        [Header("Tap to interact")]
        [SerializeField] bool m_AllowTap = true;
        [SerializeField] LayerMask m_TapLayers = ~0;
        [SerializeField] float m_MaxTapRayDistance = 50f;
        [Tooltip("If a tap misses the item's collider, still count it when it lands within this radius " +
                 "of the item on screen (density-independent pixels). Makes small items easy to tap.")]
        [SerializeField] float m_TapScreenRadius = 60f;
        [Tooltip("A press that moves further than this (dp) is a drag, not a tap.")]
        [SerializeField] float m_MaxTapMovement = 20f;
        [Tooltip("{0} is replaced with the distance in meters.")]
        [SerializeField] string m_TooFarMessage = "Get closer to interact ({0:0.0} m away)";

        static readonly List<RaycastResult> s_UIHits = new();

        Interactable m_Current;
        Vector2 m_PressPosition;
        bool m_Pressing;

        /// <summary>The item currently in range (or null).</summary>
        public Interactable Current => m_Current;

        static float DpScale => Screen.dpi > 0f ? Screen.dpi / 160f : 1f;

        void Awake()
        {
            if (!m_Camera) m_Camera = Camera.main;
            if (!m_UI) m_UI = FindAnyObjectByType<InteractionUI>();
        }

        void OnEnable()
        {
            if (m_UI) m_UI.InteractClicked += OnInteractButton;
        }

        void OnDisable()
        {
            if (m_UI) m_UI.InteractClicked -= OnInteractButton;
        }

        void Update()
        {
            if (!m_Camera)
                return;

            m_Current = FindNearestInRange(m_Camera.transform.position);

            if (m_UI)
            {
                if (m_Current)
                    m_UI.ShowPrompt(m_Current.Prompt, m_Current.CanInteract(out _));
                else
                    m_UI.HidePrompt();
            }

            if (m_AllowTap && TryGetTap(out var tapPosition))
                HandleTap(tapPosition);
        }

        /// <summary>Interact with a target, or show why it isn't possible.</summary>
        public void TryInteract(Interactable target)
        {
            if (!target || !target.IsAvailable)
                return;

            if (!target.CanInteract(out var reason))
            {
                if (m_UI && !string.IsNullOrEmpty(reason))
                    m_UI.ShowMessage(reason);
                return;
            }

            target.Interact();

            var success = target.SuccessMessage;
            if (m_UI && !string.IsNullOrEmpty(success))
                m_UI.ShowMessage(success);
        }

        void OnInteractButton() => TryInteract(m_Current);

        static Interactable FindNearestInRange(Vector3 playerPosition)
        {
            Interactable best = null;
            float bestDistance = float.MaxValue;

            var all = Interactable.Active;
            for (int i = 0; i < all.Count; i++)
            {
                var candidate = all[i];
                if (!candidate || !candidate.IsAvailable)
                    continue;

                float d = candidate.HorizontalDistanceTo(playerPosition);
                if (d <= candidate.InteractionDistance && d < bestDistance)
                {
                    best = candidate;
                    bestDistance = d;
                }
            }

            return best;
        }

        void HandleTap(Vector2 screenPosition)
        {
            if (IsOverUI(screenPosition))
                return;

            var target = FindTappedItem(screenPosition);
            if (!target)
                return;

            float distance = target.HorizontalDistanceTo(m_Camera.transform.position);
            if (distance > target.InteractionDistance)
            {
                if (m_UI)
                    m_UI.ShowMessage(string.Format(m_TooFarMessage, distance));
                return;
            }

            TryInteract(target);
        }

        Interactable FindTappedItem(Vector2 screenPosition)
        {
            // 1) Physics raycast against the items' colliders (skipping AR planes etc.).
            var ray = m_Camera.ScreenPointToRay(screenPosition);
            var hits = Physics.RaycastAll(ray, m_MaxTapRayDistance, m_TapLayers, QueryTriggerInteraction.Collide);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var hit in hits)
            {
                var interactable = hit.collider.GetComponentInParent<Interactable>();
                if (interactable && interactable.IsAvailable)
                    return interactable;
            }

            // 2) Fallback: nearest item on screen within a finger-sized radius.
            float radius = m_TapScreenRadius * DpScale;
            float bestSqr = radius * radius;
            Interactable best = null;

            var all = Interactable.Active;
            for (int i = 0; i < all.Count; i++)
            {
                var candidate = all[i];
                if (!candidate || !candidate.IsAvailable)
                    continue;

                var sp = m_Camera.WorldToScreenPoint(candidate.VisualCenter);
                if (sp.z <= 0f)
                    continue; // behind the camera

                float sqr = ((Vector2)sp - screenPosition).sqrMagnitude;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = candidate;
                }
            }

            return best;
        }

        bool TryGetTap(out Vector2 position)
        {
            position = default;
#if ENABLE_INPUT_SYSTEM
            var pointer = Pointer.current; // touchscreen on device, mouse in the Editor
            if (pointer == null)
                return false;

            if (pointer.press.wasPressedThisFrame)
            {
                m_Pressing = true;
                m_PressPosition = pointer.position.ReadValue();
            }

            if (m_Pressing && pointer.press.wasReleasedThisFrame)
            {
                m_Pressing = false;
                position = pointer.position.ReadValue();
                return Vector2.Distance(position, m_PressPosition) <= m_MaxTapMovement * DpScale;
            }
            return false;
#else
            if (Input.GetMouseButtonDown(0))
            {
                m_Pressing = true;
                m_PressPosition = Input.mousePosition;
            }

            if (m_Pressing && Input.GetMouseButtonUp(0))
            {
                m_Pressing = false;
                position = Input.mousePosition;
                return Vector2.Distance(position, m_PressPosition) <= m_MaxTapMovement * DpScale;
            }
            return false;
#endif
        }

        /// <summary>True if the screen point is over a UI element (so taps on buttons don't hit items).</summary>
        static bool IsOverUI(Vector2 screenPosition)
        {
            var eventSystem = EventSystem.current;
            if (!eventSystem)
                return false;

            var data = new PointerEventData(eventSystem) { position = screenPosition };
            s_UIHits.Clear();
            eventSystem.RaycastAll(data, s_UIHits);

            // Only count UI (RectTransform) hits, not 3D objects found by a PhysicsRaycaster.
            foreach (var hit in s_UIHits)
                if (hit.gameObject && hit.gameObject.transform is RectTransform)
                    return true;

            return false;
        }
    }
}
