using ARQuest;
using UnityEngine;
using UnityEngine.InputSystem;

public class ARPickupInteraction : MonoBehaviour
{
    public enum PickupType
    {
        Key,
        Freeze,
        Luck
    }

    [SerializeField] private Camera arCamera;
    [SerializeField] private PickupType pickupType;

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

        if (!Physics.Raycast(ray, out RaycastHit hit) ||
            hit.collider.GetComponentInParent<ARPickupInteraction>() != this)
        {
            return;
        }

        string itemId = pickupType switch
        {
            PickupType.Key => PlayerStats.RedKey,
            PickupType.Freeze => PlayerStats.FreezeBoost,
            PickupType.Luck => PlayerStats.LuckBoost,
            _ => null
        };

        if (itemId == null)
            return;

        enabled = false;
        PlayerStats.AddItem(itemId);
        Destroy(gameObject);
    }
}