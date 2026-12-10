using ARQuest;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class HudSkillButtonScript : MonoBehaviour
{
    [SerializeField]
    private GameObject LockImg;

    [SerializeField]
    private GameObject SkillImg;
    private int freezeboosts;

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
        (freezeboosts, _) = PlayerStats.GetBoosts();
        if (freezeboosts > 0)
        {
            gameObject.GetComponent<Button>().interactable = true;
            LockImg.SetActive(false);
            SkillImg.SetActive(true);
        }
        else
        {
            gameObject.GetComponent<Button>().interactable = false;
            SkillImg.SetActive(false);
            LockImg.SetActive(true);
        }
    }

    public void TriggerBoost()
    {
        GpsMapLogic gpsLogic = FindAnyObjectByType<GpsMapLogic>();
        if (gpsLogic != null&&freezeboosts>0)
        {
            gpsLogic.ActivateSkillOnClick();
        }
    }
}
