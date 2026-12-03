using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject hazardPrefab;
    public int rows = 4;
    public int hazardsPerRow = 3;

    public GameObject[] hazards;

    void Start()
    {
        GenerateHazards();
    }

    void GenerateHazards()
    {
        int total = rows * hazardsPerRow;
        hazards = new GameObject[total];

        float width = Camera.main.orthographicSize
            * Camera.main.aspect;

        float left = -width + 0.6f;
        float right = width - 0.6f;

        for (int i = 0; i < total; i++)
        {
            int row = i / hazardsPerRow;
            int column = i % hazardsPerRow;

            float y = -2.5f + row * 1.8f;

            float x = Mathf.Lerp(
                left,
                right,
                (float)column / hazardsPerRow
            );

            Vector3 start = new Vector3(left, y, 0);
            Vector3 end = new Vector3(right, y, 0);
            Vector3 spawnPosition = new Vector3(x, y, 0);

            hazards[i] = Instantiate(
                hazardPrefab,
                spawnPosition,
                Quaternion.identity
            );

            Hazard.HazardType type =
                row % 2 == 0
                ? Hazard.HazardType.Loop
                : Hazard.HazardType.PingPong;

            float speed = 2f + row * 0.5f;

            hazards[i].GetComponent<Hazard>()
                .Initialize(type, start, end, speed);
        }
    }
}