using UnityEngine;

// Scatters shooting targets around a point, placing each one on the floor
// under a random spot and skipping spots that overlap walls, the player or other targets.
public static class TargetSpawner
{
    const int TargetCount = 8;
    const float MinDistance = 4f;
    const float MaxDistance = 12f;
    const int MaxAttemptsPerTarget = 30;
    const float RayStartHeight = 10f;
    const float MinFloorNormalY = 0.7f;
    const float CapsuleCentreAboveFloor = 1f;
    const float CapsuleRadius = 0.5f;
    const KeyCode SpawnKey = KeyCode.T;

    // Pressing T spawns another set of targets around the player.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void CreateListener()
    {
        GameObject listener = new GameObject("TargetSpawnListener");
        Object.DontDestroyOnLoad(listener);
        listener.AddComponent<SpawnListener>();
    }

    public static void SpawnAround(Vector3 center)
    {
        Transform holder = new GameObject("Targets").transform;
        int spawned = 0;
        int maxAttempts = TargetCount * MaxAttemptsPerTarget;

        for (int attempt = 0; spawned < TargetCount && attempt < maxAttempts; attempt++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Random.Range(MinDistance, MaxDistance);
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
            Vector3 rayOrigin = center + offset + Vector3.up * RayStartHeight;

            if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, RayStartHeight * 2f))
            {
                continue;
            }

            // Reject ceilings and steep slopes; only accept surfaces facing up.
            if (hit.normal.y < MinFloorNormalY)
            {
                continue;
            }

            Vector3 position = hit.point + Vector3.up * CapsuleCentreAboveFloor;
            if (Physics.CheckSphere(position, CapsuleRadius, ~0, QueryTriggerInteraction.Ignore))
            {
                continue;
            }

            GameObject target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            target.name = "Target";
            target.transform.SetParent(holder);
            target.transform.position = position;
            target.AddComponent<Target>();
            spawned++;
        }
    }

    class SpawnListener : MonoBehaviour
    {
        void Update()
        {
            if (!Input.GetKeyDown(SpawnKey))
            {
                return;
            }

            Camera cam = Camera.main;
            if (cam != null)
            {
                SpawnAround(cam.transform.position);
            }
        }
    }
}
