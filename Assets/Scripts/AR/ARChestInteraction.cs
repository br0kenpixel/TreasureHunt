using UnityEngine;
using UnityEngine.InputSystem;
using ARQuest;
public class ARChestInteraction : MonoBehaviour
{
    [SerializeField] private Camera arCamera;

    private void Awake()
    {
        if (arCamera == null)
            arCamera = Camera.main;
    }

    private void Update()
    {
        if (arCamera == null)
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
            if (!PlayerStats.TryUseItem(PlayerStats.RedKey))
            {
                Debug.Log("[ARChest] Na otvorenie potrebuješ kľúč.", this);
                return;
            }

            PlayerStats.AddTreasure();
            Destroy(gameObject);
        }
    }
}