using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using ARQuest;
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

    private IEnumerator Start()
    {       

        ItemType itemToSpawn = ItemType.Chest;

        if (PlayerStats.PendingARItem.HasValue)
        {
            itemToSpawn = PlayerStats.PendingARItem.Value;
            PlayerStats.PendingARItem = null;
        }

        foreach (Transform child in transform)
            child.gameObject.SetActive(false);

        if (raycastManager == null)
        {
            Debug.LogError("Priraď AR Raycast Manager v Inspectore.", this);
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
                Spawn(ItemType.Chest);
                yield break;
            }

            yield return null;
        }
    }

    public void Spawn(ItemType itemType)
    {
        string itemName = itemType.ToString();

        foreach (Transform child in transform)
            child.gameObject.SetActive(child.name == itemName);
    }
}