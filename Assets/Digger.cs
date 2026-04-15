using UnityEngine;

public class Digger : MonoBehaviour
{
    [Header("Digger Settings")]
    public float range = 20f;
    public float strength = 0.5f;
    public int brushSize = 10;

    [Header("Animation Settings")]
    public Transform hammerTransform;
    public float animationSpeed = 15f;

    private Quaternion originalRotation;

    void Start()
    {
        if (hammerTransform != null)
            originalRotation = hammerTransform.localRotation;
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            DiggerAttack();
            AnimateHammer();
        }
        else
        {
            ResetHammer();
        }
    }

    void DiggerAttack()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Terrain terrain = hit.collider.GetComponent<Terrain>();
            if (terrain != null)
            {
                ModifyTerrain(terrain, hit.point);
            }
        }
    }

    void ModifyTerrain(Terrain terrain, Vector3 hitPoint)
    {
        TerrainData terrainData = terrain.terrainData;

        Vector3 terrainLocalPos = hitPoint - terrain.transform.position;

        int x = (int)((terrainLocalPos.x / terrainData.size.x) * terrainData.heightmapResolution);
        int z = (int)((terrainLocalPos.z / terrainData.size.z) * terrainData.heightmapResolution);

        int offset = brushSize / 2;
        int startX = Mathf.Clamp(x - offset, 0, terrainData.heightmapResolution - brushSize);
        int startZ = Mathf.Clamp(z - offset, 0, terrainData.heightmapResolution - brushSize);

        float[,] heights = terrainData.GetHeights(startX, startZ, brushSize, brushSize);
        float falloffRadius = brushSize / 2f;

        for (int i = 0; i < brushSize; i++)
        {
            for (int j = 0; j < brushSize; j++)
            {
                float distance = Vector2.Distance(new Vector2(i, j), new Vector2(falloffRadius, falloffRadius));

                if (distance < falloffRadius)
                {
                    float force = (falloffRadius - distance) / falloffRadius;
                    heights[j, i] -= strength * force * Time.deltaTime;

                    if (heights[j, i] < 0) heights[j, i] = 0;
                }
            }
        }

        terrainData.SetHeights(startX, startZ, heights);
    }

    void AnimateHammer()
    {
        if (hammerTransform == null) return;
        float pingPong = Mathf.PingPong(Time.time * animationSpeed, 1.0f);
        float targetZRotation = Mathf.Lerp(-70f, 0f, pingPong);
        hammerTransform.localRotation = Quaternion.Euler(originalRotation.eulerAngles.x, originalRotation.eulerAngles.y, targetZRotation);
    }

    void ResetHammer()
    {
        if (hammerTransform == null) return;
        hammerTransform.localRotation = Quaternion.Slerp(hammerTransform.localRotation, originalRotation, Time.deltaTime * 5f);
    }
}