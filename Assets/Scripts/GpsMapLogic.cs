#nullable enable

using System.Collections;
using System.Collections.Generic;
using ARQuest;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.SceneManagement;

public class GpsMapLogic : MonoBehaviour
{
    /// <summary>How close (in meters) the player has to get to an item to collect it.</summary>
    public const float PickupRadiusMeters = 10f;
    private const float GpsUpdateIntervalSeconds = 3f;
    private const float ItemSpawnDelaySeconds = 10f;
    private const int ItemCount = 6;

    public float minItemSeparationMeters = 25f;

    private float lastGpsUpdate = 0;
    private MapView? mapView;
    private List<Item>? nearbyItems;
    private GeolocationService? geoSvc;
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
        // Until GPS has a fix, lastData is 0°, 0°: don't move the player there.
        if (geoSvc == null || geoSvc.GetStatus() != LocationServiceStatus.Running)
            return;

        if (Time.time - lastGpsUpdate >= GpsUpdateIntervalSeconds)
        {
            var location = geoSvc.GetLocation();
            UpdatePlayerLocationOnMap(location);
            CheckItemCollisions(location);
            lastGpsUpdate = Time.time;
        }
    }

    void OnApplicationPause(bool pause)
    {
        if (geoSvc == null)
            return;

        if (pause)
            geoSvc.Shutdown();
        else
            geoSvc.Resume();
    }

    private void CheckItemCollisions(Location playerLocation)
    {
        var index = 0;

        while (index < nearbyItems?.Count)
        {
            var item = nearbyItems[index];

            if (item.DistanceFromMeters(playerLocation) >= PickupRadiusMeters)
            {
                index++;
                continue;
            }

            nearbyItems.RemoveAt(index);
            mapView!.RemoveMarker(item.Location);

            if (item is EnemyItem enemy)
            {
                OnEnemyGreet(enemy);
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

            // The AR scene is loading now. Stop here, so a second item in range
            // doesn't overwrite PendingARItem and load the scene again.
            return;
        }
    }

    /// <summary>
    /// Zmaže random enemáka.
    /// </summary>
    public void ActivateSkillOnClick()
    {
        if (nearbyItems is null)
            return;

        var enemies = nearbyItems.FindAll(i => i is EnemyItem);
        if (enemies.Count == 0)
            return;

        // Boost sa minie, iba ak je naozaj koho zmraziť.
        if (!PlayerStats.TryUseItem(PlayerStats.FreezeBoost))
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
        var itemSpawner = new GeolocationBasedItemSpawner(geoSvc!, minItemSeparationMeters);

        nearbyItems = itemSpawner.SpawnItems(ItemCount);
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
        StartCoroutine(StartGpsAndSpawnItems());
    }

    /// <summary>
    /// Asks for location access if needed, starts GPS once it's allowed and turned on, and spawns
    /// the items once GPS has a fix (and at least <see cref="ItemSpawnDelaySeconds"/> have passed),
    /// so they are placed around the player and not around 0°, 0°.
    /// </summary>
    private IEnumerator StartGpsAndSpawnItems()
    {
        float earliestSpawnTime = Time.time + ItemSpawnDelaySeconds;

        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            Permission.RequestUserPermission(Permission.FineLocation);

        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation) || !Input.location.isEnabledByUser)
        {
            Debug.LogWarning("GpsMapLogic: waiting for location permission and location services to be turned on.");

            while (!Permission.HasUserAuthorizedPermission(Permission.FineLocation) || !Input.location.isEnabledByUser)
                yield return new WaitForSecondsRealtime(1f);
        }

        geoSvc = new GeolocationService();

        while (geoSvc.GetStatus() != LocationServiceStatus.Running || Time.time < earliestSpawnTime)
            yield return null;

        PrepareNearbyObjects();
    }
}
