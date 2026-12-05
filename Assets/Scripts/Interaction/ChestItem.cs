using System.Collections;
using UnityEngine;

namespace ARQuest
{
    /// <summary>
    /// A chest that can only be opened if the player has the required key.
    /// When opened it plays an animation and spawns a reward PickupItem in front of it.
    /// Put this on the ROOT of your chest prefab. The prefab's front should face +Z
    /// (blue arrow): the spawner turns +Z towards the player.
    /// </summary>
    public class ChestItem : Interactable
    {
        [Header("Lock")]
        [Tooltip("Item needed to open the chest. Leave empty for an unlocked chest.")]
        [SerializeField] ItemDefinition m_RequiredKey;
        [Tooltip("Remove the key from the inventory when the chest is opened.")]
        [SerializeField] bool m_ConsumeKey = true;
        [SerializeField] string m_Prompt = "Open chest";
        [SerializeField] string m_LockedMessage = "You need a key to open that";
        [SerializeField] string m_OpenedMessage = "Chest opened!";

        [Header("Reward")]
        [SerializeField] ItemDefinition m_Reward;
        [SerializeField, Min(1)] int m_RewardAmount = 1;
        [Tooltip("Where the reward appears relative to the chest (meters, chest space, +Z = front).")]
        [SerializeField] Vector3 m_RewardOffset = new(0f, 0f, 0.5f);
        [SerializeField] float m_RewardDelay = 0.15f;

        [Header("Opening animation")]
        [Tooltip("Optional Animator with an 'Open' trigger. If empty, the Lid transform is rotated instead.")]
        [SerializeField] Animator m_Animator;
        [SerializeField] string m_OpenTrigger = "Open";
        [Tooltip("The lid's pivot object. Place its origin on the hinge.")]
        [SerializeField] Transform m_Lid;
        [Tooltip("Rotation added to the lid when open (local euler angles).")]
        [SerializeField] Vector3 m_LidOpenRotation = new(-110f, 0f, 0f);
        [SerializeField] float m_OpenDuration = 0.6f;

        bool m_Opened;
        float m_GroundOffset;

        public bool IsOpened => m_Opened;
        public bool IsLocked => m_RequiredKey && !Inventory.Has(m_RequiredKey);

        public override bool IsAvailable => base.IsAvailable && !m_Opened;
        public override string Prompt => m_Prompt;
        public override string SuccessMessage => m_OpenedMessage;

        void Start()
        {
            // Remember where the ground is relative to the chest's pivot,
            // so the reward lands on the same floor even if the anchor shifts later.
            m_GroundOffset = SpawnUtility.TryGetBounds(gameObject, out var b)
                ? b.min.y - transform.position.y
                : 0f;
        }

        public override bool CanInteract(out string blockedReason)
        {
            if (IsLocked)
            {
                blockedReason = m_LockedMessage;
                return false;
            }

            blockedReason = null;
            return true;
        }

        public override void Interact()
        {
            if (m_Opened || !CanInteract(out _))
                return;

            m_Opened = true;
            if (m_ConsumeKey && m_RequiredKey)
                Inventory.Remove(m_RequiredKey);

            RaiseInteracted();
            StartCoroutine(OpenRoutine());
        }

        IEnumerator OpenRoutine()
        {
            if (m_Animator)
            {
                m_Animator.SetTrigger(m_OpenTrigger);
                yield return new WaitForSeconds(m_OpenDuration);
            }
            else if (m_Lid)
            {
                var closed = m_Lid.localRotation;
                var open = closed * Quaternion.Euler(m_LidOpenRotation);
                for (float t = 0f; t < 1f; t += Time.deltaTime / m_OpenDuration)
                {
                    float eased = 1f - Mathf.Pow(1f - t, 3f);
                    m_Lid.localRotation = Quaternion.Slerp(closed, open, eased);
                    yield return null;
                }
                m_Lid.localRotation = open;
            }

            yield return new WaitForSeconds(m_RewardDelay);
            SpawnReward();
            Destroy(gameObject);
        }

        void SpawnReward()
        {
            GameScore.AddPoint();

            if (!m_Reward)
                return;

            var position = transform.position + transform.rotation * m_RewardOffset;
            position.y = transform.position.y + m_GroundOffset;

            // Parent to the chest's anchor so the reward stays locked to the same spot.
            var pickup = SpawnUtility.SpawnPickupAt(m_Reward, m_RewardAmount, position, transform.rotation, transform.parent);
            if (pickup)
                pickup.PopIn();
        }
    }
}
