using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class SpiderSpawner : MonoBehaviour
{
    public DrivingSurfaceManager DrivingSurfaceManager;
    public GameObject SpiderPrefab;
    public GameObject Spider;

    public void SpawnSpider(ARPlane plane)
    {
        Spider = Instantiate(SpiderPrefab);
        Spider.transform.position = PackageSpawner.FindRandomLocation(plane);
    }

    private void Update()
    {
        var lockedPlane = DrivingSurfaceManager.LockedPlane;
        if (lockedPlane != null)
        {
            if (Spider == null)
            {
                SpawnSpider(lockedPlane);
            }

            var spiderPosition = Spider.transform.position;
            Spider.transform.position = new Vector3(spiderPosition.x, lockedPlane.center.y, spiderPosition.z);
        }
    }
}