using UnityEngine;

public class Hazard : MonoBehaviour
{
    public enum HazardType
    {
        Loop,
        PingPong
    }

    public HazardType hazardType;
    public float speed = 3f;

    private Vector3 startPoint;
    private Vector3 endPoint;
    private Vector3 target;

    public void Initialize(
        HazardType type,
        Vector3 start,
        Vector3 end,
        float moveSpeed)
    {
        hazardType = type;
        startPoint = start;
        endPoint = end;
        speed = moveSpeed;
        target = endPoint;

        GetComponent<SpriteRenderer>().color =
            type == HazardType.Loop
            ? Color.red
            : new Color(1f, 0.6f, 0f);
    }

    void Update()
    {
        if (hazardType == HazardType.Loop)
        {
            MoveLoop();
        }
        else
        {
            MovePingPong();
        }
    }

    void MoveLoop()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            endPoint,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position, endPoint) < 0.01f)
        {
            transform.position = startPoint;
        }
    }

    void MovePingPong()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position, target) < 0.01f)
        {
            target = target == endPoint
                ? startPoint
                : endPoint;
        }
    }
}