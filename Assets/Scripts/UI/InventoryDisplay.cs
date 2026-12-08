using System.Text;
using TMPro;
using UnityEngine;

namespace ARQuest
{
    /// <summary>
    /// Shows the global inventory in a TextMeshPro text and refreshes automatically.
    /// Works in any scene (use it in your second scene to check items carried over).
    /// </summary>
    public class InventoryDisplay : MonoBehaviour
    {
        [Tooltip("Auto-found on this object if empty.")]
        [SerializeField] TMP_Text m_Text;
        [SerializeField] string m_Header = "Inventory";
        [SerializeField] string m_EmptyText = "(empty)";

        readonly StringBuilder m_Builder = new();

        void Awake()
        {
            if (!m_Text) m_Text = GetComponent<TMP_Text>();
        }

        void OnEnable()
        {
            Inventory.Changed += Refresh;
            Refresh();
        }

        void OnDisable() => Inventory.Changed -= Refresh;

        public void Refresh()
        {
            if (!m_Text)
                return;

            m_Builder.Clear();
            if (!string.IsNullOrEmpty(m_Header))
                m_Builder.Append("<b>").Append(m_Header).Append("</b>\n");

            var slots = Inventory.Slots;
            if (slots.Count == 0)
            {
                m_Builder.Append(m_EmptyText);
            }
            else
            {
                foreach (var slot in slots)
                    m_Builder.Append(slot.item.DisplayName).Append("  x").Append(slot.count).Append('\n');
            }

            m_Text.text = m_Builder.ToString().TrimEnd();
        }
    }
}
