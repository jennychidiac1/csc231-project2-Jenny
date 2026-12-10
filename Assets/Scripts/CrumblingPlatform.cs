using System.Collections;
using UnityEngine;

public class CrumblingPlatform : MonoBehaviour
{
    [SerializeField] float crumbleDelay = 0.6f;
    [SerializeField] float respawnDelay = 3f;

    SpriteRenderer sr;
    Collider2D col;
    Vector3 startPos;
    bool triggered;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        startPos = transform.position;
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (triggered) return;
        if (!c.gameObject.CompareTag("Player")) return;
        if (c.transform.position.y <= transform.position.y) return; 
        StartCoroutine(Crumble());
    }

    IEnumerator Crumble()
    {
        triggered = true;

        float t = 0f;
        while (t < crumbleDelay)
        {
            t += Time.deltaTime;
            transform.position = startPos + (Vector3)(Random.insideUnitCircle * 0.05f); 
            yield return null;
        }

        transform.position = startPos;
        sr.enabled = false;
        col.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        sr.enabled = true;
        col.enabled = true;
        triggered = false;
    }
}