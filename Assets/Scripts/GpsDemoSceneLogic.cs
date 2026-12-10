using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GpsDemoSceneLogic : MonoBehaviour
{
    public TMP_Text debugText;
    public MapView mapView;

    public int randomPointCount = 5;
    public float randomPointMinMeters = 30f;
    public float randomPointMaxMeters = 150f;
    public float minItemSeparationMeters = 25f;

    private GeolocationService geoSvc;
    private IItemSpawner itemSpawner;
    private List<Item> items;

    void Start()
    {
        debugText.SetText("Starting...");

        if (mapView == null)
            mapView = FindAnyObjectByType<MapView>();

        geoSvc = new();
        itemSpawner = new GeolocationBasedItemSpawner(geoSvc, minItemSeparationMeters);

        Invoke(nameof(GenerateMapPoints), 10f);
    }

    void Update()
    {
        if (geoSvc == null)
            return; // the GPS service failed to start (no permission or location turned off)

        var location = geoSvc.GetLocation();

        switch (geoSvc.GetStatus())
        {
            case LocationServiceStatus.Failed:
                debugText.SetText("Failed");
                break;
            case LocationServiceStatus.Initializing:
                debugText.SetText("Initializing...");
                break;
            case LocationServiceStatus.Running:
                debugText.SetText($"Running:\nlat={location.Latitude}°,\nlon={location.Longitude}°,\nacc=±{location.AccuracyMeters}m");
                if (mapView != null)
                    mapView.SetPlayerLocation(location.Latitude, location.Longitude);
                if (items is not null && items.Count > 0)
                {
                    debugText.text += "\nItems:";
                    items.ForEach(i =>
                    {
                        debugText.text += $"\n- {i} ({i.DistanceFromMeters(location):F0}m away)";
                    });
                }
                break;
            case LocationServiceStatus.Stopped:
                debugText.SetText("Stopped");
                break;
        }

        // Items are spawned a few seconds after Start, and only count once GPS has a real fix.
        if (items is null || geoSvc.GetStatus() != LocationServiceStatus.Running)
            return;

        // Backwards, so removing an item doesn't skip the next one (a foreach would throw).
        for (int i = items.Count - 1; i >= 0; i--)
        {
            var item = items[i];
            if (item.DistanceFromMeters(location) < GpsMapLogic.PickupRadiusMeters)
            {
                if (mapView != null)
                    mapView.RemoveMarker(item.Location);
                items.RemoveAt(i);
            }
        }
    }

    private void GenerateMapPoints()
    {
        items = itemSpawner.SpawnItems(6);
        items.ForEach(i =>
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

    public void ResetMapView()
    {
        mapView.ResetView();
    }

    void OnDestroy()
    {
        geoSvc?.Shutdown();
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

    public void StopAndExit()
    {
        geoSvc?.Shutdown();
        Application.Quit();
    }
}
