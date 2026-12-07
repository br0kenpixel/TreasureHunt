
using UnityEngine;

public class ChestController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem openPuff;

    private bool isOpened = false;

    public void OpenChest()
    {
        if (isOpened)
            return;

        isOpened = true;

        animator.SetTrigger("Activate");
        openPuff.Play();
    }
}
