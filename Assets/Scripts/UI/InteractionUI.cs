using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ARQuest
{
    /// <summary>
    /// Bottom-of-screen interact button + a short message "toast".
    /// Put it on your Canvas and assign the references.
    /// </summary>
    public class InteractionUI : MonoBehaviour
    {
        [Header("Interact button (bottom of the screen)")]
        [SerializeField] Button m_InteractButton;
        [Tooltip("Auto-found inside the button if empty.")]
        [SerializeField] TMP_Text m_InteractLabel;
        [Tooltip("Multiplied with the button color when the action is not possible (e.g. chest without key).")]
        [SerializeField] Color m_DisabledTint = new(0.6f, 0.6f, 0.6f, 0.8f);

        [Header("Message toast")]
        [Tooltip("CanvasGroup on the message panel (used for fading).")]
        [SerializeField] CanvasGroup m_MessageGroup;
        [SerializeField] TMP_Text m_MessageText;
        [SerializeField] float m_MessageDuration = 2f;
        [SerializeField] float m_FadeDuration = 0.2f;

        /// <summary>Raised when the interact button is pressed (even when grayed out).</summary>
        public event Action InteractClicked;

        Graphic m_ButtonGraphic;
        Color m_ButtonColor = Color.white;
        Color m_LabelColor = Color.white;
        string m_CurrentLabel;
        bool m_CurrentEnabled = true;
        bool m_PromptVisible = true;
        Coroutine m_MessageRoutine;

        void Awake()
        {
            if (m_InteractButton)
            {
                // The button stays clickable while grayed: pressing it shows the "why not" message.
                m_InteractButton.onClick.AddListener(() => InteractClicked?.Invoke());
                m_ButtonGraphic = m_InteractButton.targetGraphic;
                if (m_ButtonGraphic) m_ButtonColor = m_ButtonGraphic.color;
                if (!m_InteractLabel) m_InteractLabel = m_InteractButton.GetComponentInChildren<TMP_Text>(true);
            }

            if (m_InteractLabel) m_LabelColor = m_InteractLabel.color;

            if (m_MessageGroup)
            {
                m_MessageGroup.alpha = 0f;
                m_MessageGroup.blocksRaycasts = false;
                m_MessageGroup.interactable = false;
            }

            HidePrompt();
        }

        public void ShowPrompt(string label, bool canInteract)
        {
            if (!m_InteractButton)
                return;

            if (!m_PromptVisible)
            {
                m_InteractButton.gameObject.SetActive(true);
                m_PromptVisible = true;
            }

            if (label != m_CurrentLabel)
            {
                m_CurrentLabel = label;
                if (m_InteractLabel) m_InteractLabel.text = label;
            }

            if (canInteract != m_CurrentEnabled)
            {
                m_CurrentEnabled = canInteract;
                ApplyTint();
            }
        }

        public void HidePrompt()
        {
            if (!m_InteractButton || !m_PromptVisible)
                return;

            m_InteractButton.gameObject.SetActive(false);
            m_PromptVisible = false;
        }

        /// <summary>
        /// Shows a message. duration &lt; 0 uses the default; duration == 0 keeps it on screen
        /// until HideMessage() or the next ShowMessage().
        /// </summary>
        public void ShowMessage(string text, float duration = -1f)
        {
            if (!m_MessageGroup || !m_MessageText)
            {
                Debug.Log($"[Message] {text}");
                return;
            }

            m_MessageText.text = text;
            if (m_MessageRoutine != null) StopCoroutine(m_MessageRoutine);
            m_MessageRoutine = StartCoroutine(MessageRoutine(duration < 0f ? m_MessageDuration : duration));
        }

        public void HideMessage()
        {
            if (!m_MessageGroup)
                return;

            if (m_MessageRoutine != null) StopCoroutine(m_MessageRoutine);
            m_MessageRoutine = StartCoroutine(Fade(0f));
        }

        void ApplyTint()
        {
            if (m_ButtonGraphic)
                m_ButtonGraphic.color = m_CurrentEnabled ? m_ButtonColor : m_ButtonColor * m_DisabledTint;

            if (m_InteractLabel)
                m_InteractLabel.color = m_CurrentEnabled ? m_LabelColor : m_LabelColor * new Color(1f, 1f, 1f, 0.6f);
        }

        IEnumerator MessageRoutine(float duration)
        {
            yield return Fade(1f);
            if (duration <= 0f)
                yield break;

            yield return new WaitForSeconds(duration);
            yield return Fade(0f);
        }

        IEnumerator Fade(float target)
        {
            float start = m_MessageGroup.alpha;
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / Mathf.Max(0.01f, m_FadeDuration))
            {
                m_MessageGroup.alpha = Mathf.Lerp(start, target, t);
                yield return null;
            }
            m_MessageGroup.alpha = target;
        }
    }
}
