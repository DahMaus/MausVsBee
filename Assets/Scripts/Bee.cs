using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Bee : MonoBehaviour
{
    public Transform Maus;
    public float speed;
    public int HP;
    public int upscore;

    public Transform beeSprite;
    public AudioClip hitSound;
    public AudioClip deathSound;

    private Rigidbody2D rb;
    private AudioSource soundSource;
    private Vector3 spriteStartPosition;
    private Coroutine shake;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        soundSource = GetComponent<AudioSource>();

        if (beeSprite != null)
            spriteStartPosition = beeSprite.localPosition;
    }

    void FixedUpdate()
    {
        if (HP <= 0 || Maus == null)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        Vector2 direction = ((Vector2)Maus.position - rb.position).normalized;

        if (direction != Vector2.zero)
            transform.right = direction;

        rb.velocity = direction * speed;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Bullet") || HP <= 0)
            return;

        HP--;

        print("bee");

        if (HP == 0)
            rb.velocity = Vector2.zero;
        else if (hitSound != null)
            soundSource.PlayOneShot(hitSound);

        if (shake != null)
            StopCoroutine(shake);

        shake = StartCoroutine(ShakeOnHit());
    }

    IEnumerator ShakeOnHit()
    {
        for (int i = 0; i < 4; i++)
        {
            if (beeSprite != null)
                beeSprite.localPosition = spriteStartPosition
                    + (Vector3)(Random.insideUnitCircle * 0.1f);

            yield return new WaitForSeconds(0.03f);
        }

        if (beeSprite != null)
            beeSprite.localPosition = spriteStartPosition;

        shake = null;

        if (HP == 0)
        {
            PlayDeathSound();
            FindFirstObjectByType<game>().BeeDefeated(upscore);
            Destroy(gameObject);
        }
    }

    void PlayDeathSound()
    {
        if (deathSound == null)
            return;

        GameObject soundObject = new GameObject("BeeD");
        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.PlayOneShot(deathSound);
        Destroy(soundObject, deathSound.length);
    }
}