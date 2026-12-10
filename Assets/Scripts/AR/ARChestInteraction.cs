using UnityEngine;
using UnityEngine.InputSystem;
using ARQuest;
using System.Collections;
using TMPro;
public class ARChestInteraction : MonoBehaviour
{
    [SerializeField] private Camera arCamera;
    [SerializeField] private Animator animator;

    [SerializeField] private GameObject chestLight;
    [SerializeField] private ParticleSystem openParticles;

    [SerializeField] private TMP_Text missingKeyText;
    private Coroutine missingKeyRoutine;
    [SerializeField, Min(0f)] private float effectsDelay = 0.6f;

    private bool isOpening;
    private void Awake()
    {
        if (arCamera == null)
            arCamera = Camera.main;
    }

    private void Update()
    {
        if (arCamera == null || isOpening)
            return;

        Vector2 screenPosition;

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
        }
        else if (Mouse.current != null &&
                 Mouse.current.leftButton.wasPressedThisFrame)
        {
            screenPosition = Mouse.current.position.ReadValue();
        }
        else
        {
            return;
        }

        Ray ray = arCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit) &&
            hit.collider.GetComponentInParent<ARChestInteraction>() == this)
        {
            if (animator == null)
            {
                Debug.LogError("[ARChest] Priraď Animator zo SeaChest.", this);
                return;
            }

            // The HUD counts red and blue keys together, so either one opens the chest.
            if (!PlayerStats.TryUseItem(PlayerStats.RedKey) &&
                !PlayerStats.TryUseItem(PlayerStats.BlueKey))
            {
                if (missingKeyText != null)
                {
                    if (missingKeyRoutine != null)
                        StopCoroutine(missingKeyRoutine);

                    missingKeyRoutine = StartCoroutine(ShowMissingKeyMessage());
                }

                return;
            }
            isOpening = true;
            PlayerStats.AddTreasure();
            animator.SetTrigger("Activate");
            StartCoroutine(PlayOpenEffects());
            
            enabled = false;
            ///Destroy(gameObject, 3.8f);
        }


    }

    private IEnumerator PlayOpenEffects()
    {
        yield return new WaitForSeconds(effectsDelay);

        if (chestLight != null)
            chestLight.SetActive(true);

        if (openParticles != null)
        {
            openParticles.gameObject.SetActive(true);
            openParticles.Play();
        }
    }

    private IEnumerator ShowMissingKeyMessage()
    {
        missingKeyText.text = "Na otvorenie truhlice potrebuješ kľúč.";
        missingKeyText.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(2f);

        missingKeyText.gameObject.SetActive(false);
        missingKeyRoutine = null;
    }
}