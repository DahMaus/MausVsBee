using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public void Shake()
    {
        StartCoroutine(ShakeForAMoment());
    }

    IEnumerator ShakeForAMoment()
    {
        Vector3 startPosition = transform.localPosition;

        for (int i = 0; i < 5; i++)
        {
            Vector2 offset = Random.insideUnitCircle * 0.1f;
            transform.localPosition = startPosition + (Vector3)offset;
            yield return new WaitForSecondsRealtime(0.025f);
        }

        transform.localPosition = startPosition;
    }
}