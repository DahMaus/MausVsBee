using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public GameObject bullet;
    public Transform maus;
    public float bulletSpeed;
    public Transform shopoint;
    public KeyCode shoot;

    public AudioSource soundSource;
    public AudioClip shootSound;

    // Update is called once per frame
    void Update()
    {
        Vector2 cursor = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        maus.right = cursor - (Vector2)maus.position;

        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (Input.GetKeyDown(shoot) && !overUI)
        {
            soundSource.PlayOneShot(shootSound);
            GameObject boo = Instantiate(bullet, shopoint.position, shopoint.rotation);
            boo.GetComponent<Rigidbody2D>().velocity = shopoint.right * bulletSpeed;
        }
    }
}
