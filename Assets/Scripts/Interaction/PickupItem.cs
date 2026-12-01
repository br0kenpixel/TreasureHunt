using System.Collections;
using UnityEngine;

namespace ARQuest
{
    /// <summary>
    /// An item lying in the world that goes into the Inventory when picked up.
    /// Used for the Key and for the chest's reward. The ItemSpawner adds this
    /// component automatically if the item's prefab doesn't have it.
    /// </summary>
    public class PickupItem : Interactable
    {
        [SerializeField] ItemDefinition m_Item;
        [SerializeField, Min(1)] int m_Amount = 1;

        [Header("Idle animation")]
        [SerializeField] bool m_Animate = true;
        [Tooltip("Extra height above the ground while floating (meters).")]
        [SerializeField] float m_HoverHeight = 0.08f;
        [SerializeField] float m_BobAmplitude = 0.04f;
        [SerializeField] float m_BobSpeed = 2f;
        [SerializeField] float m_SpinSpeed = 60f;

        [Header("Pick-up animation")]
        [SerializeField] float m_PickupDuration = 0.35f;

        Vector3 m_BaseLocalPosition;
        float m_Phase;
        bool m_Initialized;
        bool m_PickedUp;

        public ItemDefinition Item => m_Item;
        public int Amount => m_Amount;

        public void Setup(ItemDefinition item, int amount = 1)
        {
            m_Item = item;
            m_Amount = Mathf.Max(1, amount);
        }

        public override bool IsAvailable => base.IsAvailable && !m_PickedUp && m_Item != null;

        public override string Prompt =>
            m_Amount > 1 ? $"Pick up {ItemName} x{m_Amount}" : $"Pick up {ItemName}";

        public override string SuccessMessage => $"+{m_Amount} {ItemName}";

        string ItemName => m_Item ? m_Item.DisplayName : "item";

        void Start()
        {
            m_BaseLocalPosition = transform.localPosition;
            m_Phase = Random.value * Mathf.PI * 2f;
            m_Initialized = true;
        }

        void Update()
        {
            if (!m_Animate || !m_Initialized || m_PickedUp)
                return;

            // Bob up and down (never below the ground) and spin slowly.
            float bob = Mathf.Sin(Time.time * m_BobSpeed + m_Phase) * m_BobAmplitude;
            transform.localPosition = m_BaseLocalPosition + Vector3.up * (m_HoverHeight + m_BobAmplitude + bob);
            transform.Rotate(0f, m_SpinSpeed * Time.deltaTime, 0f, Space.World);
        }

        public override void Interact()
        {
            if (!IsAvailable)
                return;

            m_PickedUp = true;
            Inventory.Add(m_Item, m_Amount);
            RaiseInteracted();

            StopAllCoroutines();
            StartCoroutine(PickupRoutine());
        }

        /// <summary>Scale-in "pop" used when the item appears (e.g. out of a chest).</summary>
        public void PopIn(float duration = 0.4f)
        {
            if (isActiveAndEnabled)
                StartCoroutine(PopInRoutine(duration));
        }

        IEnumerator PopInRoutine(float duration)
        {
            var targetScale = transform.localScale;
            transform.localScale = Vector3.zero;
            for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
            {
                transform.localScale = targetScale * EaseOutBack(t);
                yield return null;
            }
            transform.localScale = targetScale;
        }

        IEnumerator PickupRoutine()
        {
            var cam = Camera.main ? Camera.main.transform : null;
            var startPos = transform.position;
            var startScale = transform.localScale;

            for (float t = 0f; t < 1f; t += Time.deltaTime / m_PickupDuration)
            {
                // Fly towards the bottom of the screen while shrinking.
                var target = cam ? cam.position + cam.forward * 0.3f - cam.up * 0.15f : startPos + Vector3.up;
                transform.position = Vector3.Lerp(startPos, target, t * t);
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
                yield return null;
            }

            SpawnUtility.Despawn(gameObject);
        }

        static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }
    }
}
