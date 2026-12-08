using UnityEngine;

public class PowerUpSpawn : MonoBehaviour
{
    [SerializeField] private GameObject freeze;
    [SerializeField] private GameObject luck;

    private void Start()
    {
        bool spawnFreeze = Random.value < 0.5f;

        freeze.SetActive(spawnFreeze);
        luck.SetActive(!spawnFreeze);
    }
}