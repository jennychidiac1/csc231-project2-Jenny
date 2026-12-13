using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("0 = moves with the world, 1 = stuck to the screen")]
    [SerializeField] private float parallaxFactor = 0.5f;

    private Transform cam;
    private float startX;
    private float camStartX;
    private float yOffset;
    private float tileWidth;

    void Start()
    {
        cam = Camera.main.transform;
        startX = transform.position.x;
        camStartX = cam.position.x;
        yOffset = transform.position.y - cam.position.y;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        tileWidth = sr.sprite.bounds.size.x * Mathf.Abs(transform.lossyScale.x);
    }

    void LateUpdate()
    {
        float camX = cam.position.x;
        float x = startX + (camX - camStartX) * parallaxFactor;
        float relative = x - camX;
        float wrapped = Mathf.Repeat(relative + tileWidth / 2f, tileWidth) - tileWidth / 2f;

        transform.position = new Vector3(
            camX + wrapped,
            cam.position.y + yOffset,
            transform.position.z);
    }
}