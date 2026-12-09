using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace ARQuest
{
    public class PlayerHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text keyText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject [] Hearts;


        private void OnEnable()
        {
            PlayerStats.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            PlayerStats.Changed -= Refresh;
        }

        public void ToggleInventory()
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
   
        }
        public void ReturnToMap()
        {
            SceneManager.LoadScene("GpsMap");
        }
        private void Refresh()
        {
            int keys = PlayerStats.Items[PlayerStats.RedKey]
                     + PlayerStats.Items[PlayerStats.BlueKey];

            keyText.text = keys.ToString();
            scoreText.text = PlayerStats.TreasureCount.ToString();

            for(int i=0; i < Hearts.Length; i++)
            {
                if (i < PlayerStats.GetHealth())
                {
                    Hearts[i].SetActive(true);
                }
                else
                {
                    Hearts[i].SetActive(false);
                }
                
            }
        }




    }
}