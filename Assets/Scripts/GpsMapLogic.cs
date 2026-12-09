#nullable enable

using System.Collections.Generic;
using ARQuest;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GpsMapLogic : MonoBehaviour
{
    public float minItemSeparationMeters = 25f;

    private float lastGpsUpdate = 0;
    private MapView? mapView;
    private List<Item>? nearbyItems;
    private GeolocationService geoSvc;
    public static GpsMapLogic? Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject);
    }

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
        if (Time.time - lastGpsUpdate >= 3)
        {
            var location = geoSvc.GetLocation();
            UpdatePlayerLocationOnMap(location);
            CheckItemCollisions(location);
            lastGpsUpdate = Time.time;
        }
    }

    private void CheckItemCollisions(Location playerLocation)
    {
        var index = 0;

        while (index < nearbyItems?.Count)
        {
            var item = nearbyItems[index];

            if (item.DistanceFromMeters(playerLocation) >= 10)
            {
                index++;
                continue;
            }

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
            else if (item is EnemyItem enemy)
            {
                OnEnemyGreet(enemy);
            }

            nearbyItems.RemoveAt(index);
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
        mapView!.RemoveMarker(enemy.Location);
    }

    /// <summary>
    /// Keď hráč našiel kľúč.
    /// </summary>
    private void OnKeyPickup(KeyItem item)
    {
        PlayerStats.PendingARItem = ARItemSelector.ItemType.Key;
        SceneManager.LoadScene("ARItem");
    }

    /// <summary>
    /// Keď hráč našiel truhlicu.
    /// </summary>
    private void OnChestPickup(ChestItem item)
    {
        PlayerStats.PendingARItem = ARItemSelector.ItemType.Chest;
        SceneManager.LoadScene("ARItem");
    }

    /// <summary>
    /// Keď hráč našiel powerup.
    /// </summary>
    private void OnPowerupPickup(PowerupItem item)
    {
        PlayerStats.PendingARItem = ARItemSelector.ItemType.PowerUp;
        SceneManager.LoadScene("ARItem");
    }

    /// <summary>
    /// Keď sa hráč priblíži k nepriateľovi.
    /// </summary>
    private void OnEnemyGreet(EnemyItem enemy)
    {
        PlayerStats.RemoveHealth();
    }

    private void UpdatePlayerLocationOnMap(Location location)
    {
        mapView!.SetPlayerLocation(location.Latitude, location.Longitude);
    }

    private void PrepareNearbyObjects()
    {
        var itemSpawner = new GeolocationBasedItemSpawner(geoSvc, minItemSeparationMeters);

        nearbyItems = itemSpawner.SpawnItems(6);
        nearbyItems.ForEach(i =>
        {
            if (i is KeyItem)
            {
                mapView!.AddKeyMarker(i.Location.Latitude, i.Location.Longitude);
            }
            else if (i is ChestItem)
            {
                mapView!.AddChestMarker(i.Location.Latitude, i.Location.Longitude);
            }
            else if (i is PowerupItem)
            {
                mapView!.AddPowerupMarker(i.Location.Latitude, i.Location.Longitude);
            }
            else if (i is EnemyItem)
            {
                mapView!.AddEnemyMarker(i.Location.Latitude, i.Location.Longitude);
            }
        });
    }

    private void FirstTimeInitialization()
    {
        geoSvc = new();
        Invoke(nameof(PrepareNearbyObjects), 10f);
    }
}
