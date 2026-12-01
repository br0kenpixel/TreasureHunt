using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ARQuest
{
    /// <summary>
    /// Base class for anything the player can interact with in the AR world.
    /// Every enabled Interactable registers itself in a global list, so the
    /// PlayerInteractor can find the nearest one without any scene searching.
    /// </summary>
    public abstract class Interactable : MonoBehaviour
    {
        static readonly List<Interactable> s_Active = new();

        /// <summary>All currently enabled interactables.</summary>
        public static IReadOnlyList<Interactable> Active => s_Active;

        [Tooltip("How close (in meters, measured along the ground) the player must be to interact.")]
        [SerializeField, Min(0.1f)] float m_InteractionDistance = 1.5f;

        [Tooltip("Called after a successful interaction (sounds, particles, analytics...).")]
        [SerializeField] UnityEvent m_OnInteracted = new();

        public float InteractionDistance
        {
            get => m_InteractionDistance;
            set => m_InteractionDistance = Mathf.Max(0.1f, value);
        }

        public UnityEvent OnInteracted => m_OnInteracted;

        /// <summary>False once the item can no longer be used (picked up, chest already opened...).</summary>
        public virtual bool IsAvailable => isActiveAndEnabled;

        /// <summary>Text on the interact button, e.g. "Pick up Key".</summary>
        public abstract string Prompt { get; }

        /// <summary>Optional toast shown after a successful interaction.</summary>
        public virtual string SuccessMessage => null;

        /// <summary>
        /// Return false (with a reason) if the player is in range but not allowed to interact.
        /// The button is then shown grayed out, and pressing it shows the reason.
        /// </summary>
        public virtual bool CanInteract(out string blockedReason)
        {
            blockedReason = null;
            return true;
        }

        public abstract void Interact();

        /// <summary>Distance on the ground plane (ignores how high the phone is held).</summary>
        public float HorizontalDistanceTo(Vector3 worldPosition)
        {
            var delta = transform.position - worldPosition;
            delta.y = 0f;
            return delta.magnitude;
        }

        /// <summary>Center of the item's visuals (used for tap detection on screen).</summary>
        public Vector3 VisualCenter =>
            SpawnUtility.TryGetBounds(gameObject, out var bounds) ? bounds.center : transform.position;

        protected void RaiseInteracted() => m_OnInteracted?.Invoke();

        protected virtual void OnEnable()
        {
            if (!s_Active.Contains(this))
                s_Active.Add(this);
        }

        protected virtual void OnDisable() => s_Active.Remove(this);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_Active.Clear();

        protected virtual void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0f, 1f, 1f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, m_InteractionDistance);
        }
    }
}
