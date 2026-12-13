using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float Speed;
    public int HP;

    public CameraShake hit;

    public GameObject LifeUI;
    public Transform life;

    private readonly List<GameObject> lifeIcons = new List<GameObject>();
    private Vector2 movement;
    private Rigidbody2D rb;
    private float invincibleUntil;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        UpdateLifeUI();
    }

    void Update()
    {
        movement = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;
    }

    void FixedUpdate()
    {
        rb.velocity = movement * Speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TouchBee(other);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TouchBee(collision.collider);
    }

    void TouchBee(Collider2D other)
    {
        Bee bee = other.GetComponentInParent<Bee>();

        if (HP > 0 && bee != null && bee.HP > 0)
            UpdateHP(-1);
    }

    public void UpdateHP(int amount)
    {
        hit?.Shake();

        if (amount < 0)
        {
            if (Time.time < invincibleUntil)
                return;

            invincibleUntil = Time.time + 2f;
        }

        HP = Mathf.Max(0, HP + amount);
        UpdateLifeUI();

        if (HP == 0)
        {
            FindFirstObjectByType<game>().gameOver();
            Speed = 0;
            transform.position = new Vector3(1000, 0, transform.position.z);
        }
    }

    void UpdateLifeUI()
    {
        while (lifeIcons.Count < HP)
        {
            GameObject icon = Instantiate(LifeUI, life);
            lifeIcons.Add(icon);
        }

        while (lifeIcons.Count > HP)
        {
            int last = lifeIcons.Count - 1;
            Destroy(lifeIcons[last]);
            lifeIcons.RemoveAt(last);
        }
    }
}