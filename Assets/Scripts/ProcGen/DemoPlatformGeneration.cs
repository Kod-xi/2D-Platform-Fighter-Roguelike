using UnityEngine;
using System.Collections.Generic;

public class DemoPlatformGeneration : MonoBehaviour
{
    [SerializeField] private bool shouldGenerate = false;
    [SerializeField] private List<GameObject> platformPrefabs;
    [SerializeField] private List<PlacementZone> zones;
    [SerializeField] private int platformCount = 8;

    // public Vector2 platformSize = new Vector2(2f, 0.5f);

    public void Update()
    {
        if(shouldGenerate) GenerateLevel();
    }

    public void GenerateLevel()
    {
        shouldGenerate = false;

        if (platformPrefabs == null || platformPrefabs.Count == 0)
        {
            Debug.LogError("No platform prefabs assigned!");
            return;
        }

        List<PlacementZone> activeZones = new(zones);
        List<Bounds> placedBodies = new();

        short generated = 0;
        short attempts = 0;

        while (generated < platformCount && attempts < 500)
        {
            attempts++;

            GameObject selectedPrefab = platformPrefabs[Random.Range(0, platformPrefabs.Count)];

            if(selectedPrefab == null) continue;

            BoxCollider2D prefabBody = selectedPrefab.transform.Find("PlatformSprite").transform.Find("PlatformCollider").GetComponent<BoxCollider2D>();
            Vector2 size = Vector2.Scale(prefabBody.size, prefabBody.transform.lossyScale);


            List<PlacementZone> allowZones = 
                activeZones.FindAll(z =>z.zoneType == ZoneType.Allow);
            Debug.Log($"{allowZones.Count} allowzones in the list");
            if (allowZones.Count == 0) break;

            Bounds area = allowZones[Random.Range(0, allowZones.Count)].ZoneBounds;

            Vector2 position = new Vector2(
                Random.Range(area.min.x + size.x / 2, area.max.x - size.x / 2),
                Random.Range(area.min.y + size.y / 2, area.max.y - size.y / 2)
            );

            if (!ZoneValidator.IsValidPlacement(position, size, activeZones)) continue;

            Bounds body = new Bounds(position, size);
            if(placedBodies.Exists(b => b.Intersects(body))) continue;

            GameObject platform = Instantiate(selectedPrefab, position, Quaternion.identity);
            PlacementZone[] newZones = platform.GetComponentsInChildren<PlacementZone>();

            if(CoversAny(newZones, placedBodies))
            {
                platform.SetActive(false);
                Destroy(platform);
                continue;
            }

            activeZones.AddRange(newZones);
            placedBodies.Add(body);
            generated++;
        }

        Debug.Log($"Generated {generated} platforms in {attempts} attempts.");
    }

    private bool CoversAny(PlacementZone[] newZones, List<Bounds> bodies)
    {
        foreach(PlacementZone zone in newZones)
        {
            if(zone.zoneType != ZoneType.Deny) continue;

            Bounds deny = zone.ZoneBounds;
            if(bodies.Exists(b => deny.Intersects(b))) return true;
        }
        return false;
    }
}
