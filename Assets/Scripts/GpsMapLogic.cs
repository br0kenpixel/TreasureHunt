using System.Collections.Generic;
using ARQuest;
using UnityEditor.SceneTemplate;
using UnityEngine;
using UnityEngine.Playables;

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

    void Update()
    {
        var location = geoSvc.GetLocation();

        if (geoSvc.GetStatus() == LocationServiceStatus.Running)
        {
            UpdatePlayerLocationOnMap(location);
        }

        foreach (var item in nearbyItems)
        {
            if (item.DistanceFromMeters(location) <= 10)
            {
                if (item is KeyItem key)
                {
                    OnKeyPickup(key);
                }
                else if (item is ChestItem chest)
                {
                    OnChestPickup(chest);
                }
                else if (item is PowerupItem powerup)
                {
                    OnPowerupPickup(powerup);
                }
            }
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

    /// <summary>
    /// Keď hráč našiel kľúč.
    /// </summary>
    private void OnKeyPickup(KeyItem item)
    {
        // TODO
    }

    /// <summary>
    /// Keď hráč našiel truhlicu.
    /// </summary>
    private void OnChestPickup(ChestItem item)
    {
        // TODO
    }

    /// <summary>
    /// Keď hráč našiel powerup.
    /// </summary>
    private void OnPowerupPickup(PowerupItem item)
    {
        // TODO
    }

    private void UpdatePlayerLocationOnMap(Location location)
    {
        mapView.SetPlayerLocation(location.Latitude, location.Longitude);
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
