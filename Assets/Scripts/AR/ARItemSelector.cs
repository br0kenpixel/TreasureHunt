using System.Collections;
using System.Collections.Generic;
using ARQuest;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARItemSelector : MonoBehaviour
{
    public enum ItemType
    {
        Chest,
        Key,
        PowerUp
    }

    [SerializeField] private ARRaycastManager raycastManager;

    private readonly List<ARRaycastHit> hits = new();

    // Keep the screen on while in AR, so it doesn't dim while the player scans the floor.
    private void OnEnable() => ScreenWakeLock.Acquire();

    private void OnDisable() => ScreenWakeLock.Release();

    private IEnumerator Start()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }

        if (!PlayerStats.PendingARItem.HasValue)
        {
            Debug.LogWarning("[AR] GPS neposlala typ predmetu.", this);
            yield break;
        }

        ItemType itemToSpawn = PlayerStats.PendingARItem.Value;
        PlayerStats.PendingARItem = null;

        if (raycastManager == null)
        {
            Debug.LogError("[AR] Priraď AR Raycast Manager v Inspectore.", this);
            yield break;
        }

        while (true)
        {
            Vector2 screenCenter = new Vector2(
                Screen.width * 0.5f,
                Screen.height * 0.5f);

            if (raycastManager.Raycast(
                    screenCenter, hits, TrackableType.PlaneWithinPolygon))
            {
                transform.position = hits[0].pose.position;
                Spawn(itemToSpawn);
                yield break;
            }

            yield return null;
        }
    }

    public void Spawn(ItemType itemType)
    {
        string itemName = itemType.ToString();

        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(child.name == itemName);
        }
    }
}