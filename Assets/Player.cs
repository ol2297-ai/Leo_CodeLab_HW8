using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;

    private Vector3 startPosition;
    private Camera cam;
    private AudioSource hitSound;

    void Start()
    {
        startPosition = transform.position;
        cam = Camera.main;
        hitSound = GetComponent<AudioSource>();
    }

    void Update()
    {
        MovePlayer();
        KeepInBounds();
    }

    void MovePlayer()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0).normalized;

        transform.position += direction * speed * Time.deltaTime;
    }

    void KeepInBounds()
    {
        float height = cam.orthographicSize;
        float width = height * cam.aspect;

        Vector3 pos = transform.position;
        Vector3 center = cam.transform.position;
        float halfX = transform.localScale.x / 2f;
        float halfY = transform.localScale.y / 2f;

        pos.x = Mathf.Clamp(pos.x,
            center.x - width + halfX,
            center.x + width - halfX);

        pos.y = Mathf.Clamp(pos.y,
            center.y - height + halfY,
            center.y + height - halfY);

        transform.position = pos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Hazard>() != null)
        {
            ResetPlayer();
        }
    }

    void ResetPlayer()
    {
        hitSound.Play();
        transform.position = startPosition;
    }
}
