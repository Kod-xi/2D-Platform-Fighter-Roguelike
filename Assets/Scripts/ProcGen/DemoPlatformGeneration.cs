using UnityEngine;
using System.Collections.Generic;

public class DemoPlatformGeneration : MonoBehaviour
{
    [SerializeField] private GameObject platformPrefab;
    [SerializeField] private List<PlacementZone> zones;
    [SerializeField] private int platformCount = 8;

    // public Vector2 platformSize = new Vector2(2f, 0.5f);

    public void Start()
    {
        GenerateLevel();
    }

    public void GenerateLevel()
    {
        List<PlacementZone> activeZones = new(zones);
        List<Bounds> placedBodies = new();

        BoxCollider2D prefabBody = platformPrefab.transform.Find("PlatformCollider").GetComponent<BoxCollider2D>();
        Vector2 size = Vector2.Scale(prefabBody.size, prefabBody.transform.lossyScale);

        short generated = 0;
        short attempts = 0;

        while (generated < platformCount && attempts < 100)
        {
            attempts++;

            List<PlacementZone> allowZones = 
                zones.FindAll(z =>z.zoneType == ZoneType.Allow);
            if (allowZones.Count == 0) break;

            Bounds area = allowZones[Random.Range(0, allowZones.Count)].ZoneBounds;

            Vector2 position = new Vector2(
                Random.Range(area.min.x + size.x / 2, area.max.x - size.x / 2),
                Random.Range(area.min.y + size.y / 2, area.max.y - size.y / 2)
            );

            if (ZoneValidator.IsValidPlacement(position, size, activeZones)) continue;

            Bounds body = new Bounds(position, size);
            if(placedBodies.Exists(b => b.Intersects(body))) continue;

            GameObject platform = Instantiate(platformPrefab, position, Quaternion.identity);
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
