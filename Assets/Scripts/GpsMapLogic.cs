using System.Collections.Generic;
using ARQuest;
using UnityEngine;

public class GpsMapLogic : MonoBehaviour
{
    public float minItemSeparationMeters = 25f;

    private MapView mapView;
    private List<Item> nearbyItems;
    private GeolocationService geoSvc;
    private IItemSpawner itemSpawner;

    void Start()
    {
        if (mapView == null)
            mapView = FindAnyObjectByType<MapView>();

        if (nearbyItems is null)
        {
            FirstTimeInitialization();
        }
    }

    /// <summary>
    /// Zmaže random enemáka.
    /// </summary>
    public void ActivateSkillOnClick()
    {
        if (!PlayerStats.TryUseItem(PlayerStats.FreezeBoost))
            return;

        if (nearbyItems is null)
            return;

        var enemies = nearbyItems.FindAll(i => i is EnemyItem);
        if (enemies.Count == 0)
            return;

        var enemy = enemies[Random.Range(0, enemies.Count)];
        nearbyItems.Remove(enemy);
        mapView.RemoveMarker(enemy.Location);
    }

    private void PrepareNearbyObjects()
    {
        nearbyItems = itemSpawner.SpawnItems(6);
        nearbyItems.ForEach(i =>
        {
            if (i is KeyItem)
            {
                mapView.AddKeyMarker(i.Location.Latitude, i.Location.Longitude);
            }
            else if (i is ChestItem)
            {
                mapView.AddChestMarker(i.Location.Latitude, i.Location.Longitude);
            }
            else if (i is PowerupItem)
            {
                mapView.AddPowerupMarker(i.Location.Latitude, i.Location.Longitude);
            }
            else if (i is EnemyItem)
            {
                mapView.AddEnemyMarker(i.Location.Latitude, i.Location.Longitude);
            }
        });
    }

    private void FirstTimeInitialization()
    {
        geoSvc = new();
        itemSpawner = new GeolocationBasedItemSpawner(geoSvc, minItemSeparationMeters);
        Invoke(nameof(PrepareNearbyObjects), 10f);
    }
}
