using ARQuest;
using TMPro;
using UnityEngine;

public class InventoryUIScript : MonoBehaviour
{
    [SerializeField]
    private TMP_Text FreezeBoostText;

    [SerializeField]
    private TMP_Text LuckBoostText;

    private void OnEnable()
    {
        PlayerStats.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        PlayerStats.Changed -= Refresh;
    }

    private void Refresh()
    {
        (int freezeboosts, int luckboosts) = PlayerStats.GetBoosts();

        FreezeBoostText.text = freezeboosts.ToString();
        LuckBoostText.text = luckboosts.ToString();
    }
}
